using System.Text;
using System.Text.Json;
using AI_API.Models.DTOs;

namespace AI_API.Services
{
    public class AiGroqService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AiGroqService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<string> GenerateStationsDescriptionAsync(List<StationDto> stations, string city)
        {
            var apiKey = _configuration["Groq:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("Groq API key no configurada");

            var client = _httpClientFactory.CreateClient();

            // Filtrar estaciones con AQI válido
            var validStations = stations
                .Where(s => int.TryParse(s.Aqi, out _))
                .ToList();

            if (!validStations.Any())
                return "No hay datos suficientes de calidad del aire.";

            // Seleccionar mejores y peores estaciones
            var worstStations = validStations
                .OrderByDescending(s => int.Parse(s.Aqi!)) // Peores
                .Take(3);

            var bestStations = validStations
                .OrderBy(s => int.Parse(s.Aqi!)) // Mejores
                .Take(3);

            var selectedStations = worstStations
                .Concat(bestStations)
                .Distinct()
                .ToList();

            var stationsText = string.Join("\n", selectedStations.Select(s =>
                $"Estacion: {s.Name}, AQI: {s.Aqi}, Nivel de calidad: {s.AirQualityLevel}, Ubicacion: {s.Geolocalization[0]}, {s.Geolocalization[1]}"
            ));

            var prompt =
                $"Estas son estaciones de calidad del aire en {city}:\n{stationsText}\n" +
                $"Describe en tercera persona y sin redundancias. Máximo 70 palabras. " +
                $"Indica la estación con mejor y peor calidad del aire. " +
                $"Describe ubicaciones usando puntos cardinales. " +
                $"Explica por qué el nivel es bueno o malo según el AQI.";

            var requestBody = new
            {
                model = "llama-3.1-8b-instant",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.4,
                max_tokens = 200
            };

            var jsonContent = JsonSerializer.Serialize(requestBody);

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.groq.com/openai/v1/chat/completions"
            );

            request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            request.Headers.Add("Authorization", $"Bearer {apiKey}");

            var response = await client.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(responseJson);

            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";
        }
    }
}
