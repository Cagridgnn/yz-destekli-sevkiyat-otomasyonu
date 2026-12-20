namespace Lojistik.Entities
{
    public class Sofor
    {
        public int SoforId { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public bool AktifMi { get; set; }

        public override string ToString()
        {
            return AdSoyad;
        }
    }
}
