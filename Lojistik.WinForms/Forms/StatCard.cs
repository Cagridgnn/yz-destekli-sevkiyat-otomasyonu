using System.Drawing.Drawing2D;

namespace Lojistik.WinForms.Forms
{
    /// <summary>
    /// Dashboard özet kartı: yuvarlatılmış beyaz kart, solda renkli şerit, büyük sayı ve başlık.
    /// Tamamen kendisi çizer (dış görünüm temadan bağımsız ve tutarlı olsun diye).
    /// </summary>
    public class StatCard : Control
    {
        private readonly string _title;
        private readonly string _value;
        private readonly Color _accent;

        public StatCard(string title, string value, Color accent)
        {
            _title = title;
            _value = value;
            _accent = accent;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 92;
            Margin = new Padding(0, 0, 12, 0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = RoundedRect(r, 10))
            {
                using var fill = new SolidBrush(Color.White);
                using var pen = new Pen(Ui.Border);
                g.FillPath(fill, path);
                g.DrawPath(pen, path);

                // Sol şerit, kartın yuvarlak köşesine kırpılır
                g.SetClip(path);
                using var accent = new SolidBrush(_accent);
                g.FillRectangle(accent, 0, 0, 6, Height);
                g.ResetClip();
            }

            using var valueFont = new Font("Segoe UI Semibold", 22f);
            using var titleFont = new Font("Segoe UI", 10f);
            using var valueBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var titleBrush = new SolidBrush(Ui.TextMuted);
            g.DrawString(_title, titleFont, titleBrush, 22, 14);
            g.DrawString(_value, valueFont, valueBrush, 18, 36);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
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
