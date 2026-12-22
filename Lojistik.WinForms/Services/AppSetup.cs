using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace Lojistik.WinForms.Services
{
    /// <summary>Uygulama geneli görünüm ayarları: tema, yazı tipi ve DevExpress metinlerinin Türkçesi.</summary>
    public static class AppSetup
    {
        public static void Apply()
        {
            // WPF sürümündeki Office2019Colorful temasının karşılığı
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2019Colorful);
            Localizer.Active = new TurkishEditorsLocalizer();
        }

        /// <summary>
        /// Mesaj kutusu butonları ve tarih seçici gibi DevExpress metinlerinin Türkçesi
        /// (DevExpress'in Türkçe dil paketi nuget.org'da bulunmuyor).
        /// </summary>
        private class TurkishEditorsLocalizer : Localizer
        {
            public override string GetLocalizedString(StringId id) => id switch
            {
                StringId.XtraMessageBoxYesButtonText => "Evet",
                StringId.XtraMessageBoxNoButtonText => "Hayır",
                StringId.XtraMessageBoxOkButtonText => "Tamam",
                StringId.XtraMessageBoxCancelButtonText => "İptal",
                StringId.XtraMessageBoxAbortButtonText => "Durdur",
                StringId.XtraMessageBoxRetryButtonText => "Yeniden Dene",
                StringId.XtraMessageBoxIgnoreButtonText => "Yoksay",
                StringId.DateEditToday => "Bugün",
                StringId.DateEditClear => "Temizle",
                _ => base.GetLocalizedString(id)
            };
        }
    }
}
