namespace AI_API.Interfaces
{
    public interface ICityCoordinatesService
    {
        string GetCoordinates(string city);
        IEnumerable<string> GetAvailableCities();
    }
}
