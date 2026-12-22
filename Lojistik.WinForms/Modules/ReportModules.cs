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
        /// <summary>Durum dağılımı: ortasında toplamı yazan halka grafik, dilimler durum renginde.</summary>
        public static ChartControl Pie(List<ChartData> data)
        {
            var chart = NewChart();
            var series = new Series("Durum", ViewType.Doughnut)
            {
                DataSource = data,
                ArgumentDataMember = nameof(ChartData.Argument)
            };
            series.ValueDataMembers.AddRange(nameof(ChartData.Value));
            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False; // sayılar lejantta
            series.LegendTextPattern = "{A} ({V})";
            var view = (DoughnutSeriesView)series.View;
            view.HoleRadiusPercent = 62;
            view.TotalLabel.Visible = true;
            view.TotalLabel.TextPattern = "Toplam\n{TV}";
            view.TotalLabel.Font = new Font("Segoe UI Semibold", 12f);
            chart.Series.Add(series);
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
            chart.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
            chart.Legend.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chart.Legend.Font = new Font("Segoe UI", 9.75f);

            // Her durum uygulamanın her yerinde aynı renkte görünsün
            chart.CustomDrawSeriesPoint += (s, e) =>
            {
                var color = Ui.StatusColor(e.SeriesPoint.Argument);
                e.SeriesDrawOptions.Color = color;
                e.LegendDrawOptions.Color = color;
                if (e.SeriesDrawOptions is PieDrawOptions pie) pie.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            };
            return chart;
        }

        private static ChartControl NewChart()
        {
            var chart = new ChartControl { Dock = DockStyle.Fill };
            chart.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            return chart;
        }

        public static ChartControl Bar(List<ChartData> data, string seriesName)
        {
            var chart = NewChart();
            var series = new Series(seriesName, ViewType.Bar)
            {
                DataSource = data,
                ArgumentDataMember = nameof(ChartData.Argument)
            };
            series.ValueDataMembers.AddRange(nameof(ChartData.Value));
            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series.ArgumentScaleType = ScaleType.Qualitative;
            var bar = (BarSeriesView)series.View;
            bar.Color = Ui.Primary;
            bar.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
            bar.BarWidth = 0.5;
            bar.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chart.Series.Add(series);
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
            // Üstte karşılama; ardından özet kartları, grafik + bildirimler ve bekleyen sevkiyatlar
            var welcome = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.Transparent };
            var lblGreeting = Ui.Label(ViewModel.Greeting, 15f, FontStyle.Bold, Color.FromArgb(15, 23, 42));
            lblGreeting.Location = new Point(2, 0);
            lblGreeting.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Default;
            var lblSub = Ui.Label($"{ViewModel.DateText}  ·  {ViewModel.RoleText}", 9.75f, color: Ui.TextMuted);
            lblSub.Location = new Point(3, 32);
            lblSub.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Default;
            welcome.Controls.Add(lblGreeting);
            welcome.Controls.Add(lblSub);

            var stats = new TableLayoutPanel { Dock = DockStyle.Top, Height = 104, ColumnCount = ViewModel.Stats.Count, RowCount = 1 };
            for (int i = 0; i < ViewModel.Stats.Count; i++)
            {
                stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / ViewModel.Stats.Count));
                var s = ViewModel.Stats[i];
                var card = new StatCard(s.Title, s.Value.ToString(), s.Durum == null ? Ui.Primary : Ui.StatusColor(s.Durum), s.Hint, StatIcon(s))
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(i == 0 ? 0 : 6, 0, i == ViewModel.Stats.Count - 1 ? 0 : 6, 0)
                };
                stats.Controls.Add(card, i, 0);
            }

            var top = new TableLayoutPanel { Dock = DockStyle.Top, Height = 300, ColumnCount = 2, RowCount = 1 };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));
            var chartCard = Ui.Group("Sevkiyat Durumları", Charts.Pie(ViewModel.ChartData));
            chartCard.Margin = new Padding(0, 0, 6, 0);
            top.Controls.Add(chartCard, 0, 0);
            var notifyCard = Ui.Group("Bildirimler", new NotificationList(ViewModel.Notifications), $"{ViewModel.Notifications.Count} yeni");
            notifyCard.Margin = new Padding(6, 0, 0, 0);
            top.Controls.Add(notifyCard, 1, 0);

            var grid = new GridControl();
            var view = new GridView(grid);
            grid.MainView = view;
            Ui.ReadOnlyList(view);
            Ui.AddColumn(view, nameof(Sevkiyat.SevkiyatId), "No", 45);
            Ui.AddColumn(view, "Musteri.Unvan", "Müşteri", 130);
            Ui.AddColumn(view, "Musteri.Adres", "Adres", 170);
            Ui.AddColumn(view, "Arac.Plaka", "Araç", 90);
            Ui.AddColumn(view, "Sofor.AdSoyad", "Şoför", 120);
            Ui.AddColumn(view, nameof(Sevkiyat.CikisTarihi), "Çıkış", 120, format: "dd.MM.yyyy HH:mm");
            Ui.AddColumn(view, nameof(Sevkiyat.Durum), "Durum", 110);
            grid.DataSource = ViewModel.Shipments;

            var bottom = Ui.Group("Bekleyen / Aktif Sevkiyatlar", grid, $"{ViewModel.Shipments.Count} kayıt");
            Controls.Add(bottom);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 12 });
            Controls.Add(top);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 12 });
            Controls.Add(stats);
            Controls.Add(welcome);
        }

        private static string StatIcon(StatItem s) => s.Durum switch
        {
            null => "svgimages/outlook inspired/tasklist.svg",
            "Hazırlanıyor" => "svgimages/outlook inspired/inprogress.svg",
            "Yolda" => "svgimages/outlook inspired/mapit.svg",
            "Teslim Edildi" => "svgimages/outlook inspired/shipmentreceived.svg",
            _ => "svgimages/outlook inspired/shipment.svg"
        };
    }

    /// <summary>Bildirim listesi: her satırda seviyesine göre renkli ikon ve mesaj.</summary>
    internal class NotificationList : Control
    {
        private readonly List<Bildirim> _items;
        private readonly Dictionary<BildirimSeviyesi, Image> _icons;

        public NotificationList(List<Bildirim> items)
        {
            _items = items;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            _icons = new()
            {
                [BildirimSeviyesi.Bilgi] = Ui.TintIcon("svgimages/icon builder/actions_info.svg", 18, Ui.Primary),
                [BildirimSeviyesi.Basari] = Ui.TintIcon("svgimages/icon builder/actions_checkcircled.svg", 18, Ui.Green),
                [BildirimSeviyesi.Uyari] = Ui.TintIcon("svgimages/icon builder/security_warningcircled1.svg", 18, Ui.Amber),
                [BildirimSeviyesi.Hata] = Ui.TintIcon("svgimages/icon builder/actions_deletecircled.svg", 18, Ui.Red)
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using var font = new Font("Segoe UI", 9.75f);
            using var text = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var line = new Pen(Color.FromArgb(241, 245, 249));
            int y = 2;
            foreach (var item in _items)
            {
                var textRect = new RectangleF(30, y + 7, Width - 36, 40);
                var size = g.MeasureString(item.Mesaj, font, (int)textRect.Width);
                int h = Math.Max(34, (int)size.Height + 14);
                var icon = _icons[item.Seviye];
                if (icon != null) g.DrawImage(icon, 2, y + 8);
                g.DrawString(item.Mesaj, font, text, new RectangleF(30, y + 7, Width - 36, h));
                y += h;
                g.DrawLine(line, 30, y - 1, Width - 4, y - 1);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) foreach (var i in _icons.Values) i?.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>Profil kartının üst kısmı: baş harfli yuvarlak avatar, kullanıcı adı ve rol rozeti.</summary>
    internal class ProfileHeader : Control
    {
        private readonly string _user, _role;

        public ProfileHeader(string user, string role)
        {
            _user = user ?? "";
            _role = role ?? "";
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var avatar = new Rectangle(4, (Height - 72) / 2, 72, 72);
            using (var bg = new System.Drawing.Drawing2D.LinearGradientBrush(avatar, Color.FromArgb(37, 99, 235), Color.FromArgb(30, 58, 138), 45f))
                g.FillEllipse(bg, avatar);
            string initials = _user.Length == 0 ? "?" : _user.Substring(0, 1).ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            using (var f = new Font("Segoe UI Semibold", 20f))
            using (var w = new SolidBrush(Color.White))
                g.DrawString(initials, f, w, avatar, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });

            using var nameFont = new Font("Segoe UI Semibold", 16f);
            using var nameBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            g.DrawString(_user, nameFont, nameBrush, 96, avatar.Y + 6);

            using var roleFont = new Font("Segoe UI Semibold", 9f);
            var size = g.MeasureString(_role, roleFont);
            var pill = new Rectangle(98, avatar.Y + 42, (int)size.Width + 20, 24);
            using (var path = CardPanel.RoundedRect(pill, 12))
            using (var fill = new SolidBrush(Color.FromArgb(219, 234, 254)))
                g.FillPath(fill, path);
            using (var rb = new SolidBrush(Ui.Primary))
                g.DrawString(_role, roleFont, rb, pill, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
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
            table.Controls.Add(Ui.Group("Sevkiyat Durum Dağılımı", Charts.Pie(ViewModel.StatusData)), 0, 0);
            table.Controls.Add(Ui.Group("Araç Başına Sevkiyat", Charts.Bar(ViewModel.VehicleData, "Sevkiyat")), 1, 0);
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
            // Üst kart: avatar, kullanıcı adı ve rol
            var header = Ui.Group(null, new ProfileHeader(ViewModel.Username, ViewModel.Role));
            header.Dock = DockStyle.Top;
            header.Height = 120;

            // Alt kart: şifre değiştirme
            var layout = new LayoutControl { Dock = DockStyle.Fill, BackColor = Color.White };
            layout.Root.GroupBordersVisible = false;
            layout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0);

            var txtUser = new TextEdit { EditValue = ViewModel.Username };
            txtUser.Properties.ReadOnly = true;
            var txtPassword = new TextEdit();
            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Properties.NullValuePrompt = "Yeni şifrenizi girin";
            txtPassword.DataBindings.Add("EditValue", ViewModel, nameof(ViewModel.Password), true, DataSourceUpdateMode.OnPropertyChanged);

            var btnSave = Ui.AccentButton("Şifreyi Güncelle", "svgimages/save/save.svg", 170, 36);
            btnSave.Click += (s, e) => ViewModel.Save();

            Ui.AddField(layout.Root, "Kullanıcı adı (değiştirilemez)", txtUser);
            Ui.AddSpace(layout.Root, 6);
            Ui.AddField(layout.Root, "Yeni şifre", txtPassword);
            Ui.AddSpace(layout.Root, 12);
            var btnItem = Ui.AddControl(layout.Root, btnSave, 36);
            btnItem.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            btnItem.MaxSize = btnItem.MinSize = new Size(180, 36);
            layout.Root.AddItem(new EmptySpaceItem(), btnItem, DevExpress.XtraLayout.Utils.InsertType.Right);
            layout.Root.AddItem(new EmptySpaceItem());

            var passwordCard = Ui.Group("Şifre Değiştir", layout, "Şifreniz SHA-256 ile saklanır");
            passwordCard.Dock = DockStyle.Top;
            passwordCard.Height = 270;

            // Kartlar en fazla 600 px genişlikte kalsın
            var host = new Panel { Dock = DockStyle.Left, Width = 600, BackColor = Ui.PageBack };
            host.Controls.Add(passwordCard);
            host.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Ui.PageBack });
            host.Controls.Add(header);
            Controls.Add(host);
        }
    }
}
