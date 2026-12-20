namespace Lojistik.Entities
{
    public class Kullanici
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public string SifreHash { get; set; }
        public string Rol { get; set; } // Admin, Operatör, Şoför
        public bool AktifMi { get; set; }

        public int? SoforId { get; set; }
        public virtual Sofor Sofor { get; set; }
    }
}
