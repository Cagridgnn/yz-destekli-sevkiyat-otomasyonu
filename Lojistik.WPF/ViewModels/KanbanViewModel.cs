using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace Lojistik.WPF.ViewModels
{
    public class KanbanViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly ILogService _logService;
        private readonly Kullanici _currentUser;

        public KanbanViewModel(Kullanici user)
        {
            _currentUser = user;
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            _logService = ServiceFactory.CreateLogService();
            Shipments = new ObservableCollection<Sevkiyat>();
            LoadData();
        }

        public ObservableCollection<Sevkiyat> Shipments { get; private set; }

        private void LoadData()
        {
            Shipments.Clear();
            string err = _sevkiyatService.Listele(out var tumSevkiyatlar);
            if (!string.IsNullOrEmpty(err)) return;

            if (_currentUser.Rol == "Şoför")
            {
                 var filtered = tumSevkiyatlar
                        .Where(s => s.Sofor != null && s.Sofor.AdSoyad.Contains(_currentUser.KullaniciAdi))
                        .ToList();
                 foreach (var s in filtered) Shipments.Add(s);
            }
            else
            {
                foreach (var s in tumSevkiyatlar) Shipments.Add(s);
            }
        }

        public void UpdateStatus(Sevkiyat sevkiyat, string newStatus)
        {
            string oldStatus = sevkiyat.Durum;
            sevkiyat.Durum = newStatus;

            string result = _sevkiyatService.Guncelle(sevkiyat);

            if (!string.IsNullOrEmpty(result))
            {
                // Hata, geri al
                sevkiyat.Durum = oldStatus;
                MessageBoxService.ShowMessage("Güncelleme hatası: " + result, "Hata", MessageButton.OK, MessageIcon.Error);
                LoadData();
            }
            else
            {
                _logService.Info("Sevkiyat", $"Sevkiyat #{sevkiyat.SevkiyatId} durumu değiştirildi: {oldStatus} -> {newStatus}", _currentUser.KullaniciAdi);
            }
        }

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
