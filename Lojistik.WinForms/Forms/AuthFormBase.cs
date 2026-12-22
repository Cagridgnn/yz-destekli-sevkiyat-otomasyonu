using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using Lojistik.WinForms.Services;

namespace Lojistik.WinForms.Forms
{
    /// <summary>
    /// Giriş ve kayıt ekranlarının ortak tabanı: ortada beyaz kart, logo, başlık ve
    /// "kullanıcı adı / şifre / rol" alanları. Alt sınıf yalnızca butonları ve bağlamaları ekler.
    /// </summary>
    public abstract class AuthFormBase : XtraForm
    {
        protected readonly TextEdit TxtUser = new();
        protected readonly TextEdit TxtPassword = new();
        protected readonly ComboBoxEdit CmbRole = new();
        protected readonly LayoutControl FormLayout = new();

        protected AuthFormBase(string title, string subtitle, string userHint, string passwordHint)
        {
            Text = title;
            Icon = AppImages.AppIcon;
            ClientSize = new Size(500, 660);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Appearance.BackColor = Ui.PageBack;
            Appearance.Options.UseBackColor = true;

            var card = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder
            };
            card.Appearance.BackColor = Color.White;
            card.Appearance.Options.UseBackColor = true;
            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40), BackColor = Ui.PageBack };
            host.Controls.Add(card);

            FormLayout.Dock = DockStyle.Fill;
            FormLayout.Root.GroupBordersVisible = false;
            FormLayout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(30, 30, 20, 20);
            FormLayout.BackColor = Color.White;
            card.Controls.Add(FormLayout);

            var logo = new PictureEdit { Image = AppImages.LoginLogo };
            logo.Properties.SizeMode = PictureSizeMode.Zoom;
            logo.Properties.ShowMenu = false;
            logo.Properties.BorderStyle = BorderStyles.NoBorder;
            logo.Properties.Appearance.BackColor = Color.White;
            var lblTitle = Ui.Label("Lojistik-AI", 18, FontStyle.Bold);
            lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            var lblSub = Ui.Label(subtitle, 10.5f, color: Color.Gray);
            lblSub.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            TxtUser.Properties.NullValuePrompt = userHint;
            TxtPassword.Properties.NullValuePrompt = passwordHint;
            TxtPassword.Properties.UseSystemPasswordChar = true;
            CmbRole.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            Ui.AddControl(FormLayout.Root, logo, 80);
            Ui.AddControl(FormLayout.Root, lblTitle, 40);
            Ui.AddControl(FormLayout.Root, lblSub, 24);
            Ui.AddSpace(FormLayout.Root, 10);
            Ui.AddField(FormLayout.Root, "Kullanıcı Adı", TxtUser);
            Ui.AddSpace(FormLayout.Root, 8);
            Ui.AddField(FormLayout.Root, "Şifre", TxtPassword);
            Ui.AddSpace(FormLayout.Root, 8);
            Ui.AddField(FormLayout.Root, "Rol", CmbRole);
            Ui.AddSpace(FormLayout.Root, 20);

            Controls.Add(host);
        }

        /// <summary>Kartın altına ortalanmış bir bağlantı ekler (ör. "Kayıt Olun").</summary>
        protected HyperlinkLabelControl AddLink(string html, Color? color = null)
        {
            var link = new HyperlinkLabelControl { Text = html, AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.None, ShowToolTips = false };
            link.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            if (color.HasValue) link.Appearance.ForeColor = color.Value;
            Ui.AddControl(FormLayout.Root, link, 24);
            return link;
        }

        /// <summary>Metin kutusuna ViewModel özelliğini iki yönlü bağlar.</summary>
        protected static void Bind(Control control, string property, object source, string member) =>
            control.DataBindings.Add(property, source, member, true, DataSourceUpdateMode.OnPropertyChanged);
    }
}
