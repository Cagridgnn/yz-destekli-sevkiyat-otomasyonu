using Lojistik.WinForms.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lojistik.WinForms.ViewModels
{
    /// <summary>
    /// Tüm ViewModel'lerin tabanı: özellik değişikliği bildirimi (WinForms DataBindings ile çalışır)
    /// ve kullanıcıya mesaj göstermek için IDialogService.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Mesaj servisi; testlerde veya farklı arayüzlerde değiştirilebilir.</summary>
        public IDialogService Dialog { get; set; } = new XtraDialogService();

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
