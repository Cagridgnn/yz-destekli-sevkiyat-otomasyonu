using System.Configuration;
using System.Data;
using System.Windows;
using DevExpress.Xpf.Core;

namespace Lojistik.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public App()
    {
        // HTTPS bağlantı güvenliği için TLS 1.2'yi zorla
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        
        // OpenStreetMap gibi servisler için User-Agent ayarla (Eski DevExpress sürümleri için workaround)
        // UserAgent ayarı kaldırıldı (Geçersiz özellik)
        
        this.DispatcherUnhandledException += App_DispatcherUnhandledException;
    }

    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"Beklenmedik bir hata oluştu: {e.Exception.Message}\n\n{e.Exception.StackTrace}", "Uygulama Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true; // Uygulamanın kapanmasını engelle
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // .env dosyasını yükle
        var envPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
        if (System.IO.File.Exists(envPath))
        {
            DotNetEnv.Env.Load(envPath);
        }
        else
        {
            // Geliştirme ortamında ana dizine bak
            var rootPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\.env"));
            if (System.IO.File.Exists(rootPath))
            {
                DotNetEnv.Env.Load(rootPath);
            }
        }

        // DevExpress Temasını ayarla (Örn: Office2019Colorful)
        ApplicationThemeHelper.ApplicationThemeName = Theme.Office2019ColorfulName;

        // GridControl sonsuz yükseklik hatasını engelle (Performans uyarısına rağmen güvenli mod)
        // DevExpress.Xpf.Grid.CompatibilitySettings.AllowInfiniteGridSize = true;
    }
}

