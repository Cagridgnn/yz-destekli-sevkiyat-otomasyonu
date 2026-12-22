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
        }

        public static GroupControl Group(string caption, Control content)
        {
            var g = new GroupControl { Text = caption, Dock = DockStyle.Fill };
            content.Dock = DockStyle.Fill;
            g.Controls.Add(content);
            return g;
        }
    }
}
