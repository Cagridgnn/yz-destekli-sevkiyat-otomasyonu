using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WinForms.Services;
using System.ComponentModel;

namespace Lojistik.WinForms.ViewModels
{
    public class MapItemModel
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    public class ShipmentPlanningViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly IWeatherService _weatherService;
        private readonly Kullanici _currentUser;
        private Sevkiyat _selectedShipment;

        public ShipmentPlanningViewModel(Kullanici user)
        {
            _currentUser = user;
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            _weatherService = ServiceFactory.CreateWeatherService();
        }

        public BindingList<Sevkiyat> Shipments { get; } = new();
        public List<MapItemModel> MapItems { get; } = new();

        /// <summary>Harita noktaları (arka planda koordinatlar bulunduktan sonra) değişince tetiklenir.</summary>
        public event EventHandler MapItemsChanged;

        public Sevkiyat SelectedShipment
        {
            get => _selectedShipment;
            set
            {
                if (SetProperty(ref _selectedShipment, value))
                {
                    OnPropertyChanged(nameof(CanEditShipment));
                    OnPropertyChanged(nameof(CanDeleteShipment));
                }
            }
        }

        public bool CanEditShipment => SelectedShipment != null;
        public bool CanDeleteShipment => SelectedShipment != null;

        public Task Refresh() => LoadShipments();

        /// <summary>Yeni sevkiyat formunun ViewModel'i (form ekranı açar, kapanınca Refresh çağrılır).</summary>
        public AddShipmentViewModel CreateAddShipmentViewModel() => new AddShipmentViewModel();

        public AddShipmentViewModel CreateEditShipmentViewModel() =>
            SelectedShipment == null ? null : new AddShipmentViewModel(SelectedShipment);

        public async Task DeleteShipment()
        {
            if (SelectedShipment == null) return;
            var s = SelectedShipment;
            if (!Dialog.Confirm($"{s.SevkiyatId} numaralı sevkiyat ({s.Musteri?.Unvan}) silinsin mi?", "Silme Onayı")) return;

            string err = _sevkiyatService.Sil(s.SevkiyatId);
            if (!string.IsNullOrEmpty(err))
            {
                Dialog.Error(err);
                return;
            }
            ServiceFactory.CreateLogService().Info("Silme", $"Sevkiyat silindi: #{s.SevkiyatId}", _currentUser.KullaniciAdi);
            await Refresh();
        }

        private async Task LoadShipments()
        {
            Shipments.Clear();
            MapItems.Clear();

            string sErr = _sevkiyatService.Listele(out var sevkiyatlar);
            if (!string.IsNullOrEmpty(sErr)) return;

            foreach (var s in sevkiyatlar) Shipments.Add(s);

            // Adreslerin koordinatları arka planda bulunur; await sonrası UI iş parçacığına dönülür
            var bulunanlar = await Task.Run(() =>
            {
                var liste = new List<MapItemModel>();
                foreach (var sevkiyat in sevkiyatlar)
                {
                    if (sevkiyat.Musteri == null || string.IsNullOrEmpty(sevkiyat.Musteri.Adres)) continue;
                    string err = _weatherService.GetCoordinates(sevkiyat.Musteri.Adres, out double lat, out double lon);
                    if (string.IsNullOrEmpty(err))
                    {
                        liste.Add(new MapItemModel
                        {
                            Latitude = lat,
                            Longitude = lon,
                            Title = $"{sevkiyat.Musteri.Unvan} ({sevkiyat.Durum})",
                            Description = $"Araç: {sevkiyat.Arac?.Plaka}\nVarış: {sevkiyat.TahminiVaris:d}"
                        });
                    }
                }
                return liste;
            });

            MapItems.AddRange(bulunanlar);
            if (MapItems.Count == 0)
            {
                MapItems.Add(new MapItemModel { Latitude = 41.0082, Longitude = 28.9784, Title = "İstanbul (Varsayılan)", Description = "" });
            }
            MapItemsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public class AddShipmentViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly IMusteriService _musteriService;
        private readonly IAracService _aracService;
        private readonly ISoforService _soforService;
        private readonly int? _editingSevkiyatId;

        public AddShipmentViewModel(Sevkiyat existingSevkiyat = null)
        {
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            _musteriService = ServiceFactory.CreateMusteriService();
            _aracService = ServiceFactory.CreateAracService();
            _soforService = ServiceFactory.CreateSoforService();

            DepartureDate = DateTime.Now;
            ArrivalDate = DateTime.Now.AddDays(1);

            LoadData();

            if (existingSevkiyat != null)
            {
                _editingSevkiyatId = existingSevkiyat.SevkiyatId;

                // Kayıtlar ID ile eşleştirilir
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

        public bool IsEdit => _editingSevkiyatId.HasValue;
        public string Title => IsEdit ? "Sevkiyat Güncelle" : "Yeni Sevkiyat Ekle";

        public List<Musteri> Customers { get; } = new();
        public List<Arac> Vehicles { get; } = new();
        public List<Sofor> Drivers { get; } = new();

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
            if (musteriler != null) Customers.AddRange(musteriler);

            _aracService.Listele(out var araclar);
            if (araclar != null) Vehicles.AddRange(araclar);

            _soforService.Listele(out var soforler);
            if (soforler != null) Drivers.AddRange(soforler);
        }

        /// <summary>Doğrulamalardan geçip kaydedilirse true döner (form kapanır).</summary>
        public bool Save()
        {
            if (SelectedCustomer == null || SelectedVehicle == null || SelectedDriver == null)
            {
                Dialog.Warning("Lütfen tüm alanları doldurunuz.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(CargoType) || CargoAmount <= 0)
            {
                Dialog.Warning("Yük cinsi boş olamaz ve miktar 0'dan büyük olmalıdır.");
                return false;
            }
            if (ArrivalDate < DepartureDate)
            {
                Dialog.Warning("Tahmini varış, çıkış tarihinden önce olamaz.");
                return false;
            }
            // Teslim edilmiş bir kaydın düzeltilmesine izin ver; yeni/aktif sevkiyatta araç ve şoför uygun olmalı
            if (Status != "Teslim Edildi" && (SelectedVehicle.Durum == "Tamirde" || SelectedVehicle.Durum == "Bakımda"))
            {
                Dialog.Warning($"{SelectedVehicle.Plaka} plakalı araç şu an {SelectedVehicle.Durum.ToLower()}, başka bir araç seçin.");
                return false;
            }
            if (Status != "Teslim Edildi" && !SelectedDriver.AktifMi)
            {
                Dialog.Warning($"{SelectedDriver.AdSoyad} pasif durumda, aktif bir şoför seçin.");
                return false;
            }
            if (CargoAmount > SelectedVehicle.KapasiteKg)
            {
                Dialog.Warning($"Yük miktarı aracın kapasitesini ({SelectedVehicle.KapasiteKg} kg) aşıyor.");
                return false;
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
                Dialog.Error("İşlem hatası: " + err);
                return false;
            }
            return true;
        }
    }

    public class KanbanViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly ILogService _logService;
        private readonly Kullanici _currentUser;

        public KanbanViewModel(Kullanici user)
        {
            _currentUser = user;
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            _logService = ServiceFactory.CreateLogService();
            LoadData();
        }

        public BindingList<Sevkiyat> Shipments { get; } = new();

        /// <summary>Kanban sütunları (sevkiyat durumları), soldan sağa iş akışı sırasıyla.</summary>
        public string[] Statuses { get; } = { "Hazırlanıyor", "Yolda", "Teslim Edildi" };

        public void LoadData()
        {
            Shipments.Clear();
            string err = _sevkiyatService.Listele(out var tumSevkiyatlar);
            if (!string.IsNullOrEmpty(err)) return;

            // Şoför yalnızca kendisine (Kullanici.SoforId) atanmış sevkiyatları görür
            foreach (var s in SevkiyatFiltre.KullaniciyaGore(tumSevkiyatlar, _currentUser)) Shipments.Add(s);
        }

        /// <summary>Kart başka bir sütuna taşındığında çağrılır; hata olursa durum geri alınır.</summary>
        public bool UpdateStatus(Sevkiyat sevkiyat, string newStatus)
        {
            string oldStatus = sevkiyat.Durum;
            if (oldStatus == newStatus) return true;
            sevkiyat.Durum = newStatus;

            string result = _sevkiyatService.Guncelle(sevkiyat);

            if (!string.IsNullOrEmpty(result))
            {
                sevkiyat.Durum = oldStatus;
                Dialog.Error("Güncelleme hatası: " + result);
                LoadData();
                return false;
            }

            _logService.Info("Sevkiyat", $"Sevkiyat #{sevkiyat.SevkiyatId} durumu değiştirildi: {oldStatus} -> {newStatus}", _currentUser.KullaniciAdi);
            return true;
        }
    }
}
