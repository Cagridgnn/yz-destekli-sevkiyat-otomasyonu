using DevExpress.XtraEditors;

namespace Lojistik.WinForms.Services
{
    /// <summary>
    /// ViewModel'lerin kullanıcıya mesaj göstermesi için soyutlama (WPF'teki IMessageBoxService karşılığı).
    /// ViewModel'ler WinForms kontrollerini tanımaz, yalnızca bu arayüzü kullanır.
    /// </summary>
    public interface IDialogService
    {
        void Info(string message, string caption = "Bilgi");
        void Warning(string message, string caption = "Uyarı");
        void Error(string message, string caption = "Hata");
        bool Confirm(string message, string caption);
    }

    /// <summary>DevExpress XtraMessageBox ile çalışan uygulama.</summary>
    public class XtraDialogService : IDialogService
    {
        public void Info(string message, string caption = "Bilgi") =>
            XtraMessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public void Warning(string message, string caption = "Uyarı") =>
            XtraMessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public void Error(string message, string caption = "Hata") =>
            XtraMessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public bool Confirm(string message, string caption) =>
            XtraMessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
