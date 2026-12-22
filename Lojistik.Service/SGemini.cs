using Lojistik.Interface;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Lojistik.Service
{
    public class SGemini : IGeminiService
    {
        private string _apiKey;
        private readonly HttpClient _httpClient;
        // Google eski modelleri zamanla kapatıyor; model adı .env'deki GEMINI_MODEL ile değiştirilebilir
        private const string VarsayilanModel = "gemini-3.5-flash-lite";
        private static string ApiUrl
        {
            get
            {
                string model = Environment.GetEnvironmentVariable("GEMINI_MODEL");
                if (string.IsNullOrWhiteSpace(model)) model = VarsayilanModel;
                return $"https://generativelanguage.googleapis.com/v1beta/models/{model.Trim()}:generateContent";
            }
        }

        public SGemini()
        {
            _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            _httpClient = new HttpClient();
        }

        public string AnalyzeRoute(string routeData, out string analysisResult)
        {
            analysisResult = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
                }

                if (string.IsNullOrEmpty(_apiKey))
                {
                    return "Gemini API anahtarı bulunamadı. Lütfen .env dosyasını kontrol edin.";
                }

                var task = AnalyzeRouteAsync(routeData);
                task.Wait();
                analysisResult = task.Result;

                return string.Empty;
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return $"AI analizi sırasında hata oluştu: {message}";
            }
        }

        private async Task<string> AnalyzeRouteAsync(string routeData)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                throw new Exception("Gemini API anahtarı bulunamadı. Lütfen .env dosyasını kontrol edin.");
            }

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = $"Sen bir lojistik ve sevkiyat optimizasyon uzmanısın. Aşağıdaki sevkiyat/rota verilerini analiz et ve riskler, tasarruf önerileri ve tahmini varış süresiyle ilgili kısa, profesyonel bir rapor sun:\n\n{routeData}" }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{ApiUrl}?key={_apiKey}", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Hatası ({response.StatusCode}): {errorContent}");
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using (JsonDocument doc = JsonDocument.Parse(responseJson))
            {
                if (doc.RootElement.TryGetProperty("candidates", out JsonElement candidates) && candidates.GetArrayLength() > 0)
                {
                    var firstCandidate = candidates[0];
                    if (firstCandidate.TryGetProperty("content", out JsonElement contentElem) &&
                        contentElem.TryGetProperty("parts", out JsonElement parts))
                    {
                        // Yeni modeller cevabı birden fazla parçaya bölüyor; "thought" parçaları modelin iç notları, alınmaz
                        var sb = new StringBuilder();
                        foreach (var part in parts.EnumerateArray())
                        {
                            bool dusunce = part.TryGetProperty("thought", out var t) && t.ValueKind == JsonValueKind.True;
                            if (!dusunce && part.TryGetProperty("text", out var metin))
                                sb.Append(metin.GetString());
                        }
                        if (sb.Length > 0) return sb.ToString();
                    }
                }
            }

            return "API'den anlamlı bir yanıt alınamadı.";
        }
    }
}
