using DevExpress.XtraMap;
using System.IO;
using System.Net.Http;

namespace Lojistik.WinForms.Modules
{
    /// <summary>
    /// OpenStreetMap (veya MapTiler) karolarını kendisi indirip diskte önbelleğe alan karo kaynağı
    /// (ImageTileDataProvider ile kullanılır).
    /// DevExpress'in yerleşik OpenStreetMapDataProvider indiricisinin istekleri OSM tarafından
    /// "Access blocked (418)" ile reddedildiği için karolar uygulamayı tanıtan User-Agent ile buradan indirilir.
    /// Önbellek OSM kullanım politikasının da istediği bir şeydir (aynı karo tekrar tekrar istenmez).
    /// </summary>
    public class CachedTileSource : IImageTileSource
    {
        private const string UserAgent = "YZSevkiyatOtomasyonu/1.0 (Firat Universitesi ogrenci projesi)";

        private static readonly HttpClient Http = CreateClient();
        private readonly string _template;
        private readonly string _cacheDir;

        /// <param name="template">{z}, {x}, {y} yer tutuculu karo adresi.</param>
        /// <param name="cacheName">Önbellek alt klasörü (farklı harita kaynakları karışmasın).</param>
        public CachedTileSource(string template, string cacheName)
        {
            _template = template;
            Name = cacheName;
            _cacheDir = Path.Combine(Path.GetTempPath(), "YZSevkiyatOtomasyonu", "tiles", cacheName);
        }

        public string Name { get; }
        public bool CanDisposeSourceImage => true;

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", UserAgent);
            return client;
        }

        /// <summary>Karolar arka plan iş parçacığında istenir; burada beklemek arayüzü kilitlemez.</summary>
        public Image GetImage(int x, int y, int level, Size size)
        {
            string file = Path.Combine(_cacheDir, level.ToString(), x.ToString(), y + ".png");
            try
            {
                byte[] bytes;
                if (File.Exists(file))
                {
                    bytes = File.ReadAllBytes(file);
                }
                else
                {
                    string url = _template.Replace("{z}", level.ToString())
                                          .Replace("{x}", x.ToString())
                                          .Replace("{y}", y.ToString());
                    using var response = Http.GetAsync(url).GetAwaiter().GetResult();
                    if (!response.IsSuccessStatusCode) return null;
                    bytes = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                    Directory.CreateDirectory(Path.GetDirectoryName(file));
                    File.WriteAllBytes(file, bytes);
                }
                using var ms = new MemoryStream(bytes);
                using var img = Image.FromStream(ms);
                return new Bitmap(img);
            }
            catch
            {
                return null; // ağ yoksa karo boş kalır, harita çalışmaya devam eder
            }
        }
    }
}
