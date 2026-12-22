# YZ Destekli Sevkiyat Otomasyonu

Sevkiyat planlama, filo yönetimi ve raporlamayı tek yerde toplayan, Google Gemini ile operasyon verilerini yorumlayan bir C# / WPF masaüstü uygulaması. Fırat Üniversitesi YMH219 Nesne Tabanlı Programlama dersi dönem projesidir.

## Özellikler

- **Giriş / Kayıt:** Yönetici (Admin) ve Üye (Member) rolleri, role göre açılan panel.
- **Sevkiyat yönetimi:** Sevkiyat ekleme, listeleme, güncelleme, silme (CRUD).
- **Sevkiyat planlama:** Harita (Google Maps) üzerinde rota ve sevkiyat planı.
- **Filo yönetimi:** Araç ve şoför kayıtları.
- **Kanban panosu:** Sevkiyatları durumlarına göre gruplanmış kartlar halinde izleme.
- **YZ analiz:** Operasyon verilerinden Gemini ile özet ve öneri üretme.
- **İstatistikler:** Grafiklerle performans takibi.
- **Log kayıtları:** Sistem hareketlerinin izlenmesi.

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Dil / Framework | C#, .NET 8 |
| Arayüz | WPF (MVVM) + DevExpress WPF 25.1.3 |
| Veritabanı | SQL Server (Express) |
| ORM | Entity Framework Core 8 |
| Yapay zeka | Google Gemini API (`gemini-3.5-flash-lite`, HttpClient ile; `.env`de `GEMINI_MODEL` ile değiştirilebilir) |
| Diğer | DotNetEnv (`.env` ile gizli bilgi yönetimi) |

## Proje yapısı

| Katman | Görev |
|---|---|
| `Lojistik.WPF` | Arayüz (View + ViewModel) |
| `Lojistik.Service` | İş mantığı, Gemini servisi |
| `Lojistik.Interface` | Servis arayüzleri |
| `Lojistik.Entities` | Veritabanı varlık sınıfları |
| `Lojistik.Infrastructure` | DbContext ve migration'lar |
| `Lojistik.Migrator` | Şema güncelleme aracı |
| `Lojistik.Seeder` | Başlangıç verileri |

## Kurulum

### Gereksinimler

- Windows 10/11
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü)
- .NET 8 SDK
- SQL Server Express
- DevExpress WPF 25.1 (30 günlük deneme: devexpress.com/products/try)

### 1. `.env` dosyası

`Lojistik.WPF/.env.example` dosyasını aynı klasöre `.env` adıyla kopyalayıp doldurun:

```env
DB_CONNECTION=Server=localhost\SQLEXPRESS;Database=LojistikDb;Trusted_Connection=True;TrustServerCertificate=True;
GEMINI_API_KEY=...
GOOGLE_MAPS_API_KEY=...
MAPTILER_API_KEY=...
```

`.env` dosyası `.gitignore` içindedir, repoya gönderilmez.

### 2. Veritabanı

Çözüm klasöründe:

```bash
dotnet tool restore
dotnet ef database update --project Lojistik.Infrastructure --startup-project Lojistik.WPF
```

Örnek veriler için `Lojistik.Seeder` projesini bir kez çalıştırın.

### 3. Çalıştırma

`LojistikSevkiyatOtomasyonu.sln` dosyasını Visual Studio'da açın, `Lojistik.WPF` projesini başlangıç projesi yapıp F5'e basın.
