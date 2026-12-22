using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace Lojistik.WPF.ViewModels
{
    public class AddShipmentViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly IMusteriService _musteriService;
        private readonly IAracService _aracService;
        private readonly ISoforService _soforService;

        private int? _editingSevkiyatId = null;

        public AddShipmentViewModel(Sevkiyat existingSevkiyat = null)
        {
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            _musteriService = ServiceFactory.CreateMusteriService();
            _aracService = ServiceFactory.CreateAracService();
            _soforService = ServiceFactory.CreateSoforService();

            Customers = new ObservableCollection<Musteri>();
            Vehicles = new ObservableCollection<Arac>();
            Drivers = new ObservableCollection<Sofor>();

            DepartureDate = DateTime.Now;
            ArrivalDate = DateTime.Now.AddDays(1);

            LoadData();

            if (existingSevkiyat != null)
            {
                _editingSevkiyatId = existingSevkiyat.SevkiyatId;
                
                // Match items by ID
                SelectedCustomer = Customers.FirstOrDefault(x => x.MusteriId == existingSevkiyat.MusteriId);
                SelectedVehicle = Vehicles.FirstOrDefault(x => x.AracId == existingSevkiyat.AracId);
                SelectedDriver = Drivers.FirstOrDefault(x => x.SoforId == existingSevkiyat.SoforId);

                CargoType = existingSevkiyat.YukCinsi;
                CargoAmount = (int)existingSevkiyat.YukMiktariKg;
                DepartureDate = existingSevkiyat.CikisTarihi;
                ArrivalDate = existingSevkiyat.TahminiVaris ?? DateTime.Now.AddDays(1);
                Status = existingSevkiyat.Durum;
            }
        }

        public ObservableCollection<Musteri> Customers { get; }
        public ObservableCollection<Arac> Vehicles { get; }
        public ObservableCollection<Sofor> Drivers { get; }

        public Musteri SelectedCustomer { get; set; }
        public Arac SelectedVehicle { get; set; }
        public Sofor SelectedDriver { get; set; }
        public string CargoType { get; set; }
        public int CargoAmount { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        public string Status { get; set; } = "Hazırlanıyor";
        public string[] StatusList { get; } = { "Hazırlanıyor", "Yolda", "Teslim Edildi" };

        private void LoadData()
        {
            _musteriService.Listele(out var musteriler);
            if (musteriler != null)
                foreach (var item in musteriler) Customers.Add(item);

            _aracService.Listele(out var araclar);
            if (araclar != null)
                foreach (var item in araclar) Vehicles.Add(item);

            _soforService.Listele(out var soforler);
            if (soforler != null)
                foreach (var item in soforler) Drivers.Add(item);
        }

        [Command]
        public void Save()
        {
            if (SelectedCustomer == null || SelectedVehicle == null || SelectedDriver == null)
            {
                MessageBoxService.ShowMessage("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(CargoType) || CargoAmount <= 0)
            {
                MessageBoxService.ShowMessage("Yük cinsi boş olamaz ve miktar 0'dan büyük olmalıdır.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }
            if (ArrivalDate < DepartureDate)
            {
                MessageBoxService.ShowMessage("Tahmini varış, çıkış tarihinden önce olamaz.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }
            // Teslim edilmiş bir kaydın düzeltilmesine izin ver; yeni/aktif sevkiyatta araç ve şoför uygun olmalı
            if (Status != "Teslim Edildi" && (SelectedVehicle.Durum == "Tamirde" || SelectedVehicle.Durum == "Bakımda"))
            {
                MessageBoxService.ShowMessage($"{SelectedVehicle.Plaka} plakalı araç şu an {SelectedVehicle.Durum.ToLower()}, başka bir araç seçin.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }
            if (Status != "Teslim Edildi" && !SelectedDriver.AktifMi)
            {
                MessageBoxService.ShowMessage($"{SelectedDriver.AdSoyad} pasif durumda, aktif bir şoför seçin.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }
            if (CargoAmount > SelectedVehicle.KapasiteKg)
            {
                MessageBoxService.ShowMessage($"Yük miktarı aracın kapasitesini ({SelectedVehicle.KapasiteKg} kg) aşıyor.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }

            var sevkiyat = new Sevkiyat
            {
                MusteriId = SelectedCustomer.MusteriId,
                AracId = SelectedVehicle.AracId,
                SoforId = SelectedDriver.SoforId,
                YukCinsi = CargoType,
                YukMiktariKg = CargoAmount,
                CikisTarihi = DepartureDate,
                TahminiVaris = ArrivalDate,
                Durum = Status
            };

            string err;
            if (_editingSevkiyatId.HasValue)
            {
                sevkiyat.SevkiyatId = _editingSevkiyatId.Value;
                err = _sevkiyatService.Guncelle(sevkiyat);
            }
            else
            {
                err = _sevkiyatService.Ekle(sevkiyat);
            }

            if (!string.IsNullOrEmpty(err))
            {
                MessageBoxService.ShowMessage("İşlem hatası: " + err, "Hata", MessageButton.OK, MessageIcon.Error);
                return;
            }

            CurrentWindowService.Close();
        }

        [Command]
        public void Cancel()
        {
            CurrentWindowService.Close();
        }

        public ICurrentWindowService CurrentWindowService => GetService<ICurrentWindowService>();
        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
