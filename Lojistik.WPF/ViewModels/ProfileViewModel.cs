using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Windows;

namespace Lojistik.WPF.ViewModels
{
    public class ProfileViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService;
        private Kullanici _currentUser;

        public ProfileViewModel(Kullanici currentUser)
        {
            _currentUser = currentUser;
            _authService = ServiceFactory.CreateAuthService();
            _logService = ServiceFactory.CreateLogService();

            LoadUserData();
        }

        public string Username { get; set; }
        // public string Name { get; set; } // Removed as not in Entity
        // public string Surname { get; set; } // Removed as not in Entity
        public string Password { get; set; } // New password input
        public string Role { get; set; }

        private void LoadUserData()
        {
            Username = _currentUser.KullaniciAdi;
            Role = _currentUser.Rol;
        }

        [Command]
        public void Save()
        {
            // Kullanıcı adı ve Rol zaten değişmiyor (read-only veya hidden logic)
            // Sadece Şifre güncellenebilir.
            
            if (string.IsNullOrEmpty(Password))
            {
                // Şifre değişmeyecekse uyarı verebiliriz veya işlem yapmayabiliriz.
                // Kullanıcı sadece "Kaydet" dediyse ve şifre girmediyse hata vermeyelim ama değişiklik de yok.
                MessageBoxService.ShowMessage("Değişiklik yapmak için yeni şifre giriniz.", "Bilgi", MessageButton.OK, MessageIcon.Information);
                return;
            }

            var updateModel = new Kullanici
            {
                KullaniciId = _currentUser.KullaniciId,
                KullaniciAdi = Username, // Değiştirilirse buraya gelir
                SifreHash = Password, // Plain text, serviste hashlenecek
                Rol = Role
            };

            string result = _authService.Guncelle(updateModel);

            if (string.IsNullOrEmpty(result))
            {
                MessageBoxService.ShowMessage("Profil başarıyla güncellendi.", "Bilgi", MessageButton.OK, MessageIcon.Information);
                _logService.Info("Profil", $"{Username} şifresini güncelledi.", Username);
                
                // Current user'ı güncelle ki UI yansısın (gerçi password UI'da plain text görünmez)
                // _currentUser.SifreHash updatedModel'den gelmiyor, servisten dönmedi.
                // Önemli değil, oturumdaki user nesnesi hashli kalsın.
            }
            else
            {
                MessageBoxService.ShowMessage("Güncelleme hatası: " + result, "Hata", MessageButton.OK, MessageIcon.Error);
            }
        }

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
