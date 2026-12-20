using Lojistik.Entities;
using Lojistik.Infrastructure;
using Lojistik.Interface;
using System;
using System.Linq;

namespace Lojistik.Service
{
    public class SAuth : IAuthService
    {
        private readonly LojistikDbContext _context;

        public SAuth()
        {
            _context = new LojistikDbContext();
        }

        public string Login(string username, string password, out Kullanici user)
        {
            user = null;
            try
            {
                // Şifreyi hashleyerek karşılaştır
                string hashedPassword = HashHelper.ComputeSha256Hash(password);

                var existingUser = _context.Kullanicilar
                    .FirstOrDefault(u => u.KullaniciAdi == username && u.SifreHash == hashedPassword && u.AktifMi);

                if (existingUser == null)
                {
                    return "Kullanıcı adı veya şifre hatalı, ya da hesap aktif değil.";
                }

                user = existingUser;
                return string.Empty; // Başarılı
            }
            catch (Exception ex)
            {
                return $"Giriş işlemi sırasında hata oluştu: {ex.Message}";
            }
        }

        public string Register(Kullanici user)
        {
            try
            {
                if (_context.Kullanicilar.Any(u => u.KullaniciAdi == user.KullaniciAdi))
                {
                    return "Bu kullanıcı adı zaten kullanılıyor.";
                }

                // Şifreyi hashle
                if (!string.IsNullOrEmpty(user.SifreHash))
                {
                    user.SifreHash = HashHelper.ComputeSha256Hash(user.SifreHash);
                }

                // Varsayılan değerler
                user.AktifMi = true; 
                
                _context.Kullanicilar.Add(user);
                _context.SaveChanges();
                return string.Empty; // Başarılı
            }
            catch (Exception ex)
            {
                return $"Kayıt işlemi sırasında hata oluştu: {ex.Message}";
            }
        }
        public string Guncelle(Kullanici user)
        {
            try
            {
                var existingUser = _context.Kullanicilar.Find(user.KullaniciId);
                if (existingUser == null)
                {
                    return "Kullanıcı bulunamadı.";
                }

                // Sadece belirli alanları güncelle
                existingUser.KullaniciAdi = user.KullaniciAdi; // Kullanıcı adı değiştirilebilir mi? Belki.
                
                // Şifre güncellenmişse (ViewModel'den plain text geliyor varsayıyoruz)
                if (!string.IsNullOrEmpty(user.SifreHash))
                {
                     // Mevcut şifre ile aynı mı diye bakmıyoruz çünkü gelen plain text, DB'deki hashli.
                     // Direkt hashleyip güncelliyoruz.
                     // NOT: Eğer kullanıcı şifresini değiştirmek istemiyorsa ViewModel boş göndermeli.
                     existingUser.SifreHash = HashHelper.ComputeSha256Hash(user.SifreHash);
                }

                // mevcut Rol korunur veya güncellenir
                // existingUser.Rol = user.Rol; // Kendi rolünü değiştirememeli aslında.

                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Güncelleme hatası: {ex.Message}";
            }
        }
    }
}
