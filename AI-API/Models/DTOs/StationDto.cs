namespace AI_API.Models.DTOs
{
    public record StationDto
    {
        public string Name { get; set; } = "";
        public string StationTime { get; set; } = "";
        public string? Aqi { get; set; }
        public int? AqiValue 
        { 
            get 
            { 
                return int.TryParse(Aqi, out var value) ? value : null; 
            } 
        }
        public IReadOnlyList<double>? Geolocalization { get; set; } = [];

        public string AirQualityLevel
        {
            get
            {
                if (!int.TryParse(Aqi, out var aqiValue))
                    return "Sin datos";

                return aqiValue switch
                {
                    <= 50 => "Good",
                    <= 100 => "Moderate",
                    <= 150 => "Unhealthy for Sensitive Groups",
                    <= 200 => "Unhealthy",
                    <= 300 => "Very Unhealthy",
                    > 300 => "Hazardous"
                };
            }
        }


    }
}
