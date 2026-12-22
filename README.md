# YZ Destekli Sevkiyat Otomasyonu

Sevkiyat planlama, filo yönetimi ve raporlamayı tek yerde toplayan, Google Gemini ile operasyon verilerini yorumlayan bir C# / Windows Forms masaüstü uygulaması. Fırat Üniversitesi YMH219 Nesne Tabanlı Programlama dersi dönem projesidir.

## Proje raporu

- [Rapor (PDF)](docs/rapor/Rapor-onizleme.pdf)
- [Rapor (Word)](docs/rapor/Rapor.docx)
- [UML ve ER diyagramları](docs/diyagramlar)

## Özellikler

- **Giriş / Kayıt:** Admin, Operatör ve Şoför rolleri; menü role göre açılır (Sistem Logları yalnızca Admin'de, şoför yalnızca kendi işlerini görür).
- **Dashboard:** Durum dağılımı pasta grafiği, bekleyen/aktif sevkiyatlar ve sistem bildirimleri.
- **Sevkiyat planlama:** Sevkiyat listesi, OpenStreetMap haritasında teslimat noktaları, ekle / güncelle / sil ve PDF'e aktarma.
- **Sevkiyat formu doğrulamaları:** Zorunlu alanlar, yük > 0, varış ≥ çıkış, araç kapasitesi, tamirdeki/bakımdaki araç ve pasif şoför engeli.
- **Kanban panosu:** Sevkiyatlar duruma göre sütunlarda kart olarak; kartı sürükleyerek durum değiştirilir.
- **YZ analiz:** Seçilen sevkiyat için hava durumu ve trafik bilgisiyle Gemini'den risk/öneri özeti.
- **Filo yönetimi:** Araç kartları (resim, durum değiştirme, ekleme/silme), müşteri ve şoför kayıtları (grid üzerinde CRUD).
- **İstatistikler:** Durum dağılımı ve araç başına sevkiyat grafikleri.
- **Log kayıtları:** Giriş, ekleme, silme, güncelleme gibi tüm hareketlerin izlenmesi.

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Dil / Framework | C#, .NET 8 |
| Arayüz | Windows Forms + DevExpress WinForms 25.1.3 (Grid, TileView/Kanban, Charts, Map, Layout, AccordionControl) |
| Veritabanı | SQL Server (Express) |
| ORM | Entity Framework Core 8 |
| Yapay zeka | Google Gemini API (`gemini-3.5-flash-lite`, HttpClient ile; `.env`de `GEMINI_MODEL` ile değiştirilebilir) |
| Harita | OpenStreetMap karoları (`.env`de `MAPTILER_API_KEY` varsa MapTiler) |
| Diğer | DotNetEnv (`.env` ile gizli bilgi yönetimi) |

## Proje yapısı

| Katman | Görev |
|---|---|
| `Lojistik.WinForms` | Arayüz: formlar/modüller (`Forms`, `Modules`) ve iş kurallarını taşıyan ViewModel'ler (`ViewModels`) |
| `Lojistik.Service` | İş mantığı, Gemini / hava durumu / trafik servisleri |
| `Lojistik.Interface` | Servis arayüzleri |
| `Lojistik.Entities` | Veritabanı varlık sınıfları |
| `Lojistik.Infrastructure` | DbContext ve migration'lar |
| `Lojistik.Migrator` | Şema güncelleme aracı |
| `Lojistik.Seeder` | Başlangıç verileri |

### Arayüz mimarisi

- Formlar incedir; doğrulama ve iş kuralları ViewModel'lerdedir. ViewModel'ler servisleri yalnızca arayüzler üzerinden (`ServiceFactory` → `IAracService`, `ISevkiyatService` …) kullanır, kullanıcıya mesajı `IDialogService` ile gösterir.
- `ViewModelBase`: `INotifyPropertyChanged` tabanı (WinForms veri bağlama ile çalışır).
- `CrudViewModelBase<T>` ve `CrudModuleBase<T>`: grid üzerinde ekle/güncelle/sil yapan ekranların generic soyut tabanları; Müşteriler ve Şoförler bunlardan türer, yalnızca servis çağrılarını, doğrulamayı ve kolonları tanımlar.
- `ModuleBase<TViewModel>` / `IModuleView`: ana formda gösterilen tüm modüllerin generic tabanı; `ModuleFactory` ViewModel türüne göre ekranı seçer.

## Kurulum

### Gereksinimler

- Windows 10/11
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü)
- .NET 8 SDK
- SQL Server Express
- DevExpress WinForms 25.1 (paketler nuget.org'dan gelir; 30 günlük deneme: devexpress.com/products/try)

### 1. `.env` dosyası

`Lojistik.WinForms/.env.example` dosyasını aynı klasöre `.env` adıyla kopyalayıp doldurun:

```env
DB_CONNECTION=Server=localhost\SQLEXPRESS;Database=LojistikDb;Trusted_Connection=True;TrustServerCertificate=True;
GEMINI_API_KEY=...
GOOGLE_MAPS_API_KEY=...
MAPTILER_API_KEY=...
```

`.env` dosyası `.gitignore` içindedir, repoya gönderilmez. Uygulama `.env`i önce exe'nin yanında, yoksa proje klasöründe arar.

### 2. Veritabanı

Çözüm klasöründe:

```bash
dotnet tool restore
dotnet ef database update --project Lojistik.Infrastructure --startup-project Lojistik.Migrator
```

Örnek veriler için `Lojistik.Seeder` projesini bir kez çalıştırın (kullanıcılar: `admin`, `operator`, `sofor`; şifre `123456`).

### 3. Çalıştırma

`LojistikSevkiyatOtomasyonu.sln` dosyasını Visual Studio'da açın, `Lojistik.WinForms` projesini başlangıç projesi yapıp F5'e basın. Ya da `calistir.bat` ile son kodu çekip çalıştırın.

### Kurulum dosyası (setup)

`main`'e her push'ta GitHub Actions (`.github/workflows/build.yml`) WinForms uygulamasını ve Seeder'ı yayınlayıp Inno Setup ile `YZSevkiyatOtomasyonu_Setup_x.y.z.exe` üretir; `v*` etiketinde Release'e ekler.
