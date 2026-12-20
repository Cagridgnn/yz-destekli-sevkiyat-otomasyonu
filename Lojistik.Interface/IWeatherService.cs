namespace Lojistik.Interface
{
    public interface IWeatherService
    {
        string GetWeatherReport(string address, out string report);
        string GetCoordinates(string address, out double lat, out double lon);
    }
}
