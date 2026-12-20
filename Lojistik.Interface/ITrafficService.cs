namespace Lojistik.Interface
{
    public interface ITrafficService
    {
        string GetTrafficReport(string origin, string destination, out string report);
    }
}
