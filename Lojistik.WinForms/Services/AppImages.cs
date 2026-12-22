using System.IO;
namespace Lojistik.WinForms.Services
{
    /// <summary>Gömülü (EmbeddedResource) resim ve ikonlara erişim.</summary>
    public static class AppImages
    {
        private static Image _defaultTaxi;
        private static Image _loginLogo;

        public static Image DefaultTaxi => _defaultTaxi ??= LoadImage("Lojistik.WinForms.Images.default_taxi.png");
        public static Image LoginLogo => _loginLogo ??= LoadImage("Lojistik.WinForms.Images.login_logo.png");

        public static Icon AppIcon
        {
            get
            {
                using var s = typeof(AppImages).Assembly.GetManifestResourceStream("Lojistik.WinForms.app_icon.ico");
                return s == null ? null : new Icon(s);
            }
        }

        /// <summary>Araç resmini dosyadan yükler; yol boş/geçersizse varsayılan resmi döndürür.</summary>
        public static Image LoadVehicleImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return DefaultTaxi;
            try
            {
                // Dosyayı kilitlememek için belleğe kopyalanır
                using var fs = File.OpenRead(path);
                using var img = Image.FromStream(fs);
                return new Bitmap(img);
            }
            catch
            {
                return DefaultTaxi;
            }
        }

        private static Image LoadImage(string name)
        {
            using var s = typeof(AppImages).Assembly.GetManifestResourceStream(name);
            if (s == null) return null;
            using var img = Image.FromStream(s);
            return new Bitmap(img);
        }
    }
}
