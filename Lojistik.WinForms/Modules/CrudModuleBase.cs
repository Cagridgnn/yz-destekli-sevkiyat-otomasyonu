using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Lojistik.Entities;
using Lojistik.WinForms.Forms;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Modules
{
    /// <summary>
    /// Grid üzerinde ekle / güncelle / sil yapılan ekranların generic soyut tabanı
    /// (WPF'teki CrudViewModelBase&lt;T&gt; ekranlarının WinForms karşılığı).
    /// Alt sınıflar yalnızca grup başlığını ve kolonları tanımlar.
    /// </summary>
    public abstract class CrudModuleBase<T> : ModuleBase<CrudViewModelBase<T>> where T : class, new()
    {
        protected GridControl Grid { get; private set; }
        protected GridView View { get; private set; }

        protected CrudModuleBase(CrudViewModelBase<T> viewModel) : base(viewModel) { }

        /// <summary>Grup kutusunun başlığı (ör. "Müşteriler").</summary>
        protected abstract string GroupTitle { get; }

        /// <summary>Kolonları ekler (Ui.AddColumn ile).</summary>
        protected abstract void ConfigureColumns(GridView view);

        protected override void BuildUi()
        {
            var btnDelete = Ui.Button("Seçili Kaydı Sil", "svgimages/icon builder/actions_delete.svg", 160);
            var btnRefresh = Ui.Button("Yenile", "svgimages/icon builder/actions_refresh.svg", 110);
            var hint = Ui.Label("Yeni kayıt için en üstteki boş satıra yazın; satırdan çıkınca kaydedilir.", color: Color.Gray);
            hint.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Default;
            hint.Margin = new Padding(8, 9, 0, 0);

            Grid = new GridControl();
            View = new GridView(Grid);
            Grid.MainView = View;
            View.OptionsView.NewItemRowPosition = NewItemRowPosition.Top;
            View.OptionsView.ShowGroupPanel = false;
            View.OptionsBehavior.Editable = true;
            View.OptionsView.ColumnAutoWidth = true;
            Ui.StyleGrid(View);
            View.NewItemRowText = "Yeni kayıt eklemek için buraya tıklayın";
            ConfigureColumns(View);

            Grid.DataSource = ViewModel.Items;

            // Satırdan çıkılınca ViewModel kaydeder; hata varsa satır geçersiz kalır ve mesaj gösterilir
            View.ValidateRow += (s, e) =>
            {
                var item = (T)e.Row;
                bool isNew = View.IsNewItemRow(e.RowHandle);
                string err = ViewModel.ValidateRow(item, isNew);
                if (!string.IsNullOrEmpty(err))
                {
                    e.Valid = false;
                    e.ErrorText = err;
                }
            };
            // DevExpress'in varsayılan (İngilizce ekli) sorusu yerine Türkçe uyarı; satır düzenlemede kalır, Esc ile iptal edilir
            View.InvalidRowException += (s, e) =>
            {
                e.ExceptionMode = ExceptionMode.NoAction;
                ViewModel.Dialog.Warning(e.ErrorText + "\n\nDüzeltip tekrar deneyin ya da vazgeçmek için Esc'ye basın.", "Kayıt Hatası");
            };
            View.RowUpdated += (s, e) => View.RefreshRow(e.RowHandle); // yeni kaydın ID'si görünsün

            View.FocusedRowChanged += (s, e) => ViewModel.SelectedItem = View.GetFocusedRow() as T;

            btnDelete.Click += (s, e) => ViewModel.Delete();
            btnRefresh.Click += (s, e) => ViewModel.Load();
            btnDelete.Enabled = false;
            ViewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(ViewModel.CanDelete)) btnDelete.Enabled = ViewModel.CanDelete;
            };

            Controls.Add(Ui.Group(GroupTitle, Grid));
            Controls.Add(Ui.Toolbar(btnDelete, btnRefresh, hint));
        }

        public override void OnShown()
        {
            ViewModel.Load();
            ViewModel.SelectedItem = View.GetFocusedRow() as T;
        }
    }

    public class MusteriYonetimiModule : CrudModuleBase<Musteri>
    {
        public MusteriYonetimiModule(MusteriYonetimiViewModel vm) : base(vm) { }

        protected override string GroupTitle => "Müşteriler";

        protected override void ConfigureColumns(GridView view)
        {
            Ui.AddColumn(view, nameof(Musteri.MusteriId), "ID", 50, readOnly: true);
            Ui.AddColumn(view, nameof(Musteri.Unvan), "Unvan");
            Ui.AddColumn(view, nameof(Musteri.YetkiliKisi), "Yetkili Kişi");
            Ui.AddColumn(view, nameof(Musteri.Telefon), "Telefon");
            Ui.AddColumn(view, nameof(Musteri.Adres), "Adres", 260);
            Ui.AddColumn(view, nameof(Musteri.MesafeKm), "Mesafe (km)", 90);
        }
    }

    public class SoforYonetimiModule : CrudModuleBase<Sofor>
    {
        public SoforYonetimiModule(SoforYonetimiViewModel vm) : base(vm) { }

        protected override string GroupTitle => "Şoförler";

        protected override void ConfigureColumns(GridView view)
        {
            Ui.AddColumn(view, nameof(Sofor.SoforId), "ID", 50, readOnly: true);
            Ui.AddColumn(view, nameof(Sofor.AdSoyad), "Ad Soyad");
            Ui.AddColumn(view, nameof(Sofor.Telefon), "Telefon");
            Ui.AddColumn(view, nameof(Sofor.AktifMi), "Aktif", 70);
        }
    }
}
