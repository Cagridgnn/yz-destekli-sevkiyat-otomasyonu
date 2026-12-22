using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WinForms.Services;
using System.ComponentModel;

namespace Lojistik.WinForms.ViewModels
{
    /// <summary>
    /// Tablo (grid) üzerinden ekle / listele / güncelle / sil yapan ekranların ortak taban sınıfı.
    /// Alt sınıflar yalnızca servis çağrılarını, doğrulamayı ve kaydın adını tanımlar.
    /// </summary>
    public abstract class CrudViewModelBase<T> : ViewModelBase where T : class, new()
    {
        private readonly ILogService _logService;
        protected readonly Kullanici CurrentUser;
        private T _selectedItem;

        protected CrudViewModelBase(Kullanici user)
        {
            CurrentUser = user;
            _logService = ServiceFactory.CreateLogService();
            Items = new BindingList<T> { AllowNew = true };
        }

        public BindingList<T> Items { get; }

        public T SelectedItem
        {
            get => _selectedItem;
            set { if (SetProperty(ref _selectedItem, value)) OnPropertyChanged(nameof(CanDelete)); }
        }

        public bool CanDelete => SelectedItem != null;

        /// <summary>Ekran başlığında ve loglarda kullanılan kayıt türü (ör. "Müşteri").</summary>
        public abstract string KayitTuru { get; }

        // Alt sınıfların doldurduğu kısımlar
        protected abstract string Listele(out List<T> liste);
        protected abstract string Ekle(T item);
        protected abstract string Guncelle(T item);
        protected abstract string Sil(T item);
        public abstract string KayitAdi(T item);

        /// <summary>Kayıt geçerliyse boş metin, değilse kullanıcıya gösterilecek hata mesajı döner.</summary>
        protected abstract string Dogrula(T item);

        public void Load()
        {
            Items.Clear();
            string err = Listele(out var liste);
            if (!string.IsNullOrEmpty(err))
            {
                Dialog.Error(err);
                return;
            }
            foreach (var item in liste) Items.Add(item);
        }

        /// <summary>
        /// Grid'de satırdan çıkılınca çağrılır: yeni satırsa ekler, değilse günceller.
        /// Hata varsa mesajı döner (grid satırı geçersiz işaretler), yoksa boş metin.
        /// </summary>
        public string ValidateRow(T item, bool isNewItem)
        {
            string err = Dogrula(item);
            if (string.IsNullOrEmpty(err))
                err = isNewItem ? Ekle(item) : Guncelle(item);

            if (!string.IsNullOrEmpty(err)) return err;

            _logService.Info(isNewItem ? "Ekleme" : "Güncelleme", $"{KayitTuru} kaydedildi: {KayitAdi(item)}", CurrentUser.KullaniciAdi);
            return string.Empty;
        }

        public void Delete()
        {
            var item = SelectedItem;
            if (item == null) return;

            if (!Dialog.Confirm($"\"{KayitAdi(item)}\" kaydı silinsin mi?", "Silme Onayı")) return;

            string err = Sil(item);
            if (!string.IsNullOrEmpty(err))
            {
                Dialog.Warning(err, "Silinemedi");
                return;
            }

            _logService.Info("Silme", $"{KayitTuru} silindi: {KayitAdi(item)}", CurrentUser.KullaniciAdi);
            Items.Remove(item);
        }
    }

    public class MusteriYonetimiViewModel : CrudViewModelBase<Musteri>
    {
        private IMusteriService _service;

        public MusteriYonetimiViewModel(Kullanici user) : base(user) { }

        private IMusteriService Service => _service ??= ServiceFactory.CreateMusteriService();

        public override string KayitTuru => "Müşteri";
        protected override string Listele(out List<Musteri> liste) => Service.Listele(out liste);
        protected override string Ekle(Musteri item) => Service.Ekle(item);
        protected override string Guncelle(Musteri item) => Service.Guncelle(item);
        protected override string Sil(Musteri item) => Service.Sil(item.MusteriId);
        public override string KayitAdi(Musteri item) => item.Unvan;

        protected override string Dogrula(Musteri m)
        {
            if (string.IsNullOrWhiteSpace(m.Unvan)) return "Unvan boş olamaz.";
            if (string.IsNullOrWhiteSpace(m.YetkiliKisi)) return "Yetkili kişi boş olamaz.";
            if (string.IsNullOrWhiteSpace(m.Telefon)) return "Telefon boş olamaz.";
            if (string.IsNullOrWhiteSpace(m.Adres)) return "Adres boş olamaz.";
            if (m.MesafeKm < 0) return "Mesafe negatif olamaz.";
            return string.Empty;
        }
    }

    public class SoforYonetimiViewModel : CrudViewModelBase<Sofor>
    {
        private ISoforService _service;

        public SoforYonetimiViewModel(Kullanici user) : base(user) { }

        private ISoforService Service => _service ??= ServiceFactory.CreateSoforService();

        public override string KayitTuru => "Şoför";
        protected override string Listele(out List<Sofor> liste) => Service.Listele(out liste);
        protected override string Ekle(Sofor item) => Service.Ekle(item);
        protected override string Guncelle(Sofor item) => Service.Guncelle(item);
        protected override string Sil(Sofor item) => Service.Sil(item.SoforId);
        public override string KayitAdi(Sofor item) => item.AdSoyad;

        protected override string Dogrula(Sofor s)
        {
            if (string.IsNullOrWhiteSpace(s.AdSoyad)) return "Ad soyad boş olamaz.";
            if (string.IsNullOrWhiteSpace(s.Telefon)) return "Telefon boş olamaz.";
            return string.Empty;
        }
    }
}
