using System.Drawing.Drawing2D;

namespace Lojistik.WinForms.Forms
{
    /// <summary>
    /// Dashboard özet kartı: yuvarlatılmış beyaz kart, başlık, büyük sayı, kısa açıklama ve
    /// sağ üstte durum renginde yuvarlak ikon. Tamamen kendisi çizer (temadan bağımsız ve tutarlı).
    /// </summary>
    public class StatCard : Control
    {
        private readonly string _title;
        private readonly string _value;
        private readonly string _hint;
        private readonly Color _accent;
        private readonly Image _icon;

        public StatCard(string title, string value, Color accent, string hint = null, string svgIcon = null)
        {
            _title = title;
            _value = value;
            _hint = hint;
            _accent = accent;
            _icon = svgIcon == null ? null : Ui.TintIcon(svgIcon, 22, accent);
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 104;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = CardPanel.RoundedRect(r, 10))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(Ui.Border))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            // Sağ üstte durum renginin açık tonunda daire ve ikon
            var circle = new Rectangle(Width - 18 - 44, 16, 44, 44);
            using (var tint = new SolidBrush(Color.FromArgb(28, _accent)))
                g.FillEllipse(tint, circle);
            if (_icon != null)
                g.DrawImage(_icon, circle.X + (circle.Width - _icon.Width) / 2, circle.Y + (circle.Height - _icon.Height) / 2);

            using var titleFont = new Font("Segoe UI", 10f);
            using var valueFont = new Font("Segoe UI Semibold", 22f);
            using var hintFont = new Font("Segoe UI", 8.75f);
            using var titleBrush = new SolidBrush(Ui.TextMuted);
            using var valueBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var hintBrush = new SolidBrush(_accent);
            g.DrawString(_title, titleFont, titleBrush, 18, 14);
            g.DrawString(_value, valueFont, valueBrush, 14, 34);
            if (!string.IsNullOrEmpty(_hint))
                g.DrawString(_hint, hintFont, hintBrush, 18, 76);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _icon?.Dispose();
            base.Dispose(disposing);
        }
    }
}
