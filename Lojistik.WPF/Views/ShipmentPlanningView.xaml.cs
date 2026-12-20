using System.Windows.Controls;
using DevExpress.Xpf.Map;
using System;

namespace Lojistik.WPF.Views
{
    public partial class ShipmentPlanningView : UserControl
    {
        public ShipmentPlanningView()
        {
            InitializeComponent();
        }

        private void ExportPdf_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF dosyası (*.pdf)|*.pdf",
                FileName = $"Sevkiyatlar_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                shipmentsView.ExportToPdf(dialog.FileName);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"PDF oluşturulamadı: {ex.Message}", "Hata",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
