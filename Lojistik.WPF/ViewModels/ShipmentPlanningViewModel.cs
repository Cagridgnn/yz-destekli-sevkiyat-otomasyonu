using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Lojistik.WPF.ViewModels
{
    public class ShipmentPlanningViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;
        private readonly IWeatherService _weatherService;

        public ShipmentPlanningViewModel()
        {
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            _weatherService = ServiceFactory.CreateWeatherService();

            Shipments = new ObservableCollection<Sevkiyat>();
            MapItems = new ObservableCollection<MapItemModel>();

            LoadShipments();
        }

        public ObservableCollection<Sevkiyat> Shipments { get; private set; }
        public ObservableCollection<MapItemModel> MapItems { get; private set; }

        [Command]
        public void Refresh()
        {
            LoadShipments();
        }

        [Command]
        public void AddShipment()
        {
            var addViewModel = new AddShipmentViewModel();
            var addView = new Views.AddShipmentView();
            addView.DataContext = addViewModel;

            addView.ShowDialog();
            Refresh();
        }

        public virtual Sevkiyat SelectedShipment { get; set; }

        [Command]
        public void EditShipment()
        {
            if (SelectedShipment == null) return;

            var addViewModel = new AddShipmentViewModel(SelectedShipment);
            var addView = new Views.AddShipmentView();
            addView.Title = "Sevkiyat Güncelle";
            addView.DataContext = addViewModel;

            addView.ShowDialog();
            Refresh();
        }

        public bool CanEditShipment()
        {
            return SelectedShipment != null;
        }

        [Command]
        public void DeleteShipment()
        {
            if (SelectedShipment == null) return;
            var s = SelectedShipment;
            var cevap = MessageBoxService.ShowMessage($"{s.SevkiyatId} numaralı sevkiyat ({s.Musteri?.Unvan}) silinsin mi?", "Silme Onayı", MessageButton.YesNo, MessageIcon.Question);
            if (cevap != MessageResult.Yes) return;

            string err = _sevkiyatService.Sil(s.SevkiyatId);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBoxService.ShowMessage(err, "Hata", MessageButton.OK, MessageIcon.Error);
                return;
            }
            ServiceFactory.CreateLogService().Info("Silme", $"Sevkiyat silindi: #{s.SevkiyatId}", "Sistem");
            Refresh();
        }

        public bool CanDeleteShipment()
        {
            return SelectedShipment != null;
        }

        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();

        private async void LoadShipments()
        {
            Shipments.Clear();
            MapItems.Clear();

            string sErr = _sevkiyatService.Listele(out var sevkiyatlar);
            if (!string.IsNullOrEmpty(sErr)) return;

            foreach (var s in sevkiyatlar) Shipments.Add(s);

            // Geocoding Async
            await Task.Run(() =>
            {
                foreach (var sevkiyat in sevkiyatlar)
                {
                    if (sevkiyat.Musteri != null && !string.IsNullOrEmpty(sevkiyat.Musteri.Adres))
                    {
                        // Basit bir cache veya service call
                        string err = _weatherService.GetCoordinates(sevkiyat.Musteri.Adres, out double lat, out double lon);
                        if (string.IsNullOrEmpty(err))
                        {
                            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                            {
                                MapItems.Add(new MapItemModel
                                {
                                    Latitude = lat,
                                    Longitude = lon,
                                    Title = $"{sevkiyat.Musteri.Unvan} ({sevkiyat.Durum})",
                                    Description = $"Araç: {sevkiyat.Arac?.Plaka}\nVarış: {sevkiyat.TahminiVaris:d}"
                                });
                            });
                        }
                    }
                }
            });

            if (MapItems.Count == 0)
            {
                MapItems.Add(new MapItemModel { Latitude = 41.0082, Longitude = 28.9784, Title = "İstanbul (Varsayılan)", Description = "" });
            }
        }
    }

    public class MapItemModel
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
