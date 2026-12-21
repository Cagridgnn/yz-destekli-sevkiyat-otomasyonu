using DevExpress.Mvvm;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace Lojistik.WPF.ViewModels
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
            Vehicles = new ObservableCollection<Arac>();
            StatusList = new ObservableCollection<string> { "Uygun", "Sevkiyatta", "Bakımda", "Tamirde" };
            
            OnLoadedCommand = new DelegateCommand(OnLoaded);
            UpdateVehicleCommand = new DelegateCommand<Arac>(UpdateVehicle);
            SelectImageCommand = new DelegateCommand<Arac>(SelectImage);
            AddVehicleCommand = new DelegateCommand(AddVehicle, () => CanManageAll);
            DeleteVehicleCommand = new DelegateCommand<Arac>(DeleteVehicle, _ => CanManageAll);
        }

        public ICommand AddVehicleCommand { get; private set; }
        public ICommand DeleteVehicleCommand { get; private set; }

        public void AddVehicle()
        {
            var vm = new AracFormViewModel(StatusList);
            var view = new Views.AracFormView { DataContext = vm };
            view.ShowDialog();
            if (vm.Eklenen == null) return;

            Vehicles.Add(vm.Eklenen);
            _logService.Info("Ekleme", $"Araç eklendi: {vm.Eklenen.Plaka}", _currentUser.KullaniciAdi);
        }

        public void DeleteVehicle(Arac arac)
        {
            if (arac == null) return;
            if (MessageBoxService.ShowMessage($"{arac.Plaka} plakalı araç silinsin mi?", "Silme Onayı", MessageButton.YesNo, MessageIcon.Question) != MessageResult.Yes)
                return;

            string err = _aracService.Sil(arac.AracId);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBoxService.ShowMessage(err, "Silinemedi", MessageButton.OK, MessageIcon.Warning);
                return;
            }

            Vehicles.Remove(arac);
            _logService.Info("Silme", $"Araç silindi: {arac.Plaka}", _currentUser.KullaniciAdi);
        }

        public ICommand OnLoadedCommand { get; private set; }
        public ICommand UpdateVehicleCommand { get; private set; }
        public ICommand SelectImageCommand { get; private set; }

        public void OnLoaded()
        {
            try 
            {
                if (_aracService == null) _aracService = ServiceFactory.CreateAracService();
                if (_sevkiyatService == null) _sevkiyatService = ServiceFactory.CreateSevkiyatService();
                if (_logService == null) _logService = ServiceFactory.CreateLogService();
            }
            catch (System.Exception ex)
            {
                 MessageBoxService.ShowMessage("Servis başlatma hatası: " + ex.Message, "Hata", MessageButton.OK, MessageIcon.Error);
                 return;
            }

            LoadData();
        }

        public ObservableCollection<Arac> Vehicles { get; private set; }
        public ObservableCollection<string> StatusList { get; private set; }

        public bool CanManageAll => _currentUser.Rol == "Admin" || _currentUser.Rol == "Operatör";

        private void LoadData()
        {
            Vehicles.Clear();
            string err = _aracService.Listele(out var allVehicles);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBoxService.ShowMessage("Araç listesi alınamadı: " + err, "Hata", MessageButton.OK, MessageIcon.Error);
                return;
            }

            if (allVehicles == null || allVehicles.Count == 0)
            {
                 // MessageBoxService.ShowMessage("Veritabanında kayıtlı araç bulunamadı.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
            }

            if (_currentUser.Rol == "Şoför") 
            {
                if (_currentUser.SoforId.HasValue)
                {
                    _sevkiyatService.Listele(out var allShipments);
                    if (allShipments != null)
                    {
                        var activeShipment = allShipments.FirstOrDefault(s => 
                            s.SoforId == _currentUser.SoforId.Value && 
                            (s.Durum == "Hazırlanıyor" || s.Durum == "Yolda" || s.Durum == "Planlandı"));

                        if (activeShipment != null)
                        {
                            var myVehicle = allVehicles.FirstOrDefault(a => a.AracId == activeShipment.AracId);
                            if (myVehicle != null)
                            {
                                Vehicles.Add(myVehicle);
                            }
                        }
                    }
                }
            }
            else
            {
                if (allVehicles != null)
                {
                    foreach (var v in allVehicles)
                    {
                        Vehicles.Add(v);
                    }
                }
            }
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
                MessageBoxService.ShowMessage("Güncelleme hatası: " + result, "Hata", MessageButton.OK, MessageIcon.Error);
                LoadData();
            }
        }

        public void SelectImage(Arac arac)
        {
            if (arac == null) return;

            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == true)
            {
                // Resim yolunu kaydet
                // İdealde resmi proje klasörüne kopyalamak gerekir ama şimdilik yolu kaydediyoruz.
                arac.ResimYolu = openFileDialog.FileName;
                UpdateVehicle(arac);
                
                // UI tetiklemesi için
                var index = Vehicles.IndexOf(arac);
                if (index != -1)
                {
                    Vehicles[index] = arac; // Liste yenilensin diye
                }
            }
        }

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
