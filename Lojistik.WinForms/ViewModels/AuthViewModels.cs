using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WinForms.Services;

namespace Lojistik.WinForms.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService;
        private string _userName;
        private string _password;
        private string _selectedRole;

        public LoginViewModel()
        {
            _authService = ServiceFactory.CreateAuthService();
            _logService = ServiceFactory.CreateLogService();
            Roles = new[] { "Admin", "Operatör", "Şoför" };
        }

        public string UserName { get => _userName; set => SetProperty(ref _userName, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string SelectedRole { get => _selectedRole; set => SetProperty(ref _selectedRole, value); }
        public string[] Roles { get; }

        /// <summary>Giriş başarılıysa kullanıcıyı, değilse null döndürür (mesajları kendisi gösterir).</summary>
        public Kullanici Login()
        {
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(SelectedRole))
            {
                Dialog.Warning("Lütfen kullanıcı adı, şifre ve rol seçiniz.");
                return null;
            }

            string result = _authService.Login(UserName, Password, out Kullanici girisYapanKullanici);

            if (string.IsNullOrEmpty(result) && girisYapanKullanici != null)
            {
                if (girisYapanKullanici.Rol != SelectedRole)
                {
                    Dialog.Error("Seçilen rol ile kullanıcının rolü uyuşmuyor.");
                    _logService.Warning("Giriş Hata", $"Hatalı rol seçimi denemesi: {UserName}", "Sistem");
                    return null;
                }

                _logService.Info("Giriş", $"{girisYapanKullanici.KullaniciAdi} sisteme giriş yaptı.", girisYapanKullanici.KullaniciAdi);
                return girisYapanKullanici;
            }

            _logService.Warning("Giriş Hata", $"Başarısız giriş denemesi: {UserName} - Sebep: {result}", "Sistem");
            Dialog.Error(result);
            return null;
        }
    }

    public class RegisterViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService;
        private string _username;
        private string _password;
        private string _selectedRole;

        public RegisterViewModel()
        {
            _authService = ServiceFactory.CreateAuthService();
            _logService = ServiceFactory.CreateLogService();
            Roles = new[] { "Operatör", "Şoför" };
        }

        public string Username { get => _username; set => SetProperty(ref _username, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string SelectedRole { get => _selectedRole; set => SetProperty(ref _selectedRole, value); }
        public string[] Roles { get; }

        /// <summary>Kayıt başarılıysa true döner; form girişe geri döner.</summary>
        public bool Register()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(SelectedRole))
            {
                Dialog.Warning("Lütfen tüm alanları doldurunuz.");
                return false;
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
                Dialog.Info("Kayıt başarılı! Lütfen giriş yapınız.");
                _logService.Info("Kayıt", $"{Username} sisteme kayıt oldu.", Username);
                return true;
            }

            Dialog.Error("Kayıt hatası: " + result);
            return false;
        }
    }

    public class ProfileViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService;
        private readonly Kullanici _currentUser;
        private string _password;

        public ProfileViewModel(Kullanici currentUser)
        {
            _currentUser = currentUser;
            _authService = ServiceFactory.CreateAuthService();
            _logService = ServiceFactory.CreateLogService();
            Username = _currentUser.KullaniciAdi;
            Role = _currentUser.Rol;
            SessionStart = DateTime.Now;
        }

        public string Username { get; }
        public string Role { get; }
        public DateTime SessionStart { get; }

        /// <summary>Rolün erişebildiği modüller (menüyle aynı kuraldan: MainViewModel).</summary>
        public List<string> Modules => new MainViewModel(_currentUser).Modules
            .Where(m => !m.IsAction && m.ViewName != "ViewProfile")
            .Select(m => m.Title).ToList();

        public string RoleDescription => Role switch
        {
            "Admin" => "Tüm modüllere ve sistem loglarına erişebilir.",
            "Operatör" => "Sevkiyat, filo, müşteri ve raporlama işlemlerini yönetir.",
            "Şoför" => "Kendisine atanan sevkiyatları görür ve durumlarını günceller.",
            _ => ""
        };
        public string Password { get => _password; set => SetProperty(ref _password, value); }

        public void Save()
        {
            // Kullanıcı adı ve rol değişmiyor; sadece şifre güncellenebilir.
            if (string.IsNullOrEmpty(Password))
            {
                Dialog.Info("Değişiklik yapmak için yeni şifre giriniz.");
                return;
            }

            var updateModel = new Kullanici
            {
                KullaniciId = _currentUser.KullaniciId,
                KullaniciAdi = Username,
                SifreHash = Password, // Plain text, serviste hashlenecek
                Rol = Role
            };

            string result = _authService.Guncelle(updateModel);

            if (string.IsNullOrEmpty(result))
            {
                Dialog.Info("Profil başarıyla güncellendi.");
                _logService.Info("Profil", $"{Username} şifresini güncelledi.", Username);
                Password = string.Empty;
            }
            else
            {
                Dialog.Error("Güncelleme hatası: " + result);
            }
        }
    }
}
