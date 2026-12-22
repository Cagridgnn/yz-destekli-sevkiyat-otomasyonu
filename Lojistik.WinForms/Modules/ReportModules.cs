using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Lojistik.Entities;
using Lojistik.WinForms.Forms;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Modules
{
    /// <summary>Grafik oluşturma yardımcıları (Dashboard ve İstatistikler ortak kullanır).</summary>
    internal static class Charts
    {
        public static ChartControl Pie(string title, List<ChartData> data)
        {
            var chart = new ChartControl { Dock = DockStyle.Fill };
            var series = new Series("Durum", ViewType.Pie)
            {
                DataSource = data,
                ArgumentDataMember = nameof(ChartData.Argument)
            };
            series.ValueDataMembers.AddRange(nameof(ChartData.Value));
            series.Label.TextPattern = "{A}: {V}";
            ((PieSeriesLabel)series.Label).Position = PieSeriesLabelPosition.TwoColumns;
            series.LegendTextPattern = "{A}";
            chart.Series.Add(series);
            chart.Titles.Add(new ChartTitle { Text = title, Font = new Font("Segoe UI", 12f) });
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            return chart;
        }

        public static ChartControl Bar(string title, List<ChartData> data, string seriesName)
        {
            var chart = new ChartControl { Dock = DockStyle.Fill };
            var series = new Series(seriesName, ViewType.Bar)
            {
                DataSource = data,
                ArgumentDataMember = nameof(ChartData.Argument)
            };
            series.ValueDataMembers.AddRange(nameof(ChartData.Value));
            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series.ArgumentScaleType = ScaleType.Qualitative;
            chart.Series.Add(series);
            chart.Titles.Add(new ChartTitle { Text = title, Font = new Font("Segoe UI", 12f) });
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            if (chart.Diagram is XYDiagram d)
            {
                d.AxisY.WholeRange.AlwaysShowZeroLevel = true;
                // Sevkiyat sayısı tam sayıdır: eksen 1'er artsın (0,2 / 0,4 gibi ara değerler çıkmasın)
                d.AxisY.NumericScaleOptions.AutoGrid = false;
                d.AxisY.NumericScaleOptions.GridSpacing = 1;
                d.AxisY.Title.Text = "Sevkiyat sayısı";
                d.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            }
            return chart;
        }
    }

    public class DashboardModule : ModuleBase<DashboardViewModel>
    {
        public DashboardModule(DashboardViewModel vm) : base(vm) { }

        protected override void BuildUi()
        {
            // Üst: grafik + bildirimler; alt: bekleyen/aktif sevkiyatlar
            var top = new TableLayoutPanel { Dock = DockStyle.Top, Height = 320, ColumnCount = 2, RowCount = 1 };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));

            top.Controls.Add(Ui.Group("Sevkiyat Durumları", Charts.Pie("Sevkiyat Durum Dağılımı", ViewModel.ChartData)), 0, 0);

            var list = new ListBoxControl { BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            list.Items.AddRange(ViewModel.Notifications.ToArray());
            list.Appearance.Font = new Font("Segoe UI", 10f);
            list.ItemHeight = 28;
            top.Controls.Add(Ui.Group("Sistem Bildirimleri", list), 1, 0);

            var grid = new GridControl();
            var view = new GridView(grid);
            grid.MainView = view;
            Ui.ReadOnlyList(view);
            Ui.AddColumn(view, nameof(Sevkiyat.SevkiyatId), "No", 50);
            Ui.AddColumn(view, "Musteri.Unvan", "Müşteri");
            Ui.AddColumn(view, "Musteri.Adres", "Adres", 280);
            Ui.AddColumn(view, nameof(Sevkiyat.CikisTarihi), "Tarih", format: "dd.MM.yyyy HH:mm");
            Ui.AddColumn(view, nameof(Sevkiyat.Durum), "Durum");
            grid.DataSource = ViewModel.Shipments;

            var bottom = Ui.Group("Bekleyen / Aktif Sevkiyatlar", grid);
            Controls.Add(bottom);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            Controls.Add(top);
        }
    }

    public class StatisticsModule : ModuleBase<StatisticsViewModel>
    {
        public StatisticsModule(StatisticsViewModel vm) : base(vm) { }

        protected override void BuildUi()
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            table.Controls.Add(Ui.Group("Sevkiyat Durum Dağılımı", Charts.Pie("Sevkiyat Durumları", ViewModel.StatusData)), 0, 0);
            table.Controls.Add(Ui.Group("Araç Başına Sevkiyat", Charts.Bar("Araç Performansı", ViewModel.VehicleData, "Sevkiyat")), 1, 0);
            Controls.Add(table);
        }
    }

    public class LogsModule : ModuleBase<LogsViewModel>
    {
        private GridControl _grid;

        public LogsModule(LogsViewModel vm) : base(vm) { }

        protected override void BuildUi()
        {
            _grid = new GridControl();
            var view = new GridView(_grid);
            _grid.MainView = view;
            Ui.ReadOnlyList(view);
            view.OptionsView.ShowAutoFilterRow = true;
            var colTarih = Ui.AddColumn(view, nameof(SystemLog.Tarih), "Tarih", 150, format: "dd.MM.yyyy HH:mm:ss");
            Ui.AddColumn(view, nameof(SystemLog.KullaniciAdi), "Kullanıcı", 150);
            Ui.AddColumn(view, nameof(SystemLog.IslemTuru), "İşlem Türü", 110);
            Ui.AddColumn(view, nameof(SystemLog.Mesaj), "Açıklama", 600);
            colTarih.SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
            Controls.Add(Ui.Group("Sistem Logları", _grid));
        }

        public override void OnShown()
        {
            ViewModel.OnLoaded();
            _grid.DataSource = ViewModel.Logs;
        }
    }

    public class ProfileModule : ModuleBase<ProfileViewModel>
    {
        public ProfileModule(ProfileViewModel vm) : base(vm) { }

        protected override void BuildUi()
        {
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            layout.Root.GroupBordersVisible = false;
            var group = layout.Root.AddGroup("Profil Bilgileri");

            var txtUser = new TextEdit { EditValue = ViewModel.Username };
            txtUser.Properties.ReadOnly = true;
            var txtRole = new TextEdit { EditValue = ViewModel.Role };
            txtRole.Properties.ReadOnly = true;
            var txtPassword = new TextEdit();
            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Properties.NullValuePrompt = "Yeni şifre";
            txtPassword.DataBindings.Add("EditValue", ViewModel, nameof(ViewModel.Password), true, DataSourceUpdateMode.OnPropertyChanged);

            var btnSave = Ui.Button("GÜNCELLE", "svgimages/save/save.svg", 150, 32);
            btnSave.Click += (s, e) => ViewModel.Save();

            Ui.AddField(group, "Kullanıcı Adı:", txtUser);
            Ui.AddField(group, "Rol:", txtRole);
            Ui.AddField(group, "Şifre:", txtPassword);
            var btnItem = Ui.AddControl(group, btnSave, 36);
            btnItem.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            btnItem.MaxSize = new Size(160, 36);
            btnItem.MinSize = new Size(160, 36);
            group.AddItem(new EmptySpaceItem(), btnItem, DevExpress.XtraLayout.Utils.InsertType.Right);
            layout.Root.AddItem(new EmptySpaceItem()); // grup kutusu içeriği kadar yüksek kalsın

            // Form en fazla 520 px genişlikte kalsın
            var host = new Panel { Dock = DockStyle.Left, Width = 520 };
            host.Controls.Add(layout);
            Controls.Add(host);
        }
    }
}
