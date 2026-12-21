using Lojistik.Entities;
using Lojistik.Infrastructure;
using Lojistik.Service; // HashHelper için
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Lojistik.Seeder
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Veritabanı Tohumlama (Seeding) Aracı ===");
            
            try 
            {
                using (var context = new LojistikDbContext())
                {
                    // Bağlantı teşhisi
                    var connectionString = context.Database.GetDbConnection().ConnectionString;
                    Console.WriteLine($"Bağlantı: {connectionString}");

                    context.Database.EnsureCreated(); // Veritabanı yoksa oluştur

                    // --- MANUEL ŞEMA DÜZELTME ---
                    try 
                    {
                        // IslemTuru kolonu yoksa ekle
                        var checkCmd = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'system_log' AND COLUMN_NAME = 'IslemTuru'";
                        var count = context.Database.SqlQueryRaw<int>(checkCmd).AsEnumerable().FirstOrDefault();
                        if (count == 0)
                        {
                            Console.WriteLine("⚠️ IslemTuru kolonu eksik, manuel ekleniyor...");
                            context.Database.ExecuteSqlRaw("ALTER TABLE system_log ADD IslemTuru nvarchar(max) NULL");
                            Console.WriteLine("✅ IslemTuru eklendi.");
                        }

                        // ResimYolu kolonu yoksa ekle (Arac)
                        var checkArac = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'arac' AND COLUMN_NAME = 'ResimYolu'";
                        var countArac = context.Database.SqlQueryRaw<int>(checkArac).AsEnumerable().FirstOrDefault();
                        if (countArac == 0)
                        {
                            Console.WriteLine("⚠️ ResimYolu kolonu eksik, manuel ekleniyor...");
                            context.Database.ExecuteSqlRaw("ALTER TABLE arac ADD ResimYolu nvarchar(max) NOT NULL DEFAULT ''");
                            Console.WriteLine("✅ ResimYolu eklendi.");
                        }

                        // MesafeKm kolonu yoksa ekle (Musteri)
                        var checkMusteri = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'musteri' AND COLUMN_NAME = 'MesafeKm'";
                        var countMusteri = context.Database.SqlQueryRaw<int>(checkMusteri).AsEnumerable().FirstOrDefault();
                        if (countMusteri == 0)
                        {
                            Console.WriteLine("⚠️ MesafeKm kolonu eksik, manuel ekleniyor...");
                            context.Database.ExecuteSqlRaw("ALTER TABLE musteri ADD MesafeKm int NOT NULL DEFAULT 0");
                            Console.WriteLine("✅ MesafeKm eklendi.");
                        }
                    }
                    catch(Exception ex) 
                    { 
                        Console.WriteLine("Şema kontrol hatası (Yoksayılıyor): " + ex.Message); 
                    }

                    // --- ŞOFÖR EKLEME SENARYOLARI ---
                    Console.WriteLine("Şoför verileri kontrol ediliyor...");

                    var yeniSoforler = new[]
                    {
                        new Sofor { AdSoyad = "Ahmet Yılmaz", Telefon = "555-101-2020", AktifMi = true },
                        new Sofor { AdSoyad = "Mehmet Demir", Telefon = "555-102-3030", AktifMi = true },
                        new Sofor { AdSoyad = "Ayşe Kaya", Telefon = "555-103-4040", AktifMi = true },
                        new Sofor { AdSoyad = "Fatma Çelik", Telefon = "555-104-5050", AktifMi = false }, // Pasif (İzinde)
                        new Sofor { AdSoyad = "Mustafa Şahin", Telefon = "555-105-6060", AktifMi = true },
                        new Sofor { AdSoyad = "Zeynep Yıldız", Telefon = "555-106-7070", AktifMi = true },
                        new Sofor { AdSoyad = "Ali Öztürk", Telefon = "555-107-8080", AktifMi = false }, // Pasif (Emekli)
                        new Sofor { AdSoyad = "Emine Arslan", Telefon = "555-108-9090", AktifMi = true },
                        new Sofor { AdSoyad = "Burak Polat", Telefon = "555-109-0000", AktifMi = true },
                        new Sofor { AdSoyad = "Elif Doğan", Telefon = "555-110-1111", AktifMi = false } // Pasif (Raporlu)
                    };

                    int eklenenSoforSayisi = 0;
                    foreach (var sofor in yeniSoforler)
                    {
                        if (!context.Soforler.Any(s => s.AdSoyad == sofor.AdSoyad))
                        {
                            context.Soforler.Add(sofor);
                            eklenenSoforSayisi++;
                        }
                    }

                    if (eklenenSoforSayisi > 0)
                    {
                        context.SaveChanges();
                        Console.WriteLine($"✅ {eklenenSoforSayisi} adet yeni şoför eklendi.");
                    }
                    else
                    {
                        Console.WriteLine("ℹ️ Tüm test şoförleri zaten mevcut.");
                    }

                    // --- KULLANICI EKLEME SENARYOLARI ---
                    Console.WriteLine("\nKullanıcı verileri kontrol ediliyor...");

                    var varsayilanSifreHash = HashHelper.ComputeSha256Hash("123456");
                    
                    var yeniKullanicilar = new[]
                    {
                        new Kullanici { KullaniciAdi = "admin", SifreHash = varsayilanSifreHash, Rol = "Admin", AktifMi = true },
                        new Kullanici { KullaniciAdi = "operator", SifreHash = varsayilanSifreHash, Rol = "Operatör", AktifMi = true },
                        new Kullanici { KullaniciAdi = "sofor", SifreHash = varsayilanSifreHash, Rol = "Şoför", AktifMi = true }
                    };

                    int eklenenKullaniciSayisi = 0;
                    foreach (var user in yeniKullanicilar)
                    {
                        if (!context.Kullanicilar.Any(u => u.KullaniciAdi == user.KullaniciAdi))
                        {
                            // Eğer şoför rolü ise ve SoforId boşsa, rastgele bir şoföre bağlayalım (Demo amaçlı)
                            if (user.Rol == "Şoför" && user.SoforId == null)
                            {
                                var randomSofor = context.Soforler.FirstOrDefault();
                                if (randomSofor != null)
                                {
                                    user.SoforId = randomSofor.SoforId;
                                }
                            }

                            context.Kullanicilar.Add(user);
                            eklenenKullaniciSayisi++;
                        }
                    }

                    if (eklenenKullaniciSayisi > 0)
                    {
                        context.SaveChanges();
                        Console.WriteLine($"✅ {eklenenKullaniciSayisi} adet yeni kullanıcı eklendi.");
                    }
                    else
                    {
                        Console.WriteLine("ℹ️ Tüm test kullanıcıları zaten mevcut.");
                    }

                    // --- ARAÇ EKLEME ---
                    Console.WriteLine("\nAraç verileri kontrol ediliyor...");
                    var yeniAraclar = new[]
                    {
                        new Arac { Plaka = "34 ABC 123", MarkaModel = "Ford Transit", KapasiteKg = 1500, Durum = "Uygun", ResimYolu = "" },
                        new Arac { Plaka = "35 XYZ 789", MarkaModel = "Mercedes Sprinter", KapasiteKg = 2200, Durum = "Uygun", ResimYolu = "" },
                        new Arac { Plaka = "06 ANK 456", MarkaModel = "Renault Master", KapasiteKg = 1800, Durum = "Tamirde", ResimYolu = "" },
                        new Arac { Plaka = "34 LMN 321", MarkaModel = "Fiat Ducato", KapasiteKg = 1600, Durum = "Sevkiyatta", ResimYolu = "" },
                        new Arac { Plaka = "16 BUR 999", MarkaModel = "Ford Otosan", KapasiteKg = 12000, Durum = "Uygun", ResimYolu = "" }
                    };

                    int eklenenArac = 0;
                    foreach(var arac in yeniAraclar)
                    {
                        if(!context.Araclar.Any(a => a.Plaka == arac.Plaka))
                        {
                            context.Araclar.Add(arac);
                            eklenenArac++;
                        }
                    }
                    if(eklenenArac > 0) 
                    {
                        context.SaveChanges();
                        Console.WriteLine($"✅ {eklenenArac} adet yeni araç eklendi.");
                    }

                    // --- MÜŞTERİ EKLEME ---
                    Console.WriteLine("\nMüşteri verileri kontrol ediliyor...");
                    var yeniMusteriler = new[]
                    {
                        new Musteri { Unvan = "Market A.Ş.", YetkiliKisi = "Ali Bey", Telefon = "0212 111 22 33", Adres = "İstanbul/Kadıköy", MesafeKm = 25 },
                        new Musteri { Unvan = "Teknoloji Ltd.", YetkiliKisi = "Ayşe Hanım", Telefon = "0216 444 55 66", Adres = "İstanbul/Ümraniye", MesafeKm = 15 },
                        new Musteri { Unvan = "Lojistik Depo", YetkiliKisi = "Veli Usta", Telefon = "0312 999 88 77", Adres = "Ankara/Çankaya", MesafeKm = 450 }
                    };

                    int eklenenMusteri = 0;
                    foreach(var m in yeniMusteriler)
                    {
                        if(!context.Musteriler.Any(x => x.Unvan == m.Unvan))
                        {
                            context.Musteriler.Add(m);
                            eklenenMusteri++;
                        }
                    }
                    if(eklenenMusteri > 0)
                    {
                        context.SaveChanges();
                        Console.WriteLine($"✅ {eklenenMusteri} adet yeni müşteri eklendi.");
                    }

                    // --- SEVKİYAT EKLEME (İlk veriler için) ---
                    Console.WriteLine("\nSevkiyat verileri kontrol ediliyor...");
                    if (!context.Sevkiyatlar.Any())
                    {
                        // Plaka / unvan / ad ile mevcut kayıtlara bağlanır
                        int Arac(string plaka) => context.Araclar.First(x => x.Plaka == plaka).AracId;
                        int Musteri(string unvan) => context.Musteriler.First(x => x.Unvan == unvan).MusteriId;
                        int Sofor(string ad) => context.Soforler.First(x => x.AdSoyad == ad).SoforId;
                        var bugun = DateTime.Today;

                        context.Sevkiyatlar.AddRange(
                            new Sevkiyat { MusteriId = Musteri("Market A.Ş."), AracId = Arac("34 ABC 123"), SoforId = Sofor("Ahmet Yılmaz"), CikisTarihi = bugun.AddHours(9), TahminiVaris = bugun.AddHours(11), YukMiktariKg = 800, YukCinsi = "Koli", Durum = "Yolda" },
                            new Sevkiyat { MusteriId = Musteri("Teknoloji Ltd."), AracId = Arac("35 XYZ 789"), SoforId = Sofor("Mehmet Demir"), CikisTarihi = bugun.AddDays(1).AddHours(8), TahminiVaris = bugun.AddDays(1).AddHours(10), YukMiktariKg = 1500, YukCinsi = "Palet", Durum = "Hazırlanıyor" },
                            new Sevkiyat { MusteriId = Musteri("Lojistik Depo"), AracId = Arac("16 BUR 999"), SoforId = Sofor("Ayşe Kaya"), CikisTarihi = bugun.AddDays(1).AddHours(6), TahminiVaris = bugun.AddDays(1).AddHours(13), YukMiktariKg = 9000, YukCinsi = "Palet", Durum = "Hazırlanıyor" },
                            new Sevkiyat { MusteriId = Musteri("Market A.Ş."), AracId = Arac("34 LMN 321"), SoforId = Sofor("Mustafa Şahin"), CikisTarihi = bugun.AddDays(-2).AddHours(9), TahminiVaris = bugun.AddDays(-2).AddHours(12), YukMiktariKg = 1200, YukCinsi = "Koli", Durum = "Teslim Edildi" },
                            new Sevkiyat { MusteriId = Musteri("Lojistik Depo"), AracId = Arac("35 XYZ 789"), SoforId = Sofor("Zeynep Yıldız"), CikisTarihi = bugun.AddDays(-1).AddHours(7), TahminiVaris = bugun.AddDays(-1).AddHours(14), YukMiktariKg = 2000, YukCinsi = "Dökme", Durum = "Teslim Edildi" },
                            new Sevkiyat { MusteriId = Musteri("Teknoloji Ltd."), AracId = Arac("34 ABC 123"), SoforId = Sofor("Emine Arslan"), CikisTarihi = bugun.AddDays(2).AddHours(10), TahminiVaris = bugun.AddDays(2).AddHours(11), YukMiktariKg = 400, YukCinsi = "Koli", Durum = "Hazırlanıyor" }
                        );
                        context.SaveChanges();
                        Console.WriteLine("✅ 6 adet örnek sevkiyat eklendi.");
                    }
                    else
                    {
                        Console.WriteLine("ℹ️ Sevkiyat verileri zaten mevcut.");
                    }
                    
                    Console.WriteLine("=== Detaylı Veri Analizi ===");
                    // Şoförler
                    Console.WriteLine("\n--- Şoförler (Detaylı) ---");
                    foreach(var s in context.Soforler.ToList()) 
                        Console.WriteLine($"ID: {s.SoforId} | Ad: {s.AdSoyad} | Aktif: {s.AktifMi}");

                    // Araçlar
                    Console.WriteLine("\n--- Araçlar (Detaylı) ---");
                    foreach(var a in context.Araclar.ToList()) 
                        Console.WriteLine($"ID: {a.AracId} | Plaka: {a.Plaka} | Kapasite: {a.KapasiteKg} KG | Durum: {a.Durum} | Marka: {a.MarkaModel}");

                    // Müşteriler
                    Console.WriteLine("\n--- Müşteriler (Detaylı) ---");
                    foreach(var m in context.Musteriler.ToList()) 
                        Console.WriteLine($"ID: {m.MusteriId} | Ünvan: {m.Unvan} | Adres: {m.Adres} | Mesafe: {m.MesafeKm} KM");

                    // Listeleme
                    Console.WriteLine("\n--- Mevcut Kullanıcı Listesi ---");
                    foreach(var k in context.Kullanicilar.ToList())
                    {
                         Console.WriteLine($"{k.KullaniciId}. {k.KullaniciAdi} ({k.Rol})");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("HATA: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("INNER HATA: " + ex.InnerException.Message);
                }
                Console.WriteLine(ex.StackTrace);
            }

            // Kısayoldan açılınca pencere hemen kapanmasın, sonuç okunabilsin
            Console.WriteLine("\nKapatmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
