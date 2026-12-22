using DevExpress.XtraEditors;
using Lojistik.Entities;
using Lojistik.WinForms.Forms;
using Lojistik.WinForms.Services;

namespace Lojistik.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // HTTPS bağlantı güvenliği için TLS 1.2'yi zorla
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            ApplicationConfiguration.Initialize();

            // Beklenmeyen hatalarda uygulama kapanmasın, kullanıcıya gösterilsin
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
                XtraMessageBox.Show($"Beklenmedik bir hata oluştu: {e.Exception.Message}\n\n{e.Exception.StackTrace}",
                    "Uygulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);

            EnvLoader.Load();

            AppSetup.Apply();

            // Giriş -> Ana form -> (Çıkış Yap) -> tekrar Giriş döngüsü
            while (true)
            {
                Kullanici user;
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                    user = login.GirisYapanKullanici;
                }

                using var main = new MainForm(user);
                Application.Run(main);
                if (!main.CikisYapildi) return;
            }
        }
    }
}
