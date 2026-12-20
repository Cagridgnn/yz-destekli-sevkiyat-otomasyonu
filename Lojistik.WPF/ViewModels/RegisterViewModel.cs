using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Windows;
using Lojistik.WPF.Views;

namespace Lojistik.WPF.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService;

        public RegisterViewModel()
        {
            _authService = ServiceFactory.CreateAuthService();
            _logService = ServiceFactory.CreateLogService();
            Roles = new[] { "Operatör", "Şoför" }; 
        }

        public string Username { get; set; }
        public string Password { get; set; }
        // public string Name { get; set; } // Removed
        // public string Surname { get; set; } // Removed
        public string SelectedRole { get; set; }
        public string[] Roles { get; }

        [Command]
        public void Register()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(SelectedRole))
            {
                MessageBoxService.ShowMessage("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }

            var newUser = new Kullanici
            {
                KullaniciAdi = Username,
                SifreHash = Password, // Servis hashleyecek
                Rol = SelectedRole
            };

            string result = _authService.Register(newUser);

            if (string.IsNullOrEmpty(result))
            {
                MessageBoxService.ShowMessage("Kayıt başarılı! Lütfen giriş yapınız.", "Bilgi", MessageButton.OK, MessageIcon.Information);
                _logService.Info("Kayıt", $"{Username} sisteme kayıt oldu.", Username);
                NavigateToLogin();
            }
            else
            {
                MessageBoxService.ShowMessage("Kayıt hatası: " + result, "Hata", MessageButton.OK, MessageIcon.Error);
            }
        }

        [Command]
        public void NavigateToLogin()
        {
            var loginView = new LoginView();
            Application.Current.MainWindow = loginView;
            loginView.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window is RegisterView)
                {
                    window.Close();
                    break;
                }
            }
        }

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
