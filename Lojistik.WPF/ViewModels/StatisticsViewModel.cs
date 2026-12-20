using DevExpress.Mvvm;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace Lojistik.WPF.ViewModels
{
    public class StatisticsViewModel : ViewModelBase
    {
        private readonly ISevkiyatService _sevkiyatService;

        public StatisticsViewModel()
        {
            _sevkiyatService = ServiceFactory.CreateSevkiyatService();
            StatusData = new ObservableCollection<ChartData>();
            VehicleData = new ObservableCollection<ChartData>();
            LoadData();
        }

        public ObservableCollection<ChartData> StatusData { get; }
        public ObservableCollection<ChartData> VehicleData { get; }

        private void LoadData()
        {
            StatusData.Clear();
            VehicleData.Clear();

            string sErr = _sevkiyatService.Listele(out var tumSevkiyatlar);
            if (!string.IsNullOrEmpty(sErr) || tumSevkiyatlar == null) return;

            // 1. Pie Chart: Durum Dağılımı
            var durumGruplari = tumSevkiyatlar
                .GroupBy(s => s.Durum)
                .Select(g => new ChartData { Argument = g.Key, Value = g.Count() })
                .ToList();

            foreach (var item in durumGruplari) StatusData.Add(item);

            // 2. Bar Chart: Araç Performansı
            var aracPerformanslari = tumSevkiyatlar
                .Where(s => s.Arac != null)
                .GroupBy(s => s.Arac.Plaka)
                .Select(g => new ChartData { Argument = g.Key, Value = g.Count() })
                .OrderByDescending(x => x.Value)
                .ToList();

            foreach (var item in aracPerformanslari) VehicleData.Add(item);
        }
    }

    public class ChartData
    {
        public string Argument { get; set; }
        public double Value { get; set; }
    }
}
