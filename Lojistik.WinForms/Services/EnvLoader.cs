using System.IO;
namespace Lojistik.WinForms.Services
{
    /// <summary>
    /// .env dosyasını yükler: önce çıktı klasörü (kurulu uygulama), yoksa proje klasörü (geliştirme).
    /// </summary>
    public static class EnvLoader
    {
        public static void Load()
        {
            var envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
            if (File.Exists(envPath))
            {
                DotNetEnv.Env.Load(envPath);
                return;
            }

            // Geliştirme ortamında proje klasörüne bak (bin\Debug\net8.0-windows\ -> proje)
            var rootPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\.env"));
            if (File.Exists(rootPath))
            {
                DotNetEnv.Env.Load(rootPath);
            }
        }
    }
}
