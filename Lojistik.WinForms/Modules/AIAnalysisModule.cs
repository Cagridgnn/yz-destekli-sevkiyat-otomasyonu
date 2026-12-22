using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraSplashScreen;
using Lojistik.Entities;
using Lojistik.WinForms.Forms;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Modules
{
    public class AIAnalysisModule : ModuleBase<AIAnalysisViewModel>
    {
        private SimpleButton _btnAnalyze;
        private MemoEdit _result;
        private IOverlaySplashScreenHandle _overlay;
        private GridView _view;

        public AIAnalysisModule(AIAnalysisViewModel vm) : base(vm) { }

        // Grid ilk satırı odaklı açar ama bu ilk odak FocusedRowChanged olayını her zaman tetiklemez;
        // satıra tıklanmadan "ANALİZ ET"e basılınca da görünen seçim ViewModel'e aktarılmış olsun.
        public override void OnShown() => SyncSelection();

        private void SyncSelection() => ViewModel.SelectedShipment = _view.GetFocusedRow() as Sevkiyat;

        protected override void BuildUi()
        {
            var grid = new GridControl { Dock = DockStyle.Fill };
            var view = new GridView(grid);
            grid.MainView = view;
            Ui.ReadOnlyList(view);
            Ui.AddColumn(view, nameof(Sevkiyat.SevkiyatId), "ID", 50);
            Ui.AddColumn(view, "Musteri.Unvan", "Müşteri");
            Ui.AddColumn(view, "Arac.Plaka", "Araç");
            Ui.AddColumn(view, nameof(Sevkiyat.Durum), "Durum");
            Ui.AddColumn(view, nameof(Sevkiyat.TahminiVaris), "Varış", format: "dd.MM.yyyy HH:mm");
            grid.DataSource = ViewModel.Shipments;
            view.FocusedRowChanged += (s, e) => ViewModel.SelectedShipment = view.GetFocusedRow() as Sevkiyat;
            _view = view;

            var prompt = new MemoEdit();
            prompt.DataBindings.Add("EditValue", ViewModel, nameof(ViewModel.Prompt), true, DataSourceUpdateMode.OnPropertyChanged);

            _btnAnalyze = Ui.AccentButton("ANALİZ ET", "svgimages/outlook inspired/salesanalysis.svg", 160, 36);
            _btnAnalyze.Click += async (s, e) => { SyncSelection(); await ViewModel.Analyze(); };

            _result = new MemoEdit();
            _result.Properties.ReadOnly = true;
            _result.Properties.ScrollBars = ScrollBars.Vertical;
            _result.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
            _result.DataBindings.Add("EditValue", ViewModel, nameof(ViewModel.ResultText), true, DataSourceUpdateMode.Never);

            // Meşgulken buton kapanır ve sonuç alanında bekleme göstergesi çıkar (WPF'teki WaitIndicator)
            ViewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(ViewModel.ResultText))
                    BeginInvoke(() => _result.DeselectAll()); // yeni sonuç seçili (mavi) görünmesin
                if (e.PropertyName != nameof(ViewModel.IsBusy)) return;
                _btnAnalyze.Enabled = !ViewModel.IsBusy;
                if (ViewModel.IsBusy)
                    _overlay = SplashScreenManager.ShowOverlayForm(_result);
                else if (_overlay != null)
                {
                    SplashScreenManager.CloseOverlayForm(_overlay);
                    _overlay = null;
                }
            };

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.Controls.Add(Ui.Label("Analiz Edilecek Sevkiyatı Seçiniz:", 10f, FontStyle.Bold), 0, 0);
            table.Controls.Add(grid, 0, 1);
            table.Controls.Add(Ui.Label("Yapay Zeka Prompt:", 10f, FontStyle.Bold), 0, 2);
            prompt.Dock = DockStyle.Fill;
            table.Controls.Add(prompt, 0, 3);
            _btnAnalyze.Anchor = AnchorStyles.Left;
            table.Controls.Add(_btnAnalyze, 0, 4);

            var resultBox = Ui.Group("Analiz Sonucu", _result);
            table.Controls.Add(resultBox, 0, 5);
            Controls.Add(table);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _overlay != null) SplashScreenManager.CloseOverlayForm(_overlay);
            base.Dispose(disposing);
        }
    }
}
