using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace Lojistik.WPF.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly Kullanici _currentUser;

        public MainViewModel(Kullanici user)
        {
            _currentUser = user;
            Title = $"Lojistik Otomasyonu - Hoşgeldiniz, {_currentUser.KullaniciAdi} ({_currentUser.Rol})";
            InitializeModules();
        }

        public string Title { get; private set; }

        public ObservableCollection<ModuleViewModel> Modules { get; private set; }

        private object _currentContent;
        public object CurrentContent
        {
            get => _currentContent;
            set => SetValue(ref _currentContent, value);
        }

        private ModuleViewModel _selectedModule;
        public ModuleViewModel SelectedModule
        {
            get => _selectedModule;
            set
            {
                SetValue(ref _selectedModule, value);
                if (_selectedModule != null)
                {
                    NavigateToModule(_selectedModule);
                }
            }
        }

        private void NavigateToModule(ModuleViewModel module)
        {
            switch (module.ViewName)
            {
                case "ViewDashboard":
                    CurrentContent = new DashboardViewModel(_currentUser);
                    break;
                case "ViewShipment":
                    CurrentContent = new ShipmentPlanningViewModel();
                    break;
                case "ViewKanban":
                    CurrentContent = new KanbanViewModel(_currentUser);
                    break;
                case "ViewAIAnalysis":
                    CurrentContent = new AIAnalysisViewModel();
                    break;
                case "ViewStatistics":
                    CurrentContent = new StatisticsViewModel();
                    break;
                case "ViewLogs":
                    CurrentContent = new LogsViewModel();
                    break;
                case "ViewProfile":
                    CurrentContent = new ProfileViewModel(_currentUser);
                    break;
                case "ActionLogout":
                    Logout();
                    break;
                case "ViewVehicleManagement":
                    CurrentContent = new VehicleManagementViewModel(_currentUser);
                    break;
                case "ViewCustomers":
                    CurrentContent = new MusteriYonetimiViewModel(_currentUser);
                    break;
                case "ViewDrivers":
                    CurrentContent = new SoforYonetimiViewModel(_currentUser);
                    break;
                default:
                    CurrentContent = null; 
                    break;
            }
        }

        private void InitializeModules()
        {
            Modules = new ObservableCollection<ModuleViewModel>();

            // 1. Dashboard (Herkes) - En üstte, varsayılan
            Modules.Add(new ModuleViewModel("📊 Dashboard", "Dashboard", "ViewDashboard"));
            
            // 2. Operasyonel İşlemler (Admin ve Operatör)
            if (_currentUser.Rol == "Admin" || _currentUser.Rol == "Operatör")
            {
                Modules.Add(new ModuleViewModel("🚚 Sevkiyat Planlama", "ShipmentPlanning", "ViewShipment"));
                Modules.Add(new ModuleViewModel("📋 Kanban Takip", "Kanban", "ViewKanban"));
                Modules.Add(new ModuleViewModel("🤖 Yapay Zeka Analiz", "AIAnalysis", "ViewAIAnalysis"));
            }
            else if (_currentUser.Rol == "Şoför")
            {
                Modules.Add(new ModuleViewModel("📋 İşlerim (Kanban)", "Kanban", "ViewKanban"));
                // Modules.Add(new ModuleViewModel("🚛 Aracım", "Vehicle", "ViewVehicleManagement"));
            }

            // 3. Raporlama ve Yönetim (Sadece Admin ve Operatör)
            if (_currentUser.Rol == "Admin" || _currentUser.Rol == "Operatör")
            {
                Modules.Add(new ModuleViewModel("🚛 Araç Yönetimi", "Vehicle", "ViewVehicleManagement"));
                Modules.Add(new ModuleViewModel("🏢 Müşteriler", "Customers", "ViewCustomers"));
                Modules.Add(new ModuleViewModel("👷 Şoförler", "Drivers", "ViewDrivers"));
                Modules.Add(new ModuleViewModel("📈 İstatistikler", "Statistics", "ViewStatistics"));
            }

            // 4. Sistem Yönetimi (Sadece Admin)
            if (_currentUser.Rol == "Admin")
            {
                Modules.Add(new ModuleViewModel("📜 Sistem Logları", "Logs", "ViewLogs"));
            }

            // 5. Profil (Önceki diğer modüllerden sonra)
            Modules.Add(new ModuleViewModel("👤 Profil", "Profile", "ViewProfile"));

            // 6. Çıkış Yap (En altta)
            Modules.Add(new ModuleViewModel("🚪 Çıkış Yap", "Logout", "ActionLogout"));

            // İlk açılışta Dashboard seçilsin
            SelectedModule = Modules.FirstOrDefault(); 
        }

        [Command]
        public void Logout()
        {
            if (MessageBoxService.ShowMessage("Çıkış yapmak istiyor musunuz?", "Oturumu Kapat", MessageButton.YesNo, MessageIcon.Question) == MessageResult.Yes)
            {
                 ServiceFactory.CreateLogService().Info("Çıkış", $"{_currentUser.KullaniciAdi} çıkış yaptı.", _currentUser.KullaniciAdi);
                 
                 // Yeni login ekranı
                 var loginView = new Views.LoginView();
                 Application.Current.MainWindow = loginView;
                 loginView.Show();
                 
                 // Mevcut pencereyi (MainView) kapat
                 foreach (Window window in Application.Current.Windows)
                 {
                     if (window is Views.MainView)
                     {
                         window.Close();
                         break;
                     }
                 }
            }
        }

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }

    public class ModuleViewModel : ViewModelBase
    {
        public ModuleViewModel(string title, string icon, string viewName)
        {
            Title = title;
            Icon = icon; // Icon logic will be handled in View or Resource
            ViewName = viewName;
        }

        public string Title { get; }
        public string Icon { get; }
        public string ViewName { get; }
    }
}
