using System.Text.Json;
using System.Text.Json.Serialization;

namespace AI_API.Models.Stations
{
    public class ApiResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = "";

        [JsonPropertyName("data")]
        public List<StationItem>? Data { get; set; }
    }
}
