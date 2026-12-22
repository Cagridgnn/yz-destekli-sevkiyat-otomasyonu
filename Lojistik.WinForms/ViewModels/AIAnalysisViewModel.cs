using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WinForms.Services;

namespace Lojistik.WinForms.ViewModels
{
    public class AIAnalysisViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly IGeminiService _geminiService;
        private readonly IWeatherService _weatherService;
        private readonly ITrafficService _trafficService;
        private Sevkiyat _selectedShipment;
        private string _prompt;
        private string _resultText;
        private bool _isBusy;

        public AIAnalysisViewModel()
        {
            try { _sevkiyatService = ServiceFactory.CreateSevkiyatService(); }
            catch (Exception ex) { Dialog.Error($"Sevkiyat servisi başlatılamadı: {ex.Message}"); }

            try { _geminiService = ServiceFactory.CreateGeminiService(); }
            catch (Exception ex) { Dialog.Error($"Yapay zeka servisi başlatılamadı: {ex.Message}"); }

            // Hava durumu ve trafik kritik değil, hata olursa sessizce geçilir
            try { _weatherService = ServiceFactory.CreateWeatherService(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Hava durumu servisi hatası: {ex.Message}"); }

            try { _trafficService = ServiceFactory.CreateTrafficService(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Trafik servisi hatası: {ex.Message}"); }

            LoadShipments();

            Prompt = "Seçili sevkiyat için risk analizi ve optimizasyon önerileri oluştur.";
        }

        public List<Sevkiyat> Shipments { get; } = new();

        public Sevkiyat SelectedShipment { get => _selectedShipment; set => SetProperty(ref _selectedShipment, value); }
        public string Prompt { get => _prompt; set => SetProperty(ref _prompt, value); }
        public string ResultText { get => _resultText; set => SetProperty(ref _resultText, value); }
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

        private void LoadShipments()
        {
            if (_sevkiyatService == null) return;
            try
            {
                Shipments.Clear();
                _sevkiyatService.Listele(out var list);
                if (list != null) Shipments.AddRange(list);
            }
            catch (Exception ex)
            {
                Dialog.Error($"Sevkiyat listesi yüklenirken hata oluştu: {ex.Message}");
            }
        }

        public async Task Analyze()
        {
            if (SelectedShipment == null)
            {
                Dialog.Warning("Lütfen bir sevkiyat seçiniz.");
                return;
            }

            IsBusy = true;
            ResultText = "Veriler toplanıyor ve analiz yapılıyor, lütfen bekleyiniz...";
            var shipment = SelectedShipment;

            try
            {
                string weatherInfo = "Hava durumu bilgisi alınamadı.";
                string trafficInfo = "Trafik bilgisi alınamadı.";

                await Task.Run(() =>
                {
                    if (_weatherService != null && shipment.Musteri != null && !string.IsNullOrEmpty(shipment.Musteri.Adres))
                    {
                        try
                        {
                            var wErr = _weatherService.GetWeatherReport(shipment.Musteri.Adres, out var wReport);
                            weatherInfo = string.IsNullOrEmpty(wErr) ? wReport : wErr;
                        }
                        catch { }
                    }

                    if (_trafficService != null && shipment.Musteri != null && !string.IsNullOrEmpty(shipment.Musteri.Adres))
                    {
                        try
                        {
                            var tErr = _trafficService.GetTrafficReport("Merkez Depo", shipment.Musteri.Adres, out var tReport);
                            trafficInfo = string.IsNullOrEmpty(tErr) ? tReport : tErr;
                        }
                        catch { }
                    }
                });

                var sevkiyatVerisi = System.Text.Json.JsonSerializer.Serialize(shipment, new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
                });

                string fullPrompt = $"{Prompt}\n\n" +
                                    $"Müşteri Adresi Hava Durumu Raporu (Anlık/Tahmini):\n{weatherInfo}\n\n" +
                                    $"Rota Trafik Durumu (Canlı/SİMÜLE):\n{trafficInfo}\n\n" +
                                    $"Analiz Edilecek Sevkiyat Verileri:\n{sevkiyatVerisi}\n\n" +
                                    $"Lütfen çıktıyı **ÇOK KISA VE ÖZ** tut. Sadece en önemli riskleri ve önerileri **madde işaretleri (bullet points)** ile listele. " +
                                    $"Her maddeyi mutlaka yeni bir satırda başlat. Uzun paragraflardan kaçın. Okunabilirlik için kısa cümleler kur. Toplam çıktı 5-6 maddeyi geçmesin.";

                string analysisResult = "";
                if (_geminiService != null)
                {
                    // Gemini yoğunken geçici 503/429 döndürür: birkaç saniye arayla tekrar denenir
                    const int denemeSayisi = 3;
                    for (int deneme = 1; deneme <= denemeSayisi; deneme++)
                    {
                        string gErr = null;
                        string sonuc = null;
                        await Task.Run(() => gErr = _geminiService.AnalyzeRoute(fullPrompt, out sonuc));

                        if (string.IsNullOrEmpty(gErr)) { analysisResult = sonuc; break; }
                        if (!GeciciYogunlukHatasi(gErr)) { analysisResult = "Analiz Hatası: " + gErr; break; }
                        if (deneme == denemeSayisi)
                        {
                            analysisResult = "Yapay zeka servisi (Google Gemini) şu an çok yoğun. Bu geçici bir durumdur; " +
                                             "birkaç dakika sonra tekrar \"ANALİZ ET\"e basın.";
                            break;
                        }
                        ResultText = $"Yapay zeka servisi şu an yoğun, tekrar deneniyor ({deneme + 1}/{denemeSayisi})...";
                        await Task.Delay(TimeSpan.FromSeconds(3 * deneme));
                    }
                }
                else
                {
                    analysisResult = "Yapay zeka servisi başlatılamadığı için analiz yapılamıyor.";
                }

                ResultText = FormatGeminiOutput(analysisResult);
            }
            catch (Exception ex)
            {
                ResultText = $"Analiz sırasında beklenmedik hata: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>Gemini'nin "aşırı yoğun / çok fazla istek" gibi geçici hataları (tekrar denemeye değer).</summary>
        public static bool GeciciYogunlukHatasi(string hata) =>
            hata != null && (hata.Contains("ServiceUnavailable") || hata.Contains("503") || hata.Contains("UNAVAILABLE")
                             || hata.Contains("TooManyRequests") || hata.Contains("429") || hata.Contains("high demand"));

        // Gemini markdown döndürüyor; metin kutusunda okunaklı olsun diye düz metne ve • maddelerine çevrilir
        public static string FormatGeminiOutput(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var sb = new System.Text.StringBuilder();
            foreach (var hamSatir in text.Replace("**", "").Replace("\r", "").Split('\n'))
            {
                string satir = hamSatir.Trim().TrimStart('#').Trim();
                if (satir == "*" || satir == "-") continue;                 // içi boş madde işaretleri
                if (satir.StartsWith("* ") || satir.StartsWith("- ")) satir = "• " + satir.Substring(2).Trim();
                else satir = satir.TrimStart('*');                            // tek yıldızlı italik başlıklar
                satir = satir.TrimEnd('*').Trim();
                if (satir.StartsWith("• ") && satir.EndsWith(":")) satir = satir.Substring(2);  // maddeye konmuş başlık

                if (satir.Length == 0)
                {
                    if (sb.Length > 0 && !sb.ToString().EndsWith("\r\n\r\n")) sb.Append("\r\n");
                    continue;
                }
                if (satir.EndsWith(":") && sb.Length > 0 && !sb.ToString().EndsWith("\r\n\r\n")) sb.Append("\r\n");  // başlıktan önce boşluk
                sb.Append(satir).Append("\r\n");
            }
            return sb.ToString().Trim();
        }
    }
}
