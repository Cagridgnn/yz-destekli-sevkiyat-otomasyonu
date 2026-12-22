using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using Lojistik.Entities;
using Lojistik.WinForms.Modules;
using Lojistik.WinForms.Services;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Forms
{
    /// <summary>
    /// Ana pencere: solda rol bazlı menü (AccordionControl, hamburger görünümü), sağda seçilen modül.
    /// Menü öğeleri MainViewModel.Modules'tan gelir.
    /// </summary>
    public class MainForm : XtraForm
    {
        private readonly MainViewModel _vm;
        private readonly AccordionControl _menu = new();
        private readonly PanelControl _content = new();
        private readonly LabelControl _header = new();
        private AccordionControlElement _lastSelected;

        /// <summary>Kullanıcı "Çıkış Yap" dediyse true; Program giriş ekranına döner.</summary>
        public bool CikisYapildi { get; private set; }

        public MainForm(Kullanici user)
        {
            _vm = new MainViewModel(user);

            Text = _vm.Title;
            Icon = AppImages.AppIcon;
            Size = new Size(1280, 820);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;

            _content.Dock = DockStyle.Fill;
            _content.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            _header.Dock = DockStyle.Top;
            _header.AutoSizeMode = LabelAutoSizeMode.None;
            _header.Height = 44;
            _header.Padding = new Padding(14, 0, 0, 0);
            _header.Appearance.Font = new Font("Segoe UI Semibold", 14f);
            _header.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

            _menu.Dock = DockStyle.Left;
            _menu.Width = 240;
            _menu.ViewType = AccordionControlViewType.HamburgerMenu;
            _menu.OptionsHamburgerMenu.DisplayMode = AccordionControlDisplayMode.Inline;
            _menu.ScrollBarMode = ScrollBarMode.Touch;
            _menu.AllowItemSelection = true; // açık olan modül menüde vurgulu görünsün
            _menu.ElementClick += (s, e) => OnMenuClick(e.Element);

            foreach (var module in _vm.Modules)
            {
                var el = new AccordionControlElement(ElementStyle.Item)
                {
                    Text = module.Title,
                    Tag = module
                };
                el.ImageOptions.SvgImage = Ui.Svg(IconFor(module.ViewName));
                el.ImageOptions.SvgImageSize = new Size(20, 20);
                _menu.Elements.Add(el);
            }

            Controls.Add(_content);
            Controls.Add(_header);
            Controls.Add(_menu);

            // İlk açılışta Dashboard seçilsin
            // (açılışta çıkabilecek diyaloglar kapandıktan sonra çalışsın diye mesaj kuyruğuna bırakılır)
            Shown += (s, e) => BeginInvoke(() => OnMenuClick(_menu.Elements[0]));
        }

        private void OnMenuClick(AccordionControlElement element)
        {
            if (element?.Tag is not ModuleViewModel module) return;

            if (module.IsAction)
            {
                // Çıkış Yap: onay alınırsa giriş ekranına dönülür; değilse önceki seçim korunur
                if (_vm.Logout())
                {
                    CikisYapildi = true;
                    Close();
                }
                else
                {
                    _menu.SelectedElement = _lastSelected;
                }
                return;
            }

            _lastSelected = element;
            _menu.SelectedElement = element;
            ShowModule(module);
        }

        private void ShowModule(ModuleViewModel module)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var viewModel = _vm.CreateContent(module);
                var view = ModuleFactory.Create(viewModel);

                _content.SuspendLayout();
                foreach (Control old in _content.Controls.Cast<Control>().ToList())
                {
                    _content.Controls.Remove(old);
                    old.Dispose();
                }
                _header.Text = module.Title;
                if (view != null) _content.Controls.Add(view);
                _content.ResumeLayout();

                (view as IModuleView)?.OnShown();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Ekran açılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private static string IconFor(string viewName) => viewName switch
        {
            "ViewDashboard" => "svgimages/business objects/bo_dashboard.svg",
            "ViewShipment" => "svgimages/outlook inspired/mapit.svg",
            "ViewKanban" => "svgimages/outlook inspired/tasklist.svg",
            "ViewAIAnalysis" => "svgimages/outlook inspired/salesanalysis.svg",
            "ViewVehicleManagement" => "svgimages/outlook inspired/shipment.svg",
            "ViewCustomers" => "svgimages/business objects/bo_customer.svg",
            "ViewDrivers" => "svgimages/business objects/bo_employee.svg",
            "ViewStatistics" => "svgimages/dashboards/chart.svg",
            "ViewLogs" => "svgimages/business objects/bo_audit_changehistory.svg",
            "ViewProfile" => "svgimages/business objects/bo_user.svg",
            "ActionLogout" => "svgimages/outlook inspired/close.svg",
            _ => null
        };
    }
}
