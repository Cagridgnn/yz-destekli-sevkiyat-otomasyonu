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

            // Üst: sevkiyat seçimi (sol) + istem ve buton (sağ); alt: analiz sonucu
            var selectCard = Ui.Group("Analiz Edilecek Sevkiyat", grid, "bir satır seçin");
            selectCard.Margin = new Padding(0, 0, 6, 0);

            var promptPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var hint = Ui.Label("Gemini'ye gönderilecek istem. Sevkiyat bilgileri, müşteri adresinin hava durumu " +
                                "ve rota trafiği isteme otomatik eklenir.", 9f, color: Ui.TextMuted);
            hint.Dock = DockStyle.Top;
            prompt.Dock = DockStyle.Fill;
            prompt.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            prompt.Properties.Appearance.Options.UseFont = true;
            var buttonRow = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Color.White };
            _btnAnalyze.Location = new Point(0, 10);
            _btnAnalyze.Width = 180;
            buttonRow.Controls.Add(_btnAnalyze);
            promptPanel.Controls.Add(prompt);
            promptPanel.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6, BackColor = Color.White });
            promptPanel.Controls.Add(hint);
            promptPanel.Controls.Add(buttonRow);
            var promptCard = Ui.Group("Yapay Zeka İstemi", promptPanel);
            promptCard.Margin = new Padding(6, 0, 0, 0);

            var top = new TableLayoutPanel { Dock = DockStyle.Top, Height = 260, ColumnCount = 2, RowCount = 1, BackColor = Ui.PageBack };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            top.Controls.Add(selectCard, 0, 0);
            top.Controls.Add(promptCard, 1, 0);

            _result.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            var resultBox = Ui.Group("Analiz Sonucu", _result, "Google Gemini");
            Controls.Add(resultBox);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Ui.PageBack });
            Controls.Add(top);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _overlay != null) SplashScreenManager.CloseOverlayForm(_overlay);
            base.Dispose(disposing);
        }
    }
}
