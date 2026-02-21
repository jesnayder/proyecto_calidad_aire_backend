using AI_API.Interfaces;

namespace AI_API.Services
{
    public class CityCoordinatesService : ICityCoordinatesService
    {
        private readonly Dictionary<string, string> _coordinates = new Dictionary<string, string>
        {
            {"New York", "40.4774,-74.2591,40.9176,-73.7004" },
            {"Los Angeles", "33.7037,-118.6682,34.3373,-118.1553" },
            {"Medellin", "6.0913,-75.6525,6.3373,-75.5003" },
            {"Bogota", "4.4696,-74.2235,4.8366,-73.9864" },
            {"Shanghai", "30.6608,120.8544,31.8680,122.0582" },
            {"Londres", "51.2868,-0.5103,51.6919,0.3340" },
            {"Madrid", "40.3120,-3.8889,40.6437,-3.5179" },
            {"Paris", "48.8156,2.2242,48.9021,2.4699" }
        };
        public string GetCoordinates(string city)
        {
            Console.WriteLine("Esta llegando a getcoordinates: "+ city);
            if (!_coordinates.TryGetValue(city, out var coordinates))
                throw new ArgumentException($"City '{city}' is not supported.");

            return coordinates;
        }

        public IEnumerable<string> GetAvailableCities()
    => _coordinates.Keys;

    }
}
