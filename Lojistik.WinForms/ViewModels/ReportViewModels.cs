using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WinForms.Services;

namespace Lojistik.WinForms.ViewModels
{
    /// <summary>Grafiklerde kullanılan argüman/değer çifti.</summary>
    public class ChartData
    {
        public string Argument { get; set; }
        public double Value { get; set; }
    }

    public class DashboardViewModel : ViewModelBase
    {
        private readonly Kullanici _currentUser;

        public DashboardViewModel(Kullanici user)
        {
            _currentUser = user;
            LoadData();
        }

        public List<Sevkiyat> Shipments { get; } = new();
        public List<ChartData> ChartData { get; } = new();
        public List<Bildirim> Notifications { get; } = new();

        /// <summary>Günün saatine göre karşılama: "Günaydın, admin".</summary>
        public string Greeting
        {
            get
            {
                int saat = DateTime.Now.Hour;
                string selam = saat < 12 ? "Günaydın" : saat < 18 ? "İyi günler" : "İyi akşamlar";
                return $"{selam}, {_currentUser.KullaniciAdi}";
            }
        }

        public string DateText => DateTime.Now.ToString("d MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR"));

        public string RoleText => _currentUser.Rol == "Şoför"
            ? "Size atanan sevkiyatların özeti"
            : "Sevkiyat operasyonunun güncel özeti";

        private void LoadData()
        {
            var sevkiyatService = ServiceFactory.CreateSevkiyatService();
            var aracService = ServiceFactory.CreateAracService();

            // 1. Sevkiyatları çek
            string sErr = sevkiyatService.Listele(out var tumSevkiyatlar);
            if (!string.IsNullOrEmpty(sErr))
            {
                Notifications.Add(new Bildirim("Sevkiyat verileri alınamadı.", BildirimSeviyesi.Hata));
                tumSevkiyatlar = new List<Sevkiyat>();
            }

            // 2. Filtrele: şoför yalnızca kendi sevkiyatlarını görür (kullanıcının bağlı olduğu SoforId ile)
            var filtrelenmisSevkiyatlar = SevkiyatFiltre.KullaniciyaGore(tumSevkiyatlar, _currentUser);

            // 3. Grid verisi (bekleyenler)
            var bekleyenler = filtrelenmisSevkiyatlar
                .Where(s => s.Durum == "Bekliyor" || s.Durum == "Planlandı" || s.Durum == "Hazırlanıyor")
                .ToList();
            Shipments.AddRange(bekleyenler);

            // 4. Grafik verisi
            ChartData.AddRange(filtrelenmisSevkiyatlar
                .GroupBy(s => s.Durum)
                .Select(g => new ChartData { Argument = g.Key, Value = g.Count() }));

            // 5. Bildirimler (seviyesine göre renkli gösterilir)
            Notifications.Add(new Bildirim($"Oturum açıldı ({_currentUser.Rol}).", BildirimSeviyesi.Basari));

            int? musaitArac = null;
            if (_currentUser.Rol != "Şoför")
            {
                string aErr = aracService.Listele(out var araclar);
                if (string.IsNullOrEmpty(aErr))
                {
                    musaitArac = araclar.Count(a => a.Durum == "Uygun");
                    Notifications.Add(new Bildirim($"Şu an {musaitArac} adet müsait araç var.", BildirimSeviyesi.Bilgi));
                    int servisDisi = araclar.Count(a => a.Durum == "Tamirde" || a.Durum == "Bakımda");
                    if (servisDisi > 0)
                        Notifications.Add(new Bildirim($"{servisDisi} araç bakım/tamirde, sevkiyata atanamaz.", BildirimSeviyesi.Uyari));
                }
            }

            int bugunCikan = filtrelenmisSevkiyatlar.Count(s => s.CikisTarihi.Date == DateTime.Today && s.Durum != "Teslim Edildi");
            if (bugunCikan > 0)
                Notifications.Add(new Bildirim($"Bugün çıkışı planlanan {bugunCikan} sevkiyat var.", BildirimSeviyesi.Bilgi));

            Notifications.Add(bekleyenler.Count > 0
                ? new Bildirim($"Dikkat: {bekleyenler.Count} adet aktif/bekleyen işiniz var!", BildirimSeviyesi.Uyari)
                : new Bildirim("Şu an bekleyen işiniz bulunmamaktadır.", BildirimSeviyesi.Basari));

            // 6. Özet kartları (şoför kendi işlerini, diğer roller tüm filoyu görür)
            int Say(string durum) => filtrelenmisSevkiyatlar.Count(s => s.Durum == durum);
            bool sofor = _currentUser.Rol == "Şoför";
            Stats.Add(new StatItem(sofor ? "Toplam İşim" : "Toplam Sevkiyat", filtrelenmisSevkiyatlar.Count, null, "tüm kayıtlar"));
            Stats.Add(new StatItem("Bekleyen", bekleyenler.Count, "Hazırlanıyor", "çıkış bekliyor"));
            Stats.Add(new StatItem("Yolda", Say("Yolda"), "Yolda", "şu an yolda"));
            Stats.Add(sofor || musaitArac == null
                ? new StatItem("Teslim Edildi", Say("Teslim Edildi"), "Teslim Edildi", "tamamlandı")
                : new StatItem("Müsait Araç", musaitArac.Value, "Uygun", "atamaya hazır"));
        }

        /// <summary>Dashboard'un üstündeki özet kartları.</summary>
        public List<StatItem> Stats { get; } = new();
    }

    /// <summary>Özet kartı: başlık, sayı, renk için ilgili durum (null: nötr) ve kısa açıklama.</summary>
    public record StatItem(string Title, int Value, string Durum, string Hint);

    public enum BildirimSeviyesi { Bilgi, Basari, Uyari, Hata }

    /// <summary>Dashboard bildirimi: mesaj ve önem seviyesi.</summary>
    public record Bildirim(string Mesaj, BildirimSeviyesi Seviye)
    {
        public override string ToString() => Mesaj;
    }

    public class StatisticsViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;

        public StatisticsViewModel()
        {
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            LoadData();
        }

        public List<ChartData> StatusData { get; } = new();
        public List<ChartData> VehicleData { get; } = new();

        private void LoadData()
        {
            string sErr = _sevkiyatService.Listele(out var tumSevkiyatlar);
            if (!string.IsNullOrEmpty(sErr) || tumSevkiyatlar == null) return;

            // 1. Pasta grafik: durum dağılımı
            StatusData.AddRange(tumSevkiyatlar
                .GroupBy(s => s.Durum)
                .Select(g => new ChartData { Argument = g.Key, Value = g.Count() }));

            // 2. Sütun grafik: araç başına sevkiyat
            VehicleData.AddRange(tumSevkiyatlar
                .Where(s => s.Arac != null)
                .GroupBy(s => s.Arac.Plaka)
                .Select(g => new ChartData { Argument = g.Key, Value = g.Count() })
                .OrderByDescending(x => x.Value));
        }
    }

    public class LogsViewModel : ViewModelBase
    {
        private ILogService _logService;

        public List<SystemLog> Logs { get; } = new();

        /// <summary>Ekran açıldığında çağrılır (WPF'teki OnLoadedCommand).</summary>
        public void OnLoaded()
        {
            if (_logService == null)
            {
                try
                {
                    _logService = ServiceFactory.CreateLogService();
                }
                catch (Exception ex)
                {
                    Dialog.Error("Servis hatası: " + ex.Message);
                    return;
                }
            }
            LoadLogs();
        }

        public void LoadLogs()
        {
            if (_logService == null) return;

            Logs.Clear();
            string err = _logService.Listele(out var logList);
            if (!string.IsNullOrEmpty(err))
                Dialog.Error("Loglar yüklenirken hata: " + err);
            else if (logList != null)
                Logs.AddRange(logList);
        }
    }

    /// <summary>Rol bazlı sevkiyat filtresi (Dashboard ve Kanban ortak kullanır).</summary>
    public static class SevkiyatFiltre
    {
        public static List<Sevkiyat> KullaniciyaGore(List<Sevkiyat> tumu, Kullanici kullanici)
        {
            if (kullanici.Rol != "Şoför") return tumu;

            // Şoför kullanıcısı Kullanici.SoforId ile bir şoför kaydına bağlıdır.
            // (Eski sürüm şoförün adında kullanıcı adını arıyordu; "sofor" adı hiçbir şoförle eşleşmiyordu.)
            if (!kullanici.SoforId.HasValue) return new List<Sevkiyat>();
            return tumu.Where(s => s.SoforId == kullanici.SoforId.Value).ToList();
        }
    }
}
