# Lojistik Sevkiyat Otomasyonu

**Lojistik Sevkiyat Otomasyonu**, lojistik süreçlerini dijitalleştiren, sevkiyat planlamasından araç takibine, yapay zeka destekli analizlerden detaylı raporlamaya kadar geniş bir yelpazede çözümler sunan modern bir WPF masaüstü uygulamasıdır. Clean Architecture (Temiz Mimari) prensiplerine uygun olarak geliştirilmiştir.

## 🚀 Proje Hakkında

Bu proje, geleneksel lojistik yönetimini modernize etmek amacıyla geliştirilmiştir. Kullanıcı dostu arayüzü ve güçlü altyapısı sayesinde operasyonel verimliliği artırmayı hedefler.

### Öne Çıkan Özellikler

*   **Modern Arayüz**: DevExpress WPF bileşenleri ile güçlendirilmiş, estetik ve kullanıcı dostu arayüz.
*   **Sevkiyat Planlama**: Harita entegrasyonu ile görsel sevkiyat planlama ve yönetimi.
*   **Filo Yönetimi**: Araç ve şoförlerin detaylı takibi ve yönetimi.
*   **Kanban Panosu**: Sevkiyat durumlarını sürükle-bırak mantığıyla kolayca yönetebilme.
*   **AI Destekli Analiz**: Operasyonel veriler üzerinden yapay zeka destekli öngörüler ve analizler.
*   **Panel Sistemi**: Yönetici (Admin) ve Üye (Member) rolleri için özelleştirilmiş dashboard deneyimi.
*   **İstatistik ve Raporlama**: Detaylı grafikler ve istatistiksel verilerle performans takibi.
*   **Log Yönetimi**: Sistem hareketlerinin kaydedildiği ve izlenebildiği log mekanizması.

## 🛠 Kullanılan Teknolojiler

Proje, modern ve ölçeklenebilir teknolojiler kullanılarak geliştirilmiştir:

*   **Dil ve Framework**: C#, .NET 8.0
*   **Arayüz (UI)**: WPF (Windows Presentation Foundation)
*   **UI Kütüphanesi**: DevExpress WPF (v25.1.3)
*   **Veritabanı**: Microsoft SQL Server
*   **ORM**: Entity Framework Core 8.0
*   **Mimari**: N-Tier Architecture (Katmanlı Mimari) / Clean Architecture Prensipleri
*   **Diğer**: `DotNetEnv` (Ortam değişkenleri yönetimi)

## 📂 Proje Yapısı

Proje, sorumlulukların ayrılması ilkesine göre katmanlara ayrılmıştır:

*   **`Lojistik.WPF`**: Kullanıcı arayüzü katmanı (MVVM deseni).
*   **`Lojistik.Service`**: İş mantığı (Business Logic) katmanı.
*   **`Lojistik.Entities`**: Veritabanı tablolarına karşılık gelen varlık sınıfları.
*   **`Lojistik.Infrastructure`**: Veritabanı bağlamı (DbContext), migrasyonlar ve dış kaynak erişimleri.
*   **`Lojistik.Interface`**: Bağımlılıkların yönetimi için servis arayüzleri.
*   **`Lojistik.Migrator`**: Veritabanı şema değişikliklerini yöneten katman.
*   **`Lojistik.Seeder`**: Veritabanına başlangıç verilerini ekleyen modül.

## ⚙️ Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

### Gereksinimler
*   .NET 8.0 SDK
*   Microsoft SQL Server
*   DevExpress WPF Kütüphaneleri (Lisanslı veya Deneme sürümü)

### 1. Projeyi Klonlayın
```bash
git clone <proje-url>
cd lojistik-sevkiyat-otomasyonu
```

### 2. Veritabanı Bağlantısını Ayarlayın
Proje varsayılan olarak bir `.env` dosyası üzerinden bağlantı dizesini (connection string) okur.

1.  `Lojistik.WPF/.env.example` dosyasını aynı klasöre `.env` adıyla kopyalayın. `.env` dosyası `.gitignore` içindedir; gerçek anahtarlarınızı asla commit etmeyin.
2.  Aşağıdaki formatta kendi SQL Server bağlantı bilginizi ekleyin:
    ```env
    DB_CONNECTION=Server=BILGISAYAR_ADI\SQLEXPRESS;Database=LojistikDb;Trusted_Connection=True;TrustServerCertificate=True;
    ```
    *Eğer `.env` dosyası oluşturulmazsa, sistem otomatik olarak `Lojistik.Infrastructure/LojistikDbContext.cs` içindeki varsayılan bağlantı adresini (Fallback) kullanacaktır.*

### 3. Veritabanını Oluşturun
Package Manager Console veya terminal üzerinden `Lojistik.Infrastructure` dizininde aşağıdaki komutu çalıştırarak veritabanını güncelleyin:

```bash
dotnet ef database update --project ../Lojistik.Infrastructure --startup-project ../Lojistik.WPF
```
*(Alternatif olarak Visual Studio içinde Package Manager Console kullanarak `Update-Database` komutunu çalıştırabilirsiniz.)*

### 4. Uygulamayı Başlatın
`Lojistik.WPF` projesini "Startup Project" olarak belirleyin ve çalıştırın.

## 👤 Kullanım

Uygulama açıldığında giriş ekranı ile karşılaşacaksınız:

*   **Giriş Yap**: Mevcut kullanıcı bilgileriyle sisteme giriş yapın.
    *   *Yönetici paneli ve Üye paneli, kullanıcının rolüne göre otomatik olarak açılır.*
*   **Kayıt Ol**: Yeni bir kullanıcı hesabı oluşturun.



---
*Geliştirici Notu: Bu proje aktif geliştirme aşamasındadır. DevExpress lisansı gerektirir.*
