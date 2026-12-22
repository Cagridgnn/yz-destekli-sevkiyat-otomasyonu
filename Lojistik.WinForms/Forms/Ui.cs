using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

namespace Lojistik.WinForms.Forms
{
    /// <summary>Kodla kurulan ekranlarda tekrar eden kontrol oluşturma işlerini toplar.</summary>
    internal static class Ui
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);   // #2563EB (WPF sürümündeki buton rengi)
        public static readonly Color PageBack = Color.FromArgb(240, 242, 245); // #F0F2F5
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139); // slate-500
        public static readonly Color Border = Color.FromArgb(226, 232, 240);    // slate-200

        // Durum renkleri: sevkiyat ve araç durumları ekranlarda hep aynı renkle gösterilir
        public static readonly Color Amber = Color.FromArgb(217, 119, 6);
        public static readonly Color Green = Color.FromArgb(22, 163, 74);
        public static readonly Color Red = Color.FromArgb(220, 38, 38);
        public static readonly Color Slate = Color.FromArgb(100, 116, 139);

        /// <summary>Sevkiyat veya araç durumunun rengi.</summary>
        public static Color StatusColor(string durum) => durum switch
        {
            "Hazırlanıyor" or "Bekliyor" or "Planlandı" => Amber,
            "Yolda" or "Sevkiyatta" or "Info" => Primary,
            "Teslim Edildi" or "Uygun" => Green,
            "Bakımda" or "Warning" => Amber,
            "Tamirde" or "Error" => Red,
            _ => Slate
        };

        /// <summary>Durum renginin çok açık tonu (rozet ve sütun arka planları için).</summary>
        public static Color StatusTint(string durum)
        {
            var c = StatusColor(durum);
            return Color.FromArgb(255, c.R + (255 - c.R) * 88 / 100, c.G + (255 - c.G) * 88 / 100, c.B + (255 - c.B) * 88 / 100);
        }

        /// <summary>DevExpress'in yerleşik SVG ikon kütüphanesinden resim (ör. "svgimages/icon builder/actions_add.svg").</summary>
        public static SvgImage Svg(string path)
        {
            try { return DevExpress.Images.ImageResourceCache.Default.GetSvgImage(path.Replace(" ", "%20")); }
            catch { return null; }
        }

        public static SimpleButton Button(string text, string svgPath = null, int width = 160, int height = 34)
        {
            var b = new SimpleButton { Text = text, Size = new Size(width, height) };
            if (svgPath != null)
            {
                b.ImageOptions.SvgImage = Svg(svgPath);
                b.ImageOptions.SvgImageSize = new Size(16, 16);
            }
            return b;
        }

        /// <summary>Ekranın ana eylemi için mavi buton (ör. "Yeni Sevkiyat Ekle").</summary>
        public static SimpleButton AccentButton(string text, string svgPath = null, int width = 160, int height = 34)
        {
            var b = PrimaryButton(text, height);
            b.Width = width;
            b.Appearance.Font = new Font("Segoe UI Semibold", 9.75f);
            if (svgPath != null) b.ImageOptions.Image = WhiteIcon(svgPath, 16); // mavi zeminde beyaz ikon
            return b;
        }

        /// <summary>SVG ikonu verilen boyutta çizip tüm renklerini beyaza çevirir (saydamlık korunur).</summary>
        public static Image WhiteIcon(string svgPath, int size) => TintIcon(svgPath, size, Color.White);

        /// <summary>SVG ikonu verilen boyutta çizip tek renge boyar (saydamlık korunur).</summary>
        public static Image TintIcon(string svgPath, int size, Color color)
        {
            var svg = Svg(svgPath);
            if (svg == null) return null;
            using var rendered = svg.Render(null, size / svg.Width);
            if (rendered == null) return null;
            var white = new Bitmap(rendered.Width, rendered.Height);
            var matrix = new System.Drawing.Imaging.ColorMatrix(new[]
            {
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { color.R / 255f, color.G / 255f, color.B / 255f, 0, 1 }
            });
            using var attrs = new System.Drawing.Imaging.ImageAttributes();
            attrs.SetColorMatrix(matrix);
            using (var g = Graphics.FromImage(white))
                g.DrawImage(rendered, new Rectangle(0, 0, white.Width, white.Height), 0, 0, rendered.Width, rendered.Height, GraphicsUnit.Pixel, attrs);
            return white;
        }

        public static SimpleButton PrimaryButton(string text, int height = 45)
        {
            var b = new SimpleButton { Text = text, Height = height };
            b.Appearance.BackColor = Primary;
            b.Appearance.ForeColor = Color.White;
            b.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
            b.Appearance.Options.UseBackColor = true;
            b.Appearance.Options.UseForeColor = true;
            b.Appearance.Options.UseFont = true;
            return b;
        }

        public static LabelControl Label(string text, float size = 9.75f, FontStyle style = FontStyle.Regular, Color? color = null)
        {
            var l = new LabelControl { Text = text, AutoSizeMode = LabelAutoSizeMode.Vertical };
            l.Appearance.Font = new Font("Segoe UI", size, style);
            l.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            if (color.HasValue) l.Appearance.ForeColor = color.Value;
            return l;
        }

        /// <summary>Yatay buton çubuğu (araç çubuğu).</summary>
        public static FlowLayoutPanel Toolbar(params Control[] controls)
        {
            var p = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new System.Windows.Forms.Padding(8, 7, 8, 0),
                WrapContents = false,
                BackColor = Color.Transparent
            };
            foreach (var c in controls)
            {
                c.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
                p.Controls.Add(c);
            }
            return p;
        }

        /// <summary>Etiketi üstte duran düzen öğesi ekler (WPF'teki LayoutItem LabelPosition="Top").</summary>
        public static LayoutControlItem AddField(LayoutControlGroup group, string label, Control control, int height = 0)
        {
            var item = group.AddItem(label, control);
            item.TextLocation = Locations.Top;
            if (height > 0) FixHeight(item, height);
            return item;
        }

        /// <summary>Etiketsiz düzen öğesi ekler.</summary>
        public static LayoutControlItem AddControl(LayoutControlGroup group, Control control, int height = 0)
        {
            var item = group.AddItem(string.Empty, control);
            item.TextVisible = false;
            if (height > 0) FixHeight(item, height);
            return item;
        }

        public static void FixHeight(LayoutControlItem item, int height)
        {
            item.SizeConstraintsType = SizeConstraintsType.Custom;
            item.MinSize = new Size(1, height);
            item.MaxSize = new Size(0, height);
        }

        public static void AddSpace(LayoutControlGroup group, int height)
        {
            var space = new EmptySpaceItem
            {
                SizeConstraintsType = SizeConstraintsType.Custom,
                MinSize = new Size(1, height),
                MaxSize = new Size(0, height)
            };
            group.AddItem(space);
        }

        public static GridColumn AddColumn(GridView view, string field, string caption, int width = 0, bool readOnly = false, string format = null)
        {
            var col = view.Columns.AddVisible(field, caption);
            if (width > 0) col.Width = width;
            if (readOnly)
            {
                col.OptionsColumn.AllowEdit = false;
                col.OptionsColumn.ReadOnly = true;
            }
            if (format != null)
            {
                col.DisplayFormat.FormatType = FormatType.DateTime;
                col.DisplayFormat.FormatString = format;
            }
            return col;
        }

        /// <summary>Salt okunur, satır seçimli liste görünümü ayarları.</summary>
        public static void ReadOnlyList(GridView view)
        {
            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
            view.OptionsView.ShowIndicator = false;
            StyleGrid(view);
        }

        /// <summary>
        /// Tüm tablolar için ortak görünüm: daha yüksek satırlar, belirgin başlık, zebra satırlar,
        /// "Durum" kolonunda renkli kalın yazı ve boş listede "Kayıt bulunamadı" mesajı.
        /// </summary>
        public static void StyleGrid(GridView view)
        {
            view.RowHeight = 30;
            view.ColumnPanelRowHeight = 34;
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.75f);
            view.Appearance.HeaderPanel.ForeColor = TextMuted;
            view.Appearance.HeaderPanel.Options.UseFont = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);
            view.Appearance.EvenRow.Options.UseBackColor = true;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;

            view.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder; // kartın içinde çerçevesiz

            // "Durum" hücresi renkli hap (rozet) olarak çizilir
            view.CustomDrawCell += (s, e) =>
            {
                if ((e.Column.FieldName != "Durum" && e.Column.FieldName != "Seviye") || e.CellValue is not string durum || string.IsNullOrEmpty(durum)) return;
                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                using var font = new Font("Segoe UI Semibold", 8.75f);
                var size = e.Cache.CalcTextSize(durum, font);
                int w = (int)size.Width + 18, h = Math.Min(22, e.Bounds.Height - 6);
                var pill = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - h) / 2, w, h);
                var g = e.Cache.Graphics;
                var old = g.SmoothingMode;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = CardPanel.RoundedRect(pill, h / 2))
                using (var fill = new SolidBrush(StatusTint(durum)))
                    g.FillPath(fill, path);
                g.SmoothingMode = old;
                using var brush = new SolidBrush(StatusColor(durum));
                e.Cache.DrawString(durum, font, brush, pill, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                e.Handled = true;
            };

            view.CustomDrawEmptyForeground += (s, e) =>
            {
                if (view.RowCount > 0) return;
                using var font = new Font("Segoe UI", 10.5f);
                e.Cache.DrawString("Kayıt bulunamadı", font, new SolidBrush(TextMuted), e.Bounds,
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            };
        }

        /// <summary>İçeriği başlıklı beyaz kart içine koyar (sağ üstte isteğe bağlı açıklama).</summary>
        public static CardPanel Group(string caption, Control content, string subtitle = null)
        {
            var card = new CardPanel(caption, subtitle) { Dock = DockStyle.Fill };
            content.Dock = DockStyle.Fill;
            card.Controls.Add(content);
            return card;
        }
    }
}
