using Lojistik.Entities;

namespace Lojistik.Interface
{
    public interface IAuthService
    {
        /// <summary>
        /// Kullanıcı girişi yapar.
        /// </summary>
        /// <param name="username">Kullanıcı Adı</param>
        /// <param name="password">Şifre</param>
        /// <param name="user">Giriş yapan kullanıcı bilgisi (out parametresi)</param>
        /// <returns>Hata varsa hata mesajı, yoksa null/empty döner.</returns>
        string Login(string username, string password, out Kullanici user);

        /// <summary>
        /// Yeni kullanıcı kaydeder.
        /// </summary>
        /// <param name="user">Kayıt edilecek kullanıcı nesnesi</param>
        /// <returns>Hata varsa hata mesajı, yoksa null/empty döner.</returns>
        string Register(Kullanici user);

        /// <summary>
        /// Kullanıcı bilgilerini günceller.
        /// </summary>
        /// <param name="user">Güncellenecek kullanıcı nesnesi</param>
        /// <returns>Hata varsa hata mesajı, yoksa null/empty döner.</returns>
        string Guncelle(Kullanici user);
    }
}
