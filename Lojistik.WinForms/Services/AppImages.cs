using System.IO;
namespace Lojistik.WinForms.Services
{
    /// <summary>Gömülü (EmbeddedResource) resim ve ikonlara erişim.</summary>
    public static class AppImages
    {
        private static Image _defaultTaxi;
        private static Image _loginLogo;

        public static Image DefaultTaxi => _defaultTaxi ??= LoadImage("Lojistik.WinForms.Images.default_taxi.png");
        // Logo dosyasının kenarlarında tarama artığı ince çizgiler var; kenarlardan %2 kırpılarak gösterilir
        public static Image LoginLogo => _loginLogo ??= CropEdges(LoadImage("Lojistik.WinForms.Images.login_logo.png"), 0.02);

        /// <summary>Resmin sol üst köşesindeki renk; resim kutusunun zemini buna ayarlanınca boşluklar göze batmaz.</summary>
        public static Color EdgeColor(Image image) =>
            image is Bitmap bmp && bmp.Width > 2 && bmp.Height > 2 ? bmp.GetPixel(2, 2) : Color.White;

        private static Image CropEdges(Image source, double ratio)
        {
            if (source == null) return null;
            int dx = (int)(source.Width * ratio), dy = (int)(source.Height * ratio);
            var area = new Rectangle(dx, dy, source.Width - 2 * dx, source.Height - 2 * dy);
            var result = new Bitmap(area.Width, area.Height);
            using (var g = Graphics.FromImage(result))
                g.DrawImage(source, new Rectangle(0, 0, area.Width, area.Height), area, GraphicsUnit.Pixel);
            source.Dispose();
            return result;
        }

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
