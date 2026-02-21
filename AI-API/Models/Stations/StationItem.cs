using System.Text.Json.Serialization;

namespace AI_API.Models.Stations
{
    public class StationItem
    {
        [JsonPropertyName("lat")]

        public double Lat { get; set; }

        [JsonPropertyName("lon")]

        public double Lon { get; set; }

        [JsonPropertyName("aqi")]
        public string? Aqi { get; set; }

        [JsonPropertyName("station")]
        public StationInfo Station { get; set; } = null!;
    }
}
