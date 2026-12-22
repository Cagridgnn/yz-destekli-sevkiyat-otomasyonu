using Lojistik.Entities;
using Lojistik.WinForms.Services;

namespace Lojistik.WinForms.ViewModels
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

        public string Title { get; }
        public Kullanici CurrentUser => _currentUser;
        public List<ModuleViewModel> Modules { get; private set; }

        /// <summary>Menüde seçilen modülün ViewModel'ini oluşturur (WPF'teki NavigateToModule).</summary>
        public object CreateContent(ModuleViewModel module)
        {
            switch (module.ViewName)
            {
                case "ViewDashboard": return new DashboardViewModel(_currentUser);
                case "ViewShipment": return new ShipmentPlanningViewModel(_currentUser);
                case "ViewKanban": return new KanbanViewModel(_currentUser);
                case "ViewAIAnalysis": return new AIAnalysisViewModel();
                case "ViewStatistics": return new StatisticsViewModel();
                case "ViewLogs": return new LogsViewModel();
                case "ViewProfile": return new ProfileViewModel(_currentUser);
                case "ViewVehicleManagement": return new VehicleManagementViewModel(_currentUser);
                case "ViewCustomers": return new MusteriYonetimiViewModel(_currentUser);
                case "ViewDrivers": return new SoforYonetimiViewModel(_currentUser);
                default: return null;
            }
        }

        private void InitializeModules()
        {
            Modules = new List<ModuleViewModel>();

            // 1. Dashboard (Herkes) - En üstte, varsayılan
            Modules.Add(new ModuleViewModel("Dashboard", "📊", "ViewDashboard"));

            // 2. Operasyonel İşlemler (Admin ve Operatör)
            if (_currentUser.Rol == "Admin" || _currentUser.Rol == "Operatör")
            {
                Modules.Add(new ModuleViewModel("Sevkiyat Planlama", "🚚", "ViewShipment"));
                Modules.Add(new ModuleViewModel("Kanban Takip", "📋", "ViewKanban"));
                Modules.Add(new ModuleViewModel("Yapay Zeka Analiz", "🤖", "ViewAIAnalysis"));
            }
            else if (_currentUser.Rol == "Şoför")
            {
                Modules.Add(new ModuleViewModel("İşlerim (Kanban)", "📋", "ViewKanban"));
            }

            // 3. Raporlama ve Yönetim (Sadece Admin ve Operatör)
            if (_currentUser.Rol == "Admin" || _currentUser.Rol == "Operatör")
            {
                Modules.Add(new ModuleViewModel("Araç Yönetimi", "🚛", "ViewVehicleManagement"));
                Modules.Add(new ModuleViewModel("Müşteriler", "🏢", "ViewCustomers"));
                Modules.Add(new ModuleViewModel("Şoförler", "👷", "ViewDrivers"));
                Modules.Add(new ModuleViewModel("İstatistikler", "📈", "ViewStatistics"));
            }

            // 4. Sistem Yönetimi (Sadece Admin)
            if (_currentUser.Rol == "Admin")
            {
                Modules.Add(new ModuleViewModel("Sistem Logları", "📜", "ViewLogs"));
            }

            // 5. Profil
            Modules.Add(new ModuleViewModel("Profil", "👤", "ViewProfile"));

            // 6. Çıkış Yap (En altta)
            Modules.Add(new ModuleViewModel("Çıkış Yap", "🚪", "ActionLogout"));
        }

        /// <summary>Onay alınırsa çıkışı loglar ve true döner; form girişe geri döner.</summary>
        public bool Logout()
        {
            if (!Dialog.Confirm("Çıkış yapmak istiyor musunuz?", "Oturumu Kapat")) return false;
            ServiceFactory.CreateLogService().Info("Çıkış", $"{_currentUser.KullaniciAdi} çıkış yaptı.", _currentUser.KullaniciAdi);
            return true;
        }
    }

    public class ModuleViewModel
    {
        public ModuleViewModel(string title, string icon, string viewName)
        {
            Title = title;
            Icon = icon;
            ViewName = viewName;
        }

        public string Title { get; }
        public string Icon { get; }
        public string ViewName { get; }
        public bool IsAction => ViewName.StartsWith("Action");
    }
}
