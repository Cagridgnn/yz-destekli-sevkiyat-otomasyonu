using Lojistik.Interface;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Lojistik.Service
{
    public class SWeather : IWeatherService
    {
        private readonly HttpClient _httpClient;

        public SWeather()
        {
            _httpClient = new HttpClient();
            // User-Agent is required by OpenStreetMap Nominatim
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "LojistikOtomasyonApp/1.0");
        }

        public string GetWeatherReport(string address, out string report)
        {
            report = string.Empty;
            try
            {
                var task = GetWeatherReportAsync(address);
                task.Wait();
                report = task.Result;
                return string.Empty;
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return "Hava durumu servisi hatası: " + message;
            }
        }

        public string GetCoordinates(string address, out double lat, out double lon)
        {
            lat = 0;
            lon = 0;
            try
            {
                var task = GetCoordinatesAsync(address);
                task.Wait();
                var result = task.Result;
                if (result.HasValue)
                {
                    lat = result.Value.lat;
                    lon = result.Value.lon;
                    return string.Empty;
                }
                return "Koordinat bulunamadı.";
            }
            catch (Exception ex)
            {
                return $"Koordinat hatası: {ex.Message}";
            }
        }

        private async Task<string> GetWeatherReportAsync(string address)
        {
            try
            {
                // 1. Geocoding (Address -> Lat/Lon) via Nominatim
                var coordinates = await GetCoordinatesAsync(address);
                if (coordinates == null)
                    return "Konum bilgisi bulunamadığı için hava durumu alınamadı.";

                // 2. Weather Data via Open-Meteo
                return await GetWeatherDataAsync(coordinates.Value.lat, coordinates.Value.lon);
            }
            catch (Exception ex)
            {
                return $"Hava durumu servisinde hata: {ex.Message}";
            }
        }

        private async Task<(double lat, double lon)?> GetCoordinatesAsync(string address)
        {
            try
            {
                string url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json&limit=1";
                var response = await _httpClient.GetStringAsync(url);
                
                using (JsonDocument doc = JsonDocument.Parse(response))
                {
                    if (doc.RootElement.GetArrayLength() > 0)
                    {
                        var element = doc.RootElement[0];
                        double lat = double.Parse(element.GetProperty("lat").GetString(), System.Globalization.CultureInfo.InvariantCulture);
                        double lon = double.Parse(element.GetProperty("lon").GetString(), System.Globalization.CultureInfo.InvariantCulture);
                        return (lat, lon);
                    }
                }
            }
            catch
            {
                // Geocoding fails silently or returns null
            }
            return null;
        }

        private async Task<string> GetWeatherDataAsync(double lat, double lon)
        {
            try
            {
                // Fetching temperature, weather code, wind speed
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}&longitude={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}&current=temperature_2m,weather_code,wind_speed_10m";
                var response = await _httpClient.GetStringAsync(url);

                using (JsonDocument doc = JsonDocument.Parse(response))
                {
                    var current = doc.RootElement.GetProperty("current");
                    double temp = current.GetProperty("temperature_2m").GetDouble();
                    double wind = current.GetProperty("wind_speed_10m").GetDouble();
                    int code = current.GetProperty("weather_code").GetInt32();

                    string condition = DecodeWeatherCode(code);

                    return $"Sıcaklık: {temp}°C, Durum: {condition}, Rüzgar: {wind} km/s";
                }
            }
            catch (Exception ex)
            {
                return $"Hava durumu verisi çekilemedi: {ex.Message}";
            }
        }

        private string DecodeWeatherCode(int code)
        {
            // Simple WMO Weather interpretation codes
            return code switch
            {
                0 => "Açık",
                1 => "Çoğunlukla Açık",
                2 => "Parçalı Bulutlu",
                3 => "Kapalı",
                45 or 48 => "Sisli",
                51 or 53 or 55 => "Çiseleme",
                99 => "Fırtınalı",
                61 or 63 or 65 => "Yağmurlu",
                71 or 73 or 75 => "Karlı",
                95 or 96 => "Fırtınalı",
                _ => "Bilinmiyor"
            };
        }
    }
}
