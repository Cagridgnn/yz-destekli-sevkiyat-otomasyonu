using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using Lojistik.Entities;
using Lojistik.WinForms.Services;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Forms
{
    /// <summary>Kaydet / İptal butonlu, etiketleri üstte alanlardan oluşan diyalog formlarının tabanı.</summary>
    public abstract class EditDialogBase : XtraForm
    {
        protected readonly LayoutControl FormLayout = new() { Dock = DockStyle.Fill };

        protected EditDialogBase(string title, Size size)
        {
            Text = title;
            Icon = AppImages.AppIcon;
            ClientSize = size;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            FormLayout.Root.GroupBordersVisible = false;
            FormLayout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(14);
            Controls.Add(FormLayout);
        }

        /// <summary>Alanlar eklendikten sonra çağrılır: altta sağa yaslı KAYDET / İptal.</summary>
        protected void AddButtons()
        {
            Ui.AddSpace(FormLayout.Root, 12);
            var btnSave = Ui.AccentButton("KAYDET", null, 100, 32);
            var btnCancel = Ui.Button("İptal", null, 100, 32);
            btnSave.Click += (s, e) => { if (TrySave()) { DialogResult = DialogResult.OK; Close(); } };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var saveItem = Ui.AddControl(FormLayout.Root, btnSave, 34);
            saveItem.SizeConstraintsType = SizeConstraintsType.Custom;
            saveItem.MinSize = saveItem.MaxSize = new Size(110, 34);
            var cancelItem = new LayoutControlItem { Control = btnCancel, TextVisible = false };
            cancelItem.SizeConstraintsType = SizeConstraintsType.Custom;
            cancelItem.MinSize = cancelItem.MaxSize = new Size(110, 34);
            FormLayout.Root.AddItem(cancelItem, saveItem, DevExpress.XtraLayout.Utils.InsertType.Right);
            FormLayout.Root.AddItem(new EmptySpaceItem(), saveItem, DevExpress.XtraLayout.Utils.InsertType.Left);
            FormLayout.Root.AddItem(new EmptySpaceItem()); // alanları yukarıda tutar
            CancelButton = btnCancel;
        }

        /// <summary>Alanları ViewModel'e aktarır ve kaydetmeyi dener; başarılıysa form kapanır.</summary>
        protected abstract bool TrySave();

        /// <summary>
        /// Açılır tablo listesi (GridLookUpEdit): diğer tablolarla aynı stil, "Durum" renkli,
        /// "AktifMi" alanı True/False yerine renkli "Aktif / Pasif".
        /// </summary>
        protected static GridLookUpEdit Lookup<T>(List<T> source, string displayMember, params (string field, string caption, int width)[] columns)
        {
            var lookup = new GridLookUpEdit();
            lookup.Properties.DataSource = source;
            lookup.Properties.DisplayMember = displayMember;
            lookup.Properties.NullText = "";
            lookup.Properties.NullValuePrompt = "Seçiniz";
            lookup.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            lookup.Properties.PopupWidthMode = DevExpress.XtraEditors.PopupWidthMode.UseEditorWidth; // alan genişliğinde açılsın
            lookup.Properties.PopupFormSize = new Size(0, 260);

            var view = lookup.Properties.PopupView as DevExpress.XtraGrid.Views.Grid.GridView;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowAutoFilterRow = false;
            view.OptionsView.ColumnAutoWidth = true;
            Ui.StyleGrid(view);
            foreach (var (field, caption, width) in columns)
            {
                var col = view.Columns.AddVisible(field, caption);
                col.Width = width;
                if (field == nameof(Sofor.AktifMi))
                    col.ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit(); // onay kutusu yerine yazı
            }
            view.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Column.FieldName == nameof(Sofor.AktifMi) && e.Value is bool aktif) e.DisplayText = aktif ? "Aktif" : "Pasif";
            };
            view.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName != nameof(Sofor.AktifMi) || e.CellValue is not bool aktif) return;
                e.Appearance.ForeColor = aktif ? Ui.Green : Ui.Red;
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            };
            return lookup;
        }

        protected static DateEdit DateTimeEdit(DateTime value)
        {
            var edit = new DateEdit { EditValue = value };
            edit.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
            edit.Properties.MaskSettings.Set("mask", "g");
            edit.Properties.UseMaskAsDisplayFormat = true;
            return edit;
        }
    }

    /// <summary>Sevkiyat ekle / güncelle formu. Doğrulamaların hepsi AddShipmentViewModel.Save içinde.</summary>
    public class ShipmentForm : EditDialogBase
    {
        private readonly AddShipmentViewModel _vm;
        private readonly GridLookUpEdit _customer, _vehicle, _driver;
        private readonly TextEdit _cargoType = new();
        private readonly SpinEdit _amount = new();
        private readonly DateEdit _departure, _arrival;
        private readonly ComboBoxEdit _status = new();

        public ShipmentForm(AddShipmentViewModel vm) : base(vm.Title, new Size(500, 600))
        {
            _vm = vm;

            _customer = Lookup(vm.Customers, nameof(Musteri.Unvan),
                (nameof(Musteri.Unvan), "Müşteri", 180), (nameof(Musteri.MesafeKm), "Mesafe (km)", 80));
            _vehicle = Lookup(vm.Vehicles, nameof(Arac.Plaka),
                (nameof(Arac.Plaka), "Plaka", 90), (nameof(Arac.MarkaModel), "Marka / Model", 150),
                (nameof(Arac.KapasiteKg), "Kapasite (kg)", 90), (nameof(Arac.Durum), "Durum", 80));
            _driver = Lookup(vm.Drivers, nameof(Sofor.AdSoyad),
                (nameof(Sofor.AdSoyad), "Ad Soyad", 160), (nameof(Sofor.Telefon), "Telefon", 110), (nameof(Sofor.AktifMi), "Aktif", 50));

            _amount.Properties.MinValue = 0;
            _amount.Properties.MaxValue = 100000;
            _amount.Properties.IsFloatValue = false;
            _departure = DateTimeEdit(vm.DepartureDate);
            _arrival = DateTimeEdit(vm.ArrivalDate);
            _status.Properties.Items.AddRange(vm.StatusList);
            _status.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            // ViewModel'deki mevcut değerler (güncellemede dolu gelir)
            _customer.EditValue = vm.SelectedCustomer;
            _vehicle.EditValue = vm.SelectedVehicle;
            _driver.EditValue = vm.SelectedDriver;
            _cargoType.EditValue = vm.CargoType;
            _amount.EditValue = vm.CargoAmount;
            _status.EditValue = vm.Status;

            Ui.AddField(FormLayout.Root, "Müşteri:", _customer);
            Ui.AddField(FormLayout.Root, "Yük Cinsi:", _cargoType);
            Ui.AddField(FormLayout.Root, "Miktar (Kg):", _amount);
            Ui.AddField(FormLayout.Root, "Araç:", _vehicle);
            Ui.AddField(FormLayout.Root, "Şoför:", _driver);
            Ui.AddField(FormLayout.Root, "Çıkış Tarihi:", _departure);
            Ui.AddField(FormLayout.Root, "Tahmini Varış:", _arrival);
            Ui.AddField(FormLayout.Root, "Durum:", _status);
            AddButtons();
        }

        protected override bool TrySave()
        {
            _vm.SelectedCustomer = _customer.GetSelectedDataRow() as Musteri;
            _vm.SelectedVehicle = _vehicle.GetSelectedDataRow() as Arac;
            _vm.SelectedDriver = _driver.GetSelectedDataRow() as Sofor;
            _vm.CargoType = _cargoType.Text;
            _vm.CargoAmount = Convert.ToInt32(_amount.Value);
            _vm.DepartureDate = _departure.DateTime;
            _vm.ArrivalDate = _arrival.DateTime;
            _vm.Status = _status.Text;
            return _vm.Save();
        }
    }

    /// <summary>Yeni araç formu. Doğrulama AracFormViewModel.Save içinde.</summary>
    public class AracForm : EditDialogBase
    {
        private readonly AracFormViewModel _vm;
        private readonly TextEdit _plaka = new(), _model = new();
        private readonly SpinEdit _kapasite = new();
        private readonly ComboBoxEdit _durum = new();

        public AracForm(AracFormViewModel vm) : base("Yeni Araç Ekle", new Size(420, 360))
        {
            _vm = vm;
            _kapasite.Properties.MinValue = 0;
            _kapasite.Properties.MaxValue = 100000;
            _kapasite.EditValue = vm.KapasiteKg;
            _durum.Properties.Items.AddRange(vm.StatusList.ToArray());
            _durum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _durum.EditValue = vm.Durum;
            _plaka.Properties.CharacterCasing = CharacterCasing.Upper;

            Ui.AddField(FormLayout.Root, "Plaka:", _plaka);
            Ui.AddField(FormLayout.Root, "Marka / Model:", _model);
            Ui.AddField(FormLayout.Root, "Kapasite (kg):", _kapasite);
            Ui.AddField(FormLayout.Root, "Durum:", _durum);
            AddButtons();
        }

        protected override bool TrySave()
        {
            _vm.Plaka = _plaka.Text;
            _vm.MarkaModel = _model.Text;
            _vm.KapasiteKg = _kapasite.Value;
            _vm.Durum = _durum.Text;
            return _vm.Save();
        }
    }
}
