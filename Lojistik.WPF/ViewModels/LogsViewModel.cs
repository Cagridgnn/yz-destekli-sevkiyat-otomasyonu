using DevExpress.Mvvm;
using Lojistik.Entities;
using Lojistik.Interface;
using Lojistik.WPF.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Lojistik.WPF.ViewModels
{
    public class LogsViewModel : ViewModelBase
    {
        private ILogService _logService;

        public LogsViewModel()
        {
            Logs = new ObservableCollection<SystemLog>();
            // Debugging
            Logs.Add(new SystemLog { Tarih = System.DateTime.Now, Mesaj = "Initialized", KullaniciAdi = "Debug", IslemTuru = "Init" });
            
            OnLoadedCommand = new DelegateCommand(OnLoaded);
        }

        public ICommand OnLoadedCommand { get; private set; }

        public void OnLoaded()
        {
            if (_logService == null)
            {
                try
                {
                    _logService = ServiceFactory.CreateLogService();
                }
                catch (System.Exception ex)
                {
                     MessageBoxService.ShowMessage("Servis hatası: " + ex.Message, "Hata", MessageButton.OK, MessageIcon.Error);
                     return;
                }
            }
            
            LoadLogs();
        }

        public ObservableCollection<SystemLog> Logs { get; }

        public void LoadLogs()
        {
            if (_logService == null) return;
            
            Logs.Clear();
            string err = _logService.Listele(out var logList);
            if (!string.IsNullOrEmpty(err))
            {
                 MessageBoxService.ShowMessage("Loglar yüklenirken hata: " + err, "Hata", MessageButton.OK, MessageIcon.Error);
            }
            else if (logList != null)
            {
                foreach (var log in logList)
                {
                    Logs.Add(log);
                }
            }
        }
        
        public IMessageBoxService MessageBoxService => GetService<IMessageBoxService>();
    }
}
