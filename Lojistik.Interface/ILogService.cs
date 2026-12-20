using Lojistik.Entities;
using System.Collections.Generic;

namespace Lojistik.Interface
{
    public interface ILogService
    {
        string Log(string seviye, string islemTuru, string mesaj, string kullaniciAdi);
        string Info(string islemTuru, string mesaj, string kullaniciAdi);
        string Warning(string islemTuru, string mesaj, string kullaniciAdi);
        string Error(string islemTuru, string mesaj, string kullaniciAdi);
        string Listele(out List<SystemLog> logs);
    }
}
