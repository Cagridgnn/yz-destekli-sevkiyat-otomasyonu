using Lojistik.Entities;
using Lojistik.Interface;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Lojistik.Service
{
    public class SGoogleMaps : IGoogleMapsService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        private const string DirectionsApiUrl = "https://maps.googleapis.com/maps/api/directions/json";

        public SGoogleMaps()
        {
            _apiKey = Environment.GetEnvironmentVariable("GOOGLE_MAPS_API_KEY");
            _httpClient = new HttpClient();
        }

        public string GetRoute(string origin, string destination, out GoogleRouteResponse response)
        {
            response = null;
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    return "Google Maps API key not found in environment variables.";
                }

                var task = GetRouteAsync(origin, destination);
                task.Wait();
                response = task.Result;
                
                if (response == null)
                    return "Rota bulunamadı veya API hatası.";

                return string.Empty;
            }
            catch (Exception ex)
            {
               var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
               return $"Google Maps hatası: {message}";
            }
        }

        private async Task<GoogleRouteResponse> GetRouteAsync(string origin, string destination)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return null;
            }

            try
            {
                var url = $"{DirectionsApiUrl}?origin={Uri.EscapeDataString(origin)}&destination={Uri.EscapeDataString(destination)}&key={_apiKey}&language=tr&departure_time=now";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<GoogleRouteResponse>(json, options);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
