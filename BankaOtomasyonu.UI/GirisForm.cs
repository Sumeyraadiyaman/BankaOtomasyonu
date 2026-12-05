using System.IO;
using BankaOtomasyonu.BLL;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraEditors.Controls;

namespace BankaOtomasyonu.UI;

public partial class GirisForm : KernelForm
{
    private const int MaksimumDeneme = 3;

    private static readonly Color MarkaZemin = Color.FromArgb(0x0C, 0x44, 0x7C);
    private static readonly Color Yesil = Color.FromArgb(0x1D, 0x9E, 0x75);
    private static readonly Color AcikYesil = Color.FromArgb(0x5D, 0xCA, 0xA5);
    private static readonly Color AcikMavi = Color.FromArgb(0xB5, 0xD4, 0xF4);

    private readonly PersonelServisi _servis = new();
    private readonly LabelControl lblBaslik = new();
    private readonly LabelControl lblAciklama = new();
    private readonly TextEdit txtKullanici = new();
    private readonly ButtonEdit txtSifre = new();
    private readonly SimpleButton btnGiris = new();
    private int _hataliDeneme = 0;

    public GirisForm()
    {
        InitializeComponent();
        EkraniOlustur();
    }

    private void EkraniOlustur()
    {
        Text = "Kernel Bank - Personel Girişi";
        ClientSize = new Size(820, 460);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        // ---------- Sol: marka paneli ----------
        var solPanel = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = MarkaZemin };

        var lblMarka = new LabelControl
        {
            Text = "Kernel Bank",
            Dock = DockStyle.Top,
            Height = 280,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblMarka.Appearance.Font = new Font("Segoe UI Semibold", 26);
        lblMarka.Appearance.ForeColor = Color.White;
        lblMarka.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        lblMarka.Appearance.TextOptions.VAlignment = VertAlignment.Bottom;

        string logoYolu = Path.Combine(AppContext.BaseDirectory, "Assets", "kernel-logo.svg");
        if (File.Exists(logoYolu))
        {
            lblMarka.ImageOptions.SvgImage = SvgImage.FromFile(logoYolu);
            lblMarka.ImageOptions.SvgImageSize = new Size(120, 120);
            lblMarka.ImageAlignToText = ImageAlignToText.TopCenter;
        }

        var lblSlogan = new LabelControl
        {
            Text = "Çekirdekten güvenli.",
            Dock = DockStyle.Top,
            Height = 44,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblSlogan.Appearance.Font = new Font("Segoe UI", 13);
        lblSlogan.Appearance.ForeColor = AcikYesil;
        lblSlogan.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

        var lblSurum = new LabelControl
        {
            Text = "Şube Otomasyon Sistemi  ·  v1.0",
            Dock = DockStyle.Bottom,
            Height = 40,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblSurum.Appearance.Font = new Font("Segoe UI", 9);
        lblSurum.Appearance.ForeColor = AcikMavi;
        lblSurum.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

        solPanel.Controls.Add(lblSurum);
        solPanel.Controls.Add(lblSlogan);
        solPanel.Controls.Add(lblMarka);

        // ---------- Sağ: giriş alanı ----------
        var sagPanel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            Padding = new Padding(40, 50, 40, 30)
        };

        lblBaslik.Text = "Hoş geldiniz";
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 20);

        lblAciklama.Text = "Devam etmek için personel bilgilerinizle giriş yapın.";
        lblAciklama.Appearance.ForeColor = Color.Gray;
        lblAciklama.AutoSizeMode = LabelAutoSizeMode.Vertical;

        txtKullanici.Properties.NullValuePrompt = "Kullanıcı adınız";
        txtSifre.Properties.UseSystemPasswordChar = true;
        txtSifre.Properties.NullValuePrompt = "Şifreniz";
        SvgImage? gozAcik = Ikon("eye");
        SvgImage? gozKapali = Ikon("eye_off");

        txtSifre.Properties.Buttons.Clear();
        var gozButonu = new EditorButton(ButtonPredefines.Glyph) { ToolTip = "Şifreyi göster" };
        gozButonu.ImageOptions.SvgImage = gozAcik;
        gozButonu.ImageOptions.SvgImageSize = new Size(18, 18);
        txtSifre.Properties.Buttons.Add(gozButonu);

        txtSifre.ButtonClick += (s, e) =>
        {
            bool simdiGizli = txtSifre.Properties.UseSystemPasswordChar;
            txtSifre.Properties.UseSystemPasswordChar = !simdiGizli;
            e.Button.ImageOptions.SvgImage = simdiGizli ? gozKapali : gozAcik;
            e.Button.ToolTip = simdiGizli ? "Şifreyi gizle" : "Şifreyi göster";
        };

        btnGiris.Text = "Giriş Yap";
        btnGiris.Appearance.BackColor = Yesil;
        btnGiris.Appearance.ForeColor = Color.White;
        btnGiris.Appearance.Font = new Font("Segoe UI Semibold", 11);
        btnGiris.Click += (s, e) => GirisYap();
        AcceptButton = btnGiris;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.BeginUpdate();
        layout.Root.AddItem("", lblBaslik).TextVisible = false;
        layout.Root.AddItem("", lblAciklama).TextVisible = false;

        var itemKullanici = layout.Root.AddItem("Kullanıcı adı", txtKullanici);
        itemKullanici.TextLocation = Locations.Top;

        var itemSifre = layout.Root.AddItem("Şifre", txtSifre);
        itemSifre.TextLocation = Locations.Top;

        layout.Root.AddItem("", btnGiris).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());
        layout.EndUpdate();

        sagPanel.Controls.Add(layout);

        Controls.Add(sagPanel);
        Controls.Add(solPanel);

        Shown += (s, e) => txtKullanici.Focus();
    }

    private void GirisYap()
    {
        try
        {
            _servis.GirisYap(txtKullanici.Text, txtSifre.Text);
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex)
        {
            // Boş alan: deneme hakkından düşülmez
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            _hataliDeneme++;
            txtSifre.Text = "";
            int kalanHak = MaksimumDeneme - _hataliDeneme;

            if (kalanHak <= 0)
            {
                XtraMessageBox.Show("Çok fazla hatalı deneme yapıldı. Uygulama kapatılıyor.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                return;
            }

            XtraMessageBox.Show($"{ex.Message}\nKalan deneme hakkı: {kalanHak}", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSifre.Focus();
        }
    }
    private static SvgImage? Ikon(string ad)
    {
        string yol = Path.Combine(AppContext.BaseDirectory, "Assets", "Ikonlar", ad + ".svg");
        return File.Exists(yol) ? SvgImage.FromFile(yol) : null;
    }
}