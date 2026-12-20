namespace Lojistik.Entities
{
    public class Musteri
    {
        public int MusteriId { get; set; }
        public string Unvan { get; set; }
        public string YetkiliKisi { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }
        public int MesafeKm { get; set; }

        public override string ToString()
        {
            return Unvan;
        }
    }
}
