using DevExpress.XtraEditors;
using Lojistik.WinForms.Forms;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Modules
{
    /// <summary>Ana formun içerik alanında gösterilen her ekranın uyguladığı arayüz.</summary>
    public interface IModuleView
    {
        /// <summary>Ekran içerik alanına yerleşip görünür olduktan sonra bir kez çağrılır.</summary>
        void OnShown();
    }

    /// <summary>
    /// Tüm modül ekranlarının generic tabanı: ViewModel'i tutar, kontrolleri oluşturma işini alt sınıfa bırakır.
    /// Ekranlar "ince"dir; iş kuralları ViewModel'de kalır.
    /// </summary>
    public abstract class ModuleBase<TViewModel> : XtraUserControl, IModuleView where TViewModel : ViewModelBase
    {
        protected ModuleBase(TViewModel viewModel)
        {
            ViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            Dock = DockStyle.Fill;
            Padding = new Padding(12);
            Appearance.BackColor = Ui.PageBack; // beyaz kutular gri zeminde öne çıksın
            Appearance.Options.UseBackColor = true;
            BuildUi();
        }

        protected TViewModel ViewModel { get; }

        /// <summary>Alt sınıf kontrollerini burada oluşturur ve ViewModel'e bağlar.</summary>
        protected abstract void BuildUi();

        public virtual void OnShown() { }
    }
}
