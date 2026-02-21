using AI_API.Interfaces;
using AI_API.Models;
using AI_API.Models.DTOs;
using AI_API.Models.Settings;
using AI_API.Models.Stations;
using Microsoft.Extensions.Options;
using System.Runtime;
using System.Text.Json;

namespace AI_API.Services
{
    public sealed class WaqiService
    {
        private readonly IHttpClientFactory _httpClientFactory = null!;
        private readonly WaqiSettings _waqiSettings = null!;
        private readonly ICityCoordinatesService _cityCoordinatesService = null!;


        public WaqiService(IHttpClientFactory httpClientFactory, IOptions<WaqiSettings> options, ICityCoordinatesService cityCoordinatesService)
        {
            _httpClientFactory = httpClientFactory;
            _waqiSettings = options.Value;
            _cityCoordinatesService = cityCoordinatesService;
        }




        public async Task<List<StationDto>> GetStationsAsync(string city)
        {
            var latlng = _cityCoordinatesService.GetCoordinates(city);

            var client = _httpClientFactory.CreateClient("WaqiClient");

            // Construir URL absoluta usando la configuración para evitar depender de BaseAddress
            var baseUrl = _waqiSettings.BaseUrl?.TrimEnd('/') ?? string.Empty;
            var requestUrl = $"{baseUrl}/v2/map/bounds?latlng={latlng}&networks=all&token={_waqiSettings.Token}";

            var response = await client.GetFromJsonAsync<ApiResponse>(requestUrl);

            return response?.Data.Select(x =>
            {

                return new StationDto
                {
                    Name = x.Station.Name,
                    StationTime = x.Station.Time,
                    Aqi = x.Aqi,
                    Geolocalization = new double[] { x.Lat, x.Lon }
                };

            }).ToList() ?? new List<StationDto>();
        }




    }
}
