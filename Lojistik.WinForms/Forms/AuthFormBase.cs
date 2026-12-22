using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using Lojistik.WinForms.Services;

namespace Lojistik.WinForms.Forms
{
    /// <summary>
    /// Giriş ve kayıt ekranlarının ortak tabanı: solda marka paneli, sağda başlık ve
    /// "kullanıcı adı / şifre / rol" alanları. Alt sınıf yalnızca butonları ve bağlamaları ekler.
    /// </summary>
    public abstract class AuthFormBase : XtraForm
    {
        private const int FieldHeight = 36;

        protected readonly TextEdit TxtUser = new();
        protected readonly TextEdit TxtPassword = new();
        protected readonly ComboBoxEdit CmbRole = new();
        protected readonly LayoutControl FormLayout = new();

        protected AuthFormBase(string title, string subtitle, string userHint, string passwordHint, string heading)
        {
            Text = title;
            Icon = AppImages.AppIcon;
            ClientSize = new Size(900, 580);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            // Sağ: form alanları (beyaz, ortada dar bir sütun)
            var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(70, 48, 70, 24) };
            FormLayout.Dock = DockStyle.Fill;
            FormLayout.BackColor = Color.White;
            FormLayout.Root.GroupBordersVisible = false;
            FormLayout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0);
            FormLayout.Appearance.ControlFocused.BorderColor = Ui.Primary;
            FormLayout.Appearance.ControlFocused.Options.UseBorderColor = true;
            right.Controls.Add(FormLayout);

            var lblHeading = Ui.Label(heading, 20f, FontStyle.Bold, Color.FromArgb(15, 23, 42));
            var lblSub = Ui.Label(subtitle, 10.5f, color: Ui.TextMuted);

            foreach (var edit in new BaseEdit[] { TxtUser, TxtPassword, CmbRole })
            {
                edit.Properties.AutoHeight = false;
                edit.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
                edit.Properties.Appearance.Options.UseFont = true;
            }
            TxtUser.Properties.NullValuePrompt = userHint;
            TxtPassword.Properties.NullValuePrompt = passwordHint;
            TxtPassword.Properties.UseSystemPasswordChar = true;
            CmbRole.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            CmbRole.Properties.NullValuePrompt = "Rolünüzü seçin";

            Ui.AddControl(FormLayout.Root, lblHeading, 40);
            Ui.AddControl(FormLayout.Root, lblSub, 26);
            Ui.AddSpace(FormLayout.Root, 22);
            AddLabeledField("Kullanıcı Adı", TxtUser);
            AddLabeledField("Şifre", TxtPassword);
            AddLabeledField("Rol", CmbRole);
            Ui.AddSpace(FormLayout.Root, 10);

            // Sol: marka paneli
            var brand = new BrandPanel { Dock = DockStyle.Left, Width = 360 };

            Controls.Add(right);
            Controls.Add(brand);
        }

        private void AddLabeledField(string label, Control control)
        {
            var item = Ui.AddField(FormLayout.Root, label, control);
            item.AppearanceItemCaption.Font = new Font("Segoe UI Semibold", 9.75f);
            item.AppearanceItemCaption.ForeColor = Color.FromArgb(51, 65, 85);
            item.AppearanceItemCaption.Options.UseFont = true;
            item.AppearanceItemCaption.Options.UseForeColor = true;
            item.SizeConstraintsType = SizeConstraintsType.Custom;
            item.MinSize = new Size(1, FieldHeight + 24);
            item.MaxSize = new Size(0, FieldHeight + 24);
            Ui.AddSpace(FormLayout.Root, 10);
        }

        /// <summary>Alanların altına ortalanmış bir bağlantı ekler (ör. "Kayıt Olun").</summary>
        protected HyperlinkLabelControl AddLink(string html, Color? color = null)
        {
            var link = new HyperlinkLabelControl { Text = html, AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.None, ShowToolTips = false };
            link.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            link.Appearance.Font = new Font("Segoe UI", 10f);
            link.Appearance.Options.UseFont = true;
            link.Appearance.LinkColor = Ui.Primary;
            link.Appearance.Options.UseLinkColor = true;
            if (color.HasValue) link.Appearance.ForeColor = color.Value;
            Ui.AddControl(FormLayout.Root, link, 26);
            return link;
        }

        /// <summary>Metin kutusuna ViewModel özelliğini iki yönlü bağlar.</summary>
        protected static void Bind(Control control, string property, object source, string member) =>
            control.DataBindings.Add(property, source, member, true, DataSourceUpdateMode.OnPropertyChanged);
    }

    /// <summary>Giriş/kayıt ekranının sol paneli: mavi geçişli zemin, ikon, ad, slogan ve özellikler.</summary>
    internal class BrandPanel : Control
    {
        private static readonly string[] Ozellikler =
        {
            "Sevkiyat planlama ve harita",
            "Kanban ile canlı durum takibi",
            "Gemini ile yapay zeka risk analizi"
        };

        private readonly Image _icon = Ui.WhiteIcon("svgimages/outlook inspired/shipment.svg", 44);
        private readonly Image _check = Ui.WhiteIcon("svgimages/icon builder/actions_checkcircled.svg", 18);

        public BrandPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var bg = new LinearGradientBrush(ClientRectangle, Color.FromArgb(37, 99, 235), Color.FromArgb(30, 58, 138), 60f))
                g.FillRectangle(bg, ClientRectangle);

            // Hafif dekoratif daireler
            using (var c = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
            {
                g.FillEllipse(c, Width - 170, -90, 280, 280);
                g.FillEllipse(c, -120, Height - 190, 300, 300);
            }

            int x = 44;
            // İkon: yarı saydam yuvarlak kare içinde beyaz kamyon
            var box = new Rectangle(x, 70, 76, 76);
            using (var path = Rounded(box, 18))
            using (var b = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                g.FillPath(b, path);
            if (_icon != null) g.DrawImage(_icon, box.X + (box.Width - _icon.Width) / 2, box.Y + (box.Height - _icon.Height) / 2);

            using var white = new SolidBrush(Color.White);
            using var soft = new SolidBrush(Color.FromArgb(215, 226, 255));
            using var titleFont = new Font("Segoe UI", 26f, FontStyle.Bold);
            using var sloganFont = new Font("Segoe UI", 11.5f);
            using var itemFont = new Font("Segoe UI", 10.5f);
            using var footFont = new Font("Segoe UI", 9f);

            g.DrawString("Lojistik-AI", titleFont, white, x - 4, 166);
            g.DrawString("Yapay zeka destekli sevkiyat\nve filo yönetimi", sloganFont, soft, x - 2, 228);

            int y = 308;
            foreach (var o in Ozellikler)
            {
                if (_check != null) g.DrawImage(_check, x, y + 2);
                g.DrawString(o, itemFont, white, x + 28, y);
                y += 36;
            }

            g.DrawString("Fırat Üniversitesi · YMH219", footFont, soft, x - 2, Height - 44);
        }

        private static GraphicsPath Rounded(Rectangle r, int radius)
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

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _icon?.Dispose(); _check?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
