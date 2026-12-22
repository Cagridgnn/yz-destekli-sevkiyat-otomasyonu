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
            var btnAdd = Ui.Button("Yeni Araç Ekle", "svgimages/icon builder/actions_add.svg", 150);
            btnAdd.Enabled = ViewModel.CanManageAll;
            btnAdd.Click += (s, e) =>
            {
                var vm = ViewModel.CreateAracFormViewModel();
                using var form = new AracForm(vm);
                if (form.ShowDialog(FindForm()) == DialogResult.OK) ViewModel.OnVehicleAdded(vm);
            };

            _cards = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(4) };
            ViewModel.Vehicles.ListChanged += (s, e) => RebuildCards();

            Controls.Add(Ui.Group("Araç Listesi", _cards));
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
        public VehicleCard(Arac arac, VehicleManagementViewModel vm)
        {
            Size = new Size(260, 390);
            Margin = new Padding(10);
            Padding = new Padding(10);

            var picture = new PictureEdit { Dock = DockStyle.Top, Height = 150, Image = AppImages.LoadVehicleImage(arac.ResimYolu) };
            picture.Properties.SizeMode = PictureSizeMode.Zoom;
            picture.Properties.ShowMenu = false;
            picture.Properties.ReadOnly = true;

            var plate = Ui.Label(arac.Plaka, 14f, FontStyle.Bold);
            plate.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            plate.AutoSizeMode = LabelAutoSizeMode.None;
            plate.Dock = DockStyle.Top;
            plate.Height = 34;

            var model = Ui.Label($"<b>Model:</b> {arac.MarkaModel}");
            model.AllowHtmlString = true;
            model.Dock = DockStyle.Top;
            var capacity = Ui.Label($"<b>Kapasite:</b> {arac.KapasiteKg:0.##} KG");
            capacity.AllowHtmlString = true;
            capacity.Dock = DockStyle.Top;

            var status = new ComboBoxEdit { Dock = DockStyle.Top, EditValue = arac.Durum };
            status.Properties.Items.AddRange(vm.StatusList);
            status.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            status.EditValueChanged += (s, e) => vm.ChangeStatus(arac, status.Text);

            var btnImage = new SimpleButton { Text = "Resim Seç", Dock = DockStyle.Top, Height = 30 };
            btnImage.Click += (s, e) =>
            {
                using var dialog = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" };
                if (dialog.ShowDialog() == DialogResult.OK) vm.SelectImage(arac, dialog.FileName);
            };

            var btnDelete = new SimpleButton { Text = "Aracı Sil", Dock = DockStyle.Top, Height = 30, Enabled = vm.CanManageAll };
            btnDelete.Click += (s, e) => vm.DeleteVehicle(arac);

            // Dock=Top olanlar ters sırayla eklenir (sonuncu en üstte)
            Control Gap(int h) => new Panel { Dock = DockStyle.Top, Height = h, BackColor = Color.Transparent };
            Controls.AddRange(new Control[]
            {
                btnDelete, Gap(6), btnImage, Gap(10), status, Gap(10), capacity, Gap(4), model, plate, Gap(8), picture
            });
        }
    }
}
