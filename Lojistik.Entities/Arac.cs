namespace Lojistik.Entities
{
    public class Arac
    {
        public int AracId { get; set; }
        public string Plaka { get; set; }
        public string MarkaModel { get; set; }
        public decimal KapasiteKg { get; set; }
        public string Durum { get; set; } // Uygun, Sevkiyatta, Bakımda
        public string ResimYolu { get; set; }

        public override string ToString()
        {
            return Plaka;
        }
    }
}
