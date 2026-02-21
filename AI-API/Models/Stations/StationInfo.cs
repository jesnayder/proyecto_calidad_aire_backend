using System.Text.Json.Serialization;

namespace AI_API.Models.Stations
{
    public class StationInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;
        [JsonPropertyName("time")]
        public string Time { get; set; } = null!;
    }
}
