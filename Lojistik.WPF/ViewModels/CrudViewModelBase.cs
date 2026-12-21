using DevExpress.Mvvm;
using DevExpress.Mvvm.Xpf;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Lojistik.WPF.ViewModels
{
    /// <summary>
    /// Tablo (grid) üzerinden ekle / listele / güncelle / sil yapan ekranların ortak taban sınıfı.
    /// Alt sınıflar yalnızca servis çağrılarını, doğrulamayı ve kaydın adını tanımlar.
    /// </summary>
    public abstract class CrudViewModelBase<T> : ViewModelBase where T : class
    {
        private readonly ILogService _logService;
        protected readonly Kullanici CurrentUser;

        protected CrudViewModelBase(Kullanici user)
        {
            CurrentUser = user;
            _logService = ServiceFactory.CreateLogService();
            Items = new ObservableCollection<T>();
            ValidateRowCommand = new DelegateCommand<RowValidationArgs>(ValidateRow);
            DeleteCommand = new DelegateCommand(Delete, () => SelectedItem != null);
            RefreshCommand = new DelegateCommand(Load);
            Load();
        }

        public ObservableCollection<T> Items { get; }

        public T SelectedItem
        {
            get => GetValue<T>();
            set => SetValue(value, () => DeleteCommand.RaiseCanExecuteChanged());
        }

        public DelegateCommand<RowValidationArgs> ValidateRowCommand { get; }
        public DelegateCommand DeleteCommand { get; }
        public DelegateCommand RefreshCommand { get; }

        protected IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();

        // Alt sınıfların doldurduğu kısımlar
        protected abstract string KayitTuru { get; }
        protected abstract string Listele(out List<T> liste);
        protected abstract string Ekle(T item);
        protected abstract string Guncelle(T item);
        protected abstract string Sil(T item);
        protected abstract string KayitAdi(T item);

        /// <summary>Kayıt geçerliyse boş metin, değilse kullanıcıya gösterilecek hata mesajı döner.</summary>
        protected abstract string Dogrula(T item);

        protected void Load()
        {
            Items.Clear();
            string err = Listele(out var liste);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBoxService?.ShowMessage(err, "Hata", MessageButton.OK, MessageIcon.Error);
                return;
            }
            foreach (var item in liste) Items.Add(item);
        }

        // Grid'de satırdan çıkılınca çağrılır: yeni satırsa ekler, değilse günceller.
        private void ValidateRow(RowValidationArgs args)
        {
            var item = (T)args.Item;
            string err = Dogrula(item);
            if (string.IsNullOrEmpty(err))
                err = args.IsNewItem ? Ekle(item) : Guncelle(item);

            if (!string.IsNullOrEmpty(err))
            {
                args.Result = new ValidationErrorInfo(err);
                return;
            }

            _logService.Info(args.IsNewItem ? "Ekleme" : "Güncelleme", $"{KayitTuru} kaydedildi: {KayitAdi(item)}", CurrentUser.KullaniciAdi);
        }

        private void Delete()
        {
            var item = SelectedItem;
            if (item == null) return;

            var cevap = MessageBoxService.ShowMessage($"\"{KayitAdi(item)}\" kaydı silinsin mi?", "Silme Onayı", MessageButton.YesNo, MessageIcon.Question);
            if (cevap != MessageResult.Yes) return;

            string err = Sil(item);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBoxService.ShowMessage(err, "Silinemedi", MessageButton.OK, MessageIcon.Warning);
                return;
            }

            _logService.Info("Silme", $"{KayitTuru} silindi: {KayitAdi(item)}", CurrentUser.KullaniciAdi);
            Items.Remove(item);
        }
    }

    public class MusteriYonetimiViewModel : CrudViewModelBase<Musteri>
    {
        public MusteriYonetimiViewModel(Kullanici user) : base(user) { }

        // Taban sınıf yapıcısı Load() çağırdığı için servis ilk kullanımda oluşturulur.
        private IMusteriService Service => _serviceLazy ??= ServiceFactory.CreateMusteriService();
        private IMusteriService _serviceLazy;

        protected override string KayitTuru => "Müşteri";
        protected override string Listele(out List<Musteri> liste) => Service.Listele(out liste);
        protected override string Ekle(Musteri item) => Service.Ekle(item);
        protected override string Guncelle(Musteri item) => Service.Guncelle(item);
        protected override string Sil(Musteri item) => Service.Sil(item.MusteriId);
        protected override string KayitAdi(Musteri item) => item.Unvan;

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
        public SoforYonetimiViewModel(Kullanici user) : base(user) { }

        private ISoforService Service => _serviceLazy ??= ServiceFactory.CreateSoforService();
        private ISoforService _serviceLazy;

        protected override string KayitTuru => "Şoför";
        protected override string Listele(out List<Sofor> liste) => Service.Listele(out liste);
        protected override string Ekle(Sofor item) => Service.Ekle(item);
        protected override string Guncelle(Sofor item) => Service.Guncelle(item);
        protected override string Sil(Sofor item) => Service.Sil(item.SoforId);
        protected override string KayitAdi(Sofor item) => item.AdSoyad;

        protected override string Dogrula(Sofor s)
        {
            if (string.IsNullOrWhiteSpace(s.AdSoyad)) return "Ad soyad boş olamaz.";
            if (string.IsNullOrWhiteSpace(s.Telefon)) return "Telefon boş olamaz.";
            return string.Empty;
        }
    }
}
