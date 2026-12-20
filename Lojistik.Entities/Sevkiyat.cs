using System;

namespace Lojistik.Entities
{
    public class Sevkiyat
    {
        public int SevkiyatId { get; set; }
        public int MusteriId { get; set; }
        public int AracId { get; set; }
        public int SoforId { get; set; }
        public DateTime CikisTarihi { get; set; }
        public DateTime? TahminiVaris { get; set; }
        public decimal YukMiktariKg { get; set; }
        public string YukCinsi { get; set; } // Koli, Palet vb.
        public string Durum { get; set; } // Hazırlanıyor, Yolda, Teslim Edildi

        // Navigation Properties (İlişkiler)
        public virtual Musteri Musteri { get; set; }
        public virtual Arac Arac { get; set; }
        public virtual Sofor Sofor { get; set; }
    }
}
