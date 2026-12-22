using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WinForms.Services;
using System.ComponentModel;

namespace Lojistik.WinForms.ViewModels
{
    public class VehicleManagementViewModel : ViewModelBase
    {
        private IAracService _aracService;
        private ISevkiyatService _sevkiyatService;
        private ILogService _logService;
        private readonly Kullanici _currentUser;

        public VehicleManagementViewModel(Kullanici user)
        {
            _currentUser = user;
        }

        public BindingList<Arac> Vehicles { get; } = new();
        public List<string> StatusList { get; } = new() { "Uygun", "Sevkiyatta", "Bakımda", "Tamirde" };

        public bool CanManageAll => _currentUser.Rol == "Admin" || _currentUser.Rol == "Operatör";

        /// <summary>Ekran açıldığında çağrılır (WPF'teki OnLoadedCommand).</summary>
        public void OnLoaded()
        {
            try
            {
                _aracService ??= ServiceFactory.CreateAracService();
                _sevkiyatService ??= ServiceFactory.CreateSevkiyatService();
                _logService ??= ServiceFactory.CreateLogService();
            }
            catch (Exception ex)
            {
                Dialog.Error("Servis başlatma hatası: " + ex.Message);
                return;
            }
            LoadData();
        }

        private void LoadData()
        {
            Vehicles.Clear();
            string err = _aracService.Listele(out var allVehicles);
            if (!string.IsNullOrEmpty(err))
            {
                Dialog.Error("Araç listesi alınamadı: " + err);
                return;
            }

            if (_currentUser.Rol == "Şoför")
            {
                // Şoför yalnızca aktif sevkiyatındaki aracı görür
                if (!_currentUser.SoforId.HasValue) return;
                _sevkiyatService.Listele(out var allShipments);
                var activeShipment = allShipments?.FirstOrDefault(s =>
                    s.SoforId == _currentUser.SoforId.Value &&
                    (s.Durum == "Hazırlanıyor" || s.Durum == "Yolda" || s.Durum == "Planlandı"));
                var myVehicle = activeShipment == null ? null : allVehicles.FirstOrDefault(a => a.AracId == activeShipment.AracId);
                if (myVehicle != null) Vehicles.Add(myVehicle);
            }
            else if (allVehicles != null)
            {
                foreach (var v in allVehicles) Vehicles.Add(v);
            }
        }

        public AracFormViewModel CreateAracFormViewModel() => new AracFormViewModel(StatusList);

        /// <summary>Araç formu kaydedip kapandıktan sonra çağrılır.</summary>
        public void OnVehicleAdded(AracFormViewModel vm)
        {
            if (vm.Eklenen == null) return;
            Vehicles.Add(vm.Eklenen);
            _logService.Info("Ekleme", $"Araç eklendi: {vm.Eklenen.Plaka}", _currentUser.KullaniciAdi);
        }

        public void DeleteVehicle(Arac arac)
        {
            if (arac == null || !CanManageAll) return;
            if (!Dialog.Confirm($"{arac.Plaka} plakalı araç silinsin mi?", "Silme Onayı")) return;

            string err = _aracService.Sil(arac.AracId);
            if (!string.IsNullOrEmpty(err))
            {
                Dialog.Warning(err, "Silinemedi");
                return;
            }

            Vehicles.Remove(arac);
            _logService.Info("Silme", $"Araç silindi: {arac.Plaka}", _currentUser.KullaniciAdi);
        }

        public void UpdateVehicle(Arac arac)
        {
            if (arac == null) return;
            string result = _aracService.Guncelle(arac);
            if (string.IsNullOrEmpty(result))
            {
                _logService.Info("Araç Güncelleme", $"Araç durumu güncellendi: {arac.Plaka} - {arac.Durum}", _currentUser.KullaniciAdi);
            }
            else
            {
                Dialog.Error("Güncelleme hatası: " + result);
                LoadData();
            }
        }

        public void ChangeStatus(Arac arac, string yeniDurum)
        {
            if (arac == null || arac.Durum == yeniDurum) return;
            arac.Durum = yeniDurum;
            UpdateVehicle(arac);
        }

        /// <summary>Dosya seçim penceresi ekranda açılır; seçilen yol buraya verilir.</summary>
        public void SelectImage(Arac arac, string fileName)
        {
            if (arac == null || string.IsNullOrEmpty(fileName)) return;
            // İdealde resim uygulama klasörüne kopyalanır; şimdilik yol kaydediliyor (WPF sürümüyle aynı)
            arac.ResimYolu = fileName;
            UpdateVehicle(arac);

            var index = Vehicles.IndexOf(arac);
            if (index != -1) Vehicles.ResetItem(index); // Kart yenilensin
        }
    }

    public class AracFormViewModel : ViewModelBase
    {
        private readonly IAracService _aracService = ServiceFactory.CreateAracService();

        public AracFormViewModel(IEnumerable<string> statusList)
        {
            StatusList = statusList;
        }

        public IEnumerable<string> StatusList { get; }
        public string Plaka { get; set; }
        public string MarkaModel { get; set; }
        public decimal KapasiteKg { get; set; } = 10000;
        public string Durum { get; set; } = "Uygun";

        /// <summary>Kayıt başarılıysa eklenen araç, iptal edildiyse null.</summary>
        public Arac Eklenen { get; private set; }

        public bool Save()
        {
            if (string.IsNullOrWhiteSpace(Plaka) || string.IsNullOrWhiteSpace(MarkaModel))
            {
                Dialog.Warning("Plaka ve marka/model boş olamaz.");
                return false;
            }
            if (KapasiteKg <= 0)
            {
                Dialog.Warning("Kapasite 0'dan büyük olmalıdır.");
                return false;
            }

            var arac = new Arac
            {
                Plaka = Plaka.Trim().ToUpperInvariant(),
                MarkaModel = MarkaModel.Trim(),
                KapasiteKg = KapasiteKg,
                Durum = Durum,
                ResimYolu = string.Empty
            };
            string err = _aracService.Ekle(arac);
            if (!string.IsNullOrEmpty(err))
            {
                Dialog.Error(err);
                return false;
            }

            Eklenen = arac;
            return true;
        }
    }
}
