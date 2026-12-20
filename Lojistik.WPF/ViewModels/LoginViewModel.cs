using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Windows;
using Lojistik.WPF.Views; // For navigation

namespace Lojistik.WPF.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService;

        public LoginViewModel()
        {
            _authService = ServiceFactory.CreateAuthService();
            _logService = ServiceFactory.CreateLogService();
            Roles = new[] { "Admin", "Operatör", "Şoför" };
        }

        public string UserName { get; set; }
        public string Password { get; set; }
        public string SelectedRole { get; set; }
        public string[] Roles { get; }

        [Command]
        public void Login()
        {
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(SelectedRole))
            {
                MessageBoxService.ShowMessage("Lütfen kullanıcı adı, şifre ve rol seçiniz.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }

            Kullanici girisYapanKullanici;
            string result = _authService.Login(UserName, Password, out girisYapanKullanici);

            if (string.IsNullOrEmpty(result) && girisYapanKullanici != null)
            {
                if (girisYapanKullanici.Rol != SelectedRole)
                {
                    MessageBoxService.ShowMessage("Seçilen rol ile kullanıcının rolü uyuşmuyor.", "Hata", MessageButton.OK, MessageIcon.Error);
                    _logService.Warning("Giriş Hata", $"Hatalı rol seçimi denemesi: {UserName}", "Sistem");
                    return;
                }

                _logService.Info("Giriş", $"{girisYapanKullanici.KullaniciAdi} sisteme giriş yaptı.", girisYapanKullanici.KullaniciAdi);

                try
                {
                    // Ana pencereyi aç
                    var mainView = new Views.MainView();
                    var mainViewModel = new MainViewModel(girisYapanKullanici);
                    mainView.DataContext = mainViewModel;
                    
                    // Uygulamanın ana penceresini değiştir
                    Application.Current.MainWindow = mainView;
                    mainView.Show();
                    
                    // Login penceresini bul ve kapat
                    foreach (Window window in Application.Current.Windows)
                    {
                        if (window is Views.LoginView)
                        {
                            window.Close();
                            break;
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBoxService.ShowMessage($"Uygulama açılırken hata oluştu: {ex.Message}", "Kritik Hata", MessageButton.OK, MessageIcon.Error);
                    _logService.Error("Sistem Hata", $"MainView açılış hatası: {ex.Message}", "Sistem");
                }
            }
            else
            {
                _logService.Warning("Giriş Hata", $"Başarısız giriş denemesi: {UserName} - Sebep: {result}", "Sistem");
                MessageBoxService.ShowMessage(result, "Hata", MessageButton.OK, MessageIcon.Error);
            }
        }

        [Command]
        public void Close()
        {
            Application.Current.Shutdown();
        }

        [Command]
        public void NavigateToRegister()
        {
            var registerView = new RegisterView();
            Application.Current.MainWindow = registerView;
            registerView.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window is LoginView)
                {
                    window.Close();
                    break;
                }
            }
        }

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
