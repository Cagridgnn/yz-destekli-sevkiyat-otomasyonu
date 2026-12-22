using Lojistik.Entities;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Forms
{
    public class LoginForm : AuthFormBase
    {
        private readonly LoginViewModel _vm = new();

        public Kullanici GirisYapanKullanici { get; private set; }

        public LoginForm() : base("Lojistik Otomasyonu - Giriş", "Devam etmek için hesabınıza giriş yapın.",
            "Kullanıcı adınızı giriniz", "Şifrenizi giriniz", "Tekrar hoş geldiniz")
        {
            CmbRole.Properties.Items.AddRange(_vm.Roles);
            Bind(TxtUser, "EditValue", _vm, nameof(_vm.UserName));
            Bind(TxtPassword, "EditValue", _vm, nameof(_vm.Password));
            Bind(CmbRole, "EditValue", _vm, nameof(_vm.SelectedRole));

            var btnLogin = Ui.PrimaryButton("Giriş Yap");
            Ui.AddControl(FormLayout.Root, btnLogin, 45);
            AcceptButton = null;
            btnLogin.Click += (s, e) => DoLogin();
            TxtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };

            var register = AddLink("<color=gray>Hesabınız yok mu?</color> <href>Kayıt Olun</href>");
            register.HyperlinkClick += (s, e) => OpenRegister();
            var close = AddLink("<href>Kapat</href>", Color.Gray);
            close.HyperlinkClick += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void DoLogin()
        {
            var user = _vm.Login();
            if (user == null) return;
            GirisYapanKullanici = user;
            DialogResult = DialogResult.OK;
            Close();
        }

        // WPF sürümünde olduğu gibi giriş penceresi gizlenir, kayıt penceresi açılır; kapanınca geri gelinir
        private void OpenRegister()
        {
            Hide();
            using (var register = new RegisterForm()) register.ShowDialog();
            Show();
        }
    }

    public class RegisterForm : AuthFormBase
    {
        private readonly RegisterViewModel _vm = new();

        public RegisterForm() : base("Lojistik Otomasyonu - Kayıt Ol", "Birkaç bilgiyle hemen başlayın.",
            "Kullanıcı adınızı belirleyin", "Güçlü bir şifre giriniz", "Hesap oluşturun")
        {
            CmbRole.Properties.Items.AddRange(_vm.Roles);
            Bind(TxtUser, "EditValue", _vm, nameof(_vm.Username));
            Bind(TxtPassword, "EditValue", _vm, nameof(_vm.Password));
            Bind(CmbRole, "EditValue", _vm, nameof(_vm.SelectedRole));

            var btnRegister = Ui.PrimaryButton("Kayıt Ol");
            Ui.AddControl(FormLayout.Root, btnRegister, 45);
            btnRegister.Click += (s, e) => { if (_vm.Register()) Close(); };

            var login = AddLink("<color=gray>Zaten hesabınız var mı?</color> <href>Giriş Yapın</href>");
            login.HyperlinkClick += (s, e) => Close();
        }
    }
}
