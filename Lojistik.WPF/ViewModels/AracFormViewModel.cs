using DevExpress.Mvvm;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.Generic;

namespace Lojistik.WPF.ViewModels
{
    public class AracFormViewModel : ViewModelBase
    {
        private readonly IAracService _aracService = ServiceFactory.CreateAracService();

        public AracFormViewModel(IEnumerable<string> statusList)
        {
            StatusList = statusList;
            SaveCommand = new DelegateCommand(Save);
            CancelCommand = new DelegateCommand(() => CurrentWindowService.Close());
        }

        public IEnumerable<string> StatusList { get; }
        public string Plaka { get; set; }
        public string MarkaModel { get; set; }
        public decimal KapasiteKg { get; set; } = 10000;
        public string Durum { get; set; } = "Uygun";

        /// <summary>Kayıt başarılıysa eklenen araç, iptal edildiyse null.</summary>
        public Arac Eklenen { get; private set; }

        public DelegateCommand SaveCommand { get; }
        public DelegateCommand CancelCommand { get; }

        private ICurrentWindowService CurrentWindowService => GetService<ICurrentWindowService>();
        private IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Plaka) || string.IsNullOrWhiteSpace(MarkaModel))
            {
                MessageBoxService.ShowMessage("Plaka ve marka/model boş olamaz.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }
            if (KapasiteKg <= 0)
            {
                MessageBoxService.ShowMessage("Kapasite 0'dan büyük olmalıdır.", "Uyarı", MessageButton.OK, MessageIcon.Warning);
                return;
            }

            var arac = new Arac
            {
                Plaka = Plaka.Trim().ToUpperInvariant(),
                MarkaModel = MarkaModel.Trim(),
                KapasiteKg = KapasiteKg,
                Durum = Durum,
                ResimYolu = string.Empty
            };
            string err = _aracService.Ekle(arac);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBoxService.ShowMessage(err, "Hata", MessageButton.OK, MessageIcon.Error);
                return;
            }

            Eklenen = arac;
            CurrentWindowService.Close();
        }
    }
}
