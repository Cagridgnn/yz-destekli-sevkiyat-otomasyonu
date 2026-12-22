using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Lojistik.Entities;
using Lojistik.WinForms.Forms;
using Lojistik.WinForms.Services;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Modules
{
    /// <summary>Araç kartları: resim, plaka, model, kapasite, durum seçimi, resim seç ve sil.</summary>
    public class VehicleManagementModule : ModuleBase<VehicleManagementViewModel>
    {
        private FlowLayoutPanel _cards;

        public VehicleManagementModule(VehicleManagementViewModel vm) : base(vm) { }

        protected override void BuildUi()
        {
            var btnAdd = Ui.AccentButton("Yeni Araç Ekle", "svgimages/icon builder/actions_add.svg", 160);
            btnAdd.Enabled = ViewModel.CanManageAll;
            btnAdd.Click += (s, e) =>
            {
                var vm = ViewModel.CreateAracFormViewModel();
                using var form = new AracForm(vm);
                if (form.ShowDialog(FindForm()) == DialogResult.OK) ViewModel.OnVehicleAdded(vm);
            };

            _cards = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(0, 4, 0, 0), BackColor = Ui.PageBack };
            ViewModel.Vehicles.ListChanged += (s, e) => RebuildCards();

            Controls.Add(_cards);
            Controls.Add(Ui.Toolbar(btnAdd));
        }

        public override void OnShown() => ViewModel.OnLoaded();

        private void RebuildCards()
        {
            _cards.SuspendLayout();
            foreach (Control c in _cards.Controls.Cast<Control>().ToList()) c.Dispose();
            _cards.Controls.Clear();
            foreach (var arac in ViewModel.Vehicles) _cards.Controls.Add(new VehicleCard(arac, ViewModel));
            _cards.ResumeLayout();
        }
    }

    /// <summary>Tek bir aracın kartı (WPF'teki ItemsControl DataTemplate'inin karşılığı).</summary>
    public class VehicleCard : PanelControl
    {
        private const int CardWidth = 260, Inner = 16;

        public VehicleCard(Arac arac, VehicleManagementViewModel vm)
        {
            Size = new Size(CardWidth, 372);
            Margin = new Padding(8);
            BorderStyle = BorderStyles.NoBorder;
            Appearance.BackColor = Ui.PageBack;
            Appearance.Options.UseBackColor = true;
            Paint += (s, e) => DrawCard(e.Graphics);
            int w = CardWidth - 2 * Inner;

            var picture = new PictureEdit { Bounds = new Rectangle(Inner, Inner, w, 140), Image = AppImages.LoadVehicleImage(arac.ResimYolu) };
            picture.Properties.SizeMode = PictureSizeMode.Zoom;
            picture.Properties.ShowMenu = false;
            picture.Properties.ReadOnly = true;
            picture.Properties.BorderStyle = BorderStyles.NoBorder;
            picture.Properties.Appearance.BackColor = AppImages.EdgeColor(picture.Image); // resim kenarıyla aynı zemin

            var plate = Ui.Label(arac.Plaka, 14f, FontStyle.Bold, Color.FromArgb(15, 23, 42));
            plate.AutoSizeMode = LabelAutoSizeMode.None;
            plate.Bounds = new Rectangle(Inner, 166, w - 96, 30);
            var badge = new StatusBadge(arac.Durum) { Bounds = new Rectangle(CardWidth - Inner - 92, 170, 92, 24) };

            var model = Ui.Label(arac.MarkaModel, 9.75f, color: Ui.TextMuted);
            model.AutoSizeMode = LabelAutoSizeMode.None;
            model.Bounds = new Rectangle(Inner, 200, w, 20);
            var capacity = Ui.Label($"Kapasite: {arac.KapasiteKg:#,0.##} kg", 9.75f, color: Ui.TextMuted);
            capacity.AutoSizeMode = LabelAutoSizeMode.None;
            capacity.Bounds = new Rectangle(Inner, 222, w, 20);

            var statusLabel = Ui.Label("Durumu değiştir", 8.5f, color: Ui.TextMuted);
            statusLabel.AutoSizeMode = LabelAutoSizeMode.None;
            statusLabel.Bounds = new Rectangle(Inner, 250, w, 18);
            var status = new ComboBoxEdit { Bounds = new Rectangle(Inner, 270, w, 28), EditValue = arac.Durum };
            status.Properties.Items.AddRange(vm.StatusList);
            status.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            // Sayfa tekerlekle kaydırılırken imleç kutunun üstünden geçince durum değişip kaydedilmesin
            status.Properties.AllowMouseWheel = false;
            status.EditValueChanged += (s, e) =>
            {
                vm.ChangeStatus(arac, status.Text);
                badge.Durum = arac.Durum; // kayıt başarısızsa ViewModel listeyi yeniler, rozet doğru kalır
            };

            int half = (w - 8) / 2;
            var btnImage = Ui.Button("Resim Seç", "svgimages/icon builder/actions_image.svg", half, 30);
            btnImage.Location = new Point(Inner, 314);
            btnImage.Click += (s, e) =>
            {
                using var dialog = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" };
                if (dialog.ShowDialog() == DialogResult.OK) vm.SelectImage(arac, dialog.FileName);
            };

            var btnDelete = Ui.Button("Aracı Sil", "svgimages/icon builder/actions_delete.svg", half, 30);
            btnDelete.Location = new Point(Inner + half + 8, 314);
            btnDelete.Appearance.ForeColor = Ui.Red;
            btnDelete.Appearance.Options.UseForeColor = true;
            btnDelete.Enabled = vm.CanManageAll;
            btnDelete.Click += (s, e) => vm.DeleteVehicle(arac);

            Controls.AddRange(new Control[] { picture, plate, badge, model, capacity, statusLabel, status, btnImage, btnDelete });
        }

        /// <summary>Yuvarlatılmış beyaz kart ve ince kenarlık.</summary>
        private void DrawCard(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            const int d = 20;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(Ui.Border);
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }

    /// <summary>Durumu renkli hap şeklinde gösteren rozet (ör. yeşil "Uygun", kırmızı "Tamirde").</summary>
    public class StatusBadge : Control
    {
        private string _durum;

        public StatusBadge(string durum)
        {
            _durum = durum;
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        public string Durum
        {
            get => _durum;
            set { _durum = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var font = new Font("Segoe UI Semibold", 8.75f);
            var textSize = g.MeasureString(_durum ?? "", font);
            int pillW = Math.Min(Width - 1, (int)textSize.Width + 18);
            var r = new Rectangle(Width - 1 - pillW, 0, pillW, Height - 1);
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(r.X, r.Y, r.Height, r.Height, 90, 180);
            path.AddArc(r.Right - r.Height, r.Y, r.Height, r.Height, 270, 180);
            path.CloseFigure();
            using var fill = new SolidBrush(Ui.StatusTint(_durum));
            using var text = new SolidBrush(Ui.StatusColor(_durum));
            g.FillPath(fill, path);
            g.DrawString(_durum, font, text, r, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        }
    }
}
