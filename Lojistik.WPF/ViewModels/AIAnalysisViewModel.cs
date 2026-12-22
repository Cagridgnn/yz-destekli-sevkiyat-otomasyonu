using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Lojistik.WPF.ViewModels
{
    public class AIAnalysisViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly IGeminiService _geminiService;
        private readonly IWeatherService _weatherService;
        private readonly ITrafficService _trafficService;

        public AIAnalysisViewModel()
        {
            try
            {
                _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Sevkiyat servisi başlatılamadı: {ex.Message}", "Hata", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            try
            {
                _geminiService = ServiceFactory.CreateGeminiService();
            }
            catch (System.Exception ex)
            {
                 System.Windows.MessageBox.Show($"Yapay zeka servisi başlatılamadı: {ex.Message}", "Hata", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            try
            {
                _weatherService = ServiceFactory.CreateWeatherService();
            }
            catch (System.Exception ex)
            {
                // Kritik değil, sessizce geçilebilir veya loglanabilir
                System.Diagnostics.Debug.WriteLine($"Hava durumu servisi hatası: {ex.Message}");
            }

            try
            {
                _trafficService = ServiceFactory.CreateTrafficService();
            }
            catch (System.Exception ex)
            {
                 System.Diagnostics.Debug.WriteLine($"Trafik servisi hatası: {ex.Message}");
            }
            
            LoadShipments();
            
            Prompt = "Seçili sevkiyat için risk analizi ve optimizasyon önerileri oluştur.";
        }

        public ObservableCollection<Sevkiyat> Shipments { get; } = new ObservableCollection<Sevkiyat>();

        private Sevkiyat _selectedShipment;
        public Sevkiyat SelectedShipment
        {
            get => _selectedShipment;
            set => SetProperty(ref _selectedShipment, value, nameof(SelectedShipment));
        }

        private string _prompt;
        public string Prompt
        {
            get => _prompt;
            set => SetProperty(ref _prompt, value, nameof(Prompt));
        }

        private string _resultText;
        public string ResultText
        {
            get => _resultText;
            set => SetProperty(ref _resultText, value, nameof(ResultText));
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value, nameof(IsBusy));
        }

        private void LoadShipments()
        {
            if (_sevkiyatService == null) return;
            try
            {
                Shipments.Clear();
                _sevkiyatService.Listele(out var list);
                if (list != null)
                {
                    foreach (var item in list) Shipments.Add(item);
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Sevkiyat listesi yüklenirken hata oluştu: {ex.Message}", "Hata", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        [Command]
        public async Task Analyze()
        {
            if (SelectedShipment == null)
            {
                System.Windows.MessageBox.Show("Lütfen bir sevkiyat seçiniz.", "Uyarı", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            IsBusy = true;
            ResultText = "Veriler toplanıyor ve analiz yapılıyor, lütfen bekleyiniz...";

            try
            {
                string weatherInfo = "Hava durumu bilgisi alınamadı.";
                string trafficInfo = "Trafik bilgisi alınamadı.";

                await Task.Run(() =>
                {
                    if (_weatherService != null && SelectedShipment.Musteri != null && !string.IsNullOrEmpty(SelectedShipment.Musteri.Adres))
                    {
                         try {
                            var wErr = _weatherService.GetWeatherReport(SelectedShipment.Musteri.Adres, out var wReport);
                            weatherInfo = string.IsNullOrEmpty(wErr) ? wReport : wErr;
                         } catch {}
                    }
                    
                    if (_trafficService != null && SelectedShipment.Musteri != null && !string.IsNullOrEmpty(SelectedShipment.Musteri.Adres))
                    {
                        try {
                            var tErr = _trafficService.GetTrafficReport("Merkez Depo", SelectedShipment.Musteri.Adres, out var tReport);
                            trafficInfo = string.IsNullOrEmpty(tErr) ? tReport : tErr;
                        } catch {}
                    }
                });

                var sevkiyatVerisi = System.Text.Json.JsonSerializer.Serialize(SelectedShipment, new System.Text.Json.JsonSerializerOptions 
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
                    await Task.Run(() =>
                    {
                        string gErr = _geminiService.AnalyzeRoute(fullPrompt, out analysisResult);
                        if (!string.IsNullOrEmpty(gErr)) analysisResult = "Analiz Hatası: " + gErr;
                    });
                }
                else
                {
                    analysisResult = "Yapay zeka servisi başlatılamadığı için analiz yapılamıyor.";
                }

                ResultText = FormatGeminiOutput(analysisResult);
            }
            catch (System.Exception ex)
            {
                ResultText = $"Analiz sırasında beklenmedik hata: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Gemini markdown döndürüyor; TextBox'ta okunaklı olsun diye düz metne ve • maddelerine çevrilir
        private string FormatGeminiOutput(string text)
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

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
