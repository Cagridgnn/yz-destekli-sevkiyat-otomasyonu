using DevExpress.Mvvm;
using Lojistik.Entities;
using Lojistik.WPF.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Lojistik.WPF.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly Kullanici _currentUser;

        public DashboardViewModel(Kullanici user)
        {
            _currentUser = user;
            LoadData();
        }

        public ObservableCollection<Sevkiyat> Shipments { get; private set; }
        public ObservableCollection<ChartDataPoint> ChartData { get; private set; }
        public ObservableCollection<string> Notifications { get; private set; }

        private void LoadData()
        {
            Shipments = new ObservableCollection<Sevkiyat>();
            ChartData = new ObservableCollection<ChartDataPoint>();
            Notifications = new ObservableCollection<string>();

            // Servisleri oluştur
            var sevkiyatService = ServiceFactory.CreateSevkiyatService();
            var aracService = ServiceFactory.CreateAracService();

            // 1. Sevkiyatları Çek
            string sErr = sevkiyatService.Listele(out var tumSevkiyatlar);
            if (!string.IsNullOrEmpty(sErr))
            {
                Notifications.Add("Hata: Sevkiyat verileri alınamadı.");
                tumSevkiyatlar = new List<Sevkiyat>();
            }

            // 2. Filtrele
            List<Sevkiyat> filtrelenmisSevkiyatlar;
            if (_currentUser.Rol == "Şoför")
            {
                 // Şoför filtresi: AdSoyad içinde kullanıcı adı geçiyor mu? (Basit bir kontrol, ID daha iyi olurdu ama mevcut yapı böyle)
                 filtrelenmisSevkiyatlar = tumSevkiyatlar
                        .Where(s => s.Sofor != null && s.Sofor.AdSoyad.Contains(_currentUser.KullaniciAdi))
                        .ToList();
            }
            else
            {
                filtrelenmisSevkiyatlar = tumSevkiyatlar;
            }

            // 3. Grid Verisi (Bekleyenler)
            var bekleyenler = filtrelenmisSevkiyatlar
                    .Where(s => s.Durum == "Bekliyor" || s.Durum == "Planlandı" || s.Durum == "Hazırlanıyor")
                    .ToList();
            
            foreach (var item in bekleyenler) Shipments.Add(item);

            // 4. Grafik Verisi
            var durumGruplari = filtrelenmisSevkiyatlar
                    .GroupBy(s => s.Durum)
                    .Select(g => new ChartDataPoint(g.Key, g.Count()));
            
            foreach (var item in durumGruplari) ChartData.Add(item);

            // 5. Bildirimler
            Notifications.Add($"Hoş geldin, {_currentUser.KullaniciAdi} ({_currentUser.Rol})");
            Notifications.Add("Sistem başarıyla başlatıldı.");

            if (_currentUser.Rol != "Şoför")
            {
                string aErr = aracService.Listele(out var araclar);
                if (string.IsNullOrEmpty(aErr))
                {
                    int musaitArac = araclar.Count(a => a.Durum == "Müsait");
                    Notifications.Add($"Şu an {musaitArac} adet müsait araç var.");
                }
            }

            if (bekleyenler.Count > 0)
            {
                Notifications.Add($"Dikkat: {bekleyenler.Count} adet aktif/bekleyen işiniz var!");
            }
            else
            {
                Notifications.Add("Şu an bekleyen işiniz bulunmamaktadır.");
            }
        }
    }

    public class ChartDataPoint
    {
        public ChartDataPoint(string argument, double value)
        {
            Argument = argument;
            Value = value;
        }
        public string Argument { get; }
        public double Value { get; }
    }
}
