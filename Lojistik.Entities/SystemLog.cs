using System;

namespace Lojistik.Entities
{
    public class SystemLog
    {
        public int SystemLogId { get; set; }
        public DateTime? Tarih { get; set; }
        public string? Seviye { get; set; } // Info, Warning, Error
        public string? IslemTuru { get; set; } // Giriş, Ekleme, Silme vb.
        public string? Mesaj { get; set; }
        public string? KullaniciAdi { get; set; } // İşlemi yapan kişi
    }
}
