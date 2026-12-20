using Lojistik.Entities;
using System.Threading.Tasks;

namespace Lojistik.Interface
{
    public interface IGoogleMapsService
    {
        string GetRoute(string origin, string destination, out GoogleRouteResponse response);
    }
}
