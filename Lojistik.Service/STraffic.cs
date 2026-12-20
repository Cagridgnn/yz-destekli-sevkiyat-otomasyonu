using Lojistik.Interface;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Lojistik.Service
{
    public class STraffic : ITrafficService
    {
        private readonly IGoogleMapsService _googleMapsService;

        public STraffic()
        {
            _googleMapsService = new SGoogleMaps();
        }

        public string GetTrafficReport(string origin, string destination, out string report)
        {
            report = string.Empty;
            try
            {
                var task = GetTrafficReportAsync(origin, destination);
                task.Wait();
                report = task.Result;
                return string.Empty;
            }
            catch (Exception ex)
            {
                 var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                 return "Trafik servisi hatası: " + message;
            }
        }

        private async Task<string> GetTrafficReportAsync(string origin, string destination)
        {
            try 
            {
                // Fix: Calling synchronous GetRoute Wrapper? No, SGoogleMaps has blocking GetRoute, or private async?
                // I need to use the method exposed by Interface.
                // Protocol: string GetRoute(origin, dest, out response)
                
                string error = _googleMapsService.GetRoute(origin, destination, out var routeData);
                
                if (!string.IsNullOrEmpty(error))
                {
                    return error;
                }

                if (routeData == null || routeData.Routes == null || routeData.Routes.Count == 0)
                {
                    return "Google Maps verisi alınamadı (API Key veya Kota sorunu olabilir).";
                }

                var leg = routeData.Routes.First().Legs.First();
                
                string trafficStatus = "Akıcı";
                string delayInfo = "Gecikme Yok";
                int normalDuration = leg.Duration.Value;
                int trafficDuration = leg.DurationInTraffic != null ? leg.DurationInTraffic.Value : normalDuration;

                // Gecikme hesapla (Saniye cinsinden)
                int delaySeconds = trafficDuration - normalDuration;
                
                if (delaySeconds > 300) // 5 dakikadan fazla gecikme
                {
                     trafficStatus = "Yoğun";
                     int delayMin = delaySeconds / 60;
                     delayInfo = $"{delayMin} dakika gecikme";
                }
                
                if (delaySeconds > 1800) // 30 dakika
                {
                     trafficStatus = "Çok Yoğun";
                }

                return $"Güzergah: {leg.StartAddress} -> {leg.EndAddress}\n" +
                       $"Normal Süre: {leg.Duration.Text}\n" +
                       $"Trafikte Tahmini Süre: {(leg.DurationInTraffic?.Text ?? leg.Duration.Text)}\n" +
                       $"Trafik Durumu: {trafficStatus} ({delayInfo})";
            }
            catch (Exception ex)
            {
                return "Trafik servisi hatası: " + ex.Message;
            }
        }
    }
}
