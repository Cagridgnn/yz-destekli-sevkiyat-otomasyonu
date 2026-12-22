using System.Drawing.Drawing2D;

namespace Lojistik.WinForms.Forms
{
    /// <summary>
    /// Başlıklı, yuvarlak köşeli beyaz kart. Eski gri başlık çubuklu GroupControl'ün yerine
    /// tüm ekranlarda bölümleri ayırmak için kullanılır; içerik kartın içine Dock=Fill yerleşir.
    /// </summary>
    public class CardPanel : Panel
    {
        private const int Radius = 10;
        private readonly string _title;
        private readonly string _subtitle;

        public CardPanel(string title, string subtitle = null)
        {
            _title = title;
            _subtitle = subtitle;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            BackColor = Ui.PageBack;
            Padding = new Padding(14, string.IsNullOrEmpty(title) ? 12 : 46, 14, 12);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Ui.PageBack);

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = RoundedRect(r, Radius))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(Ui.Border))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            if (string.IsNullOrEmpty(_title)) return;
            using var titleFont = new Font("Segoe UI Semibold", 11f);
            using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            g.DrawString(_title, titleFont, titleBrush, 14, 12);
            if (!string.IsNullOrEmpty(_subtitle))
            {
                using var subFont = new Font("Segoe UI", 9f);
                using var subBrush = new SolidBrush(Ui.TextMuted);
                var size = g.MeasureString(_subtitle, subFont);
                g.DrawString(_subtitle, subFont, subBrush, Width - 14 - size.Width, 15);
            }
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
