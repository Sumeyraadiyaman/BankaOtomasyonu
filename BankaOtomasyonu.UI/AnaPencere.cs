using System.IO;
using BankaOtomasyonu.BLL;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;

namespace BankaOtomasyonu.UI;

public class AnaPencere : KernelForm
{
    private static readonly string AssetsYolu = Path.Combine(AppContext.BaseDirectory, "Assets");
    private static readonly Color Lacivert = Color.FromArgb(0x04, 0x2C, 0x53);
    private static readonly Color Yesil = Color.FromArgb(0x1D, 0x9E, 0x75);

    private readonly AccordionControl _menu = new();
    private readonly PanelControl _icerik = new();
    private readonly LabelControl _sayfaBasligi = new();
    private AccordionControlElement? _anaSayfaOgesi;

    public AnaPencere()
    {
        Text = "Kernel Bank";
        Size = new Size(1400, 850);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        EkraniOlustur();
        MenuyuOlustur();
        Shown += (s, e) => AnaSayfayiGoster();
    }

    // ---------- Yardımcı: Assets\Ikonlar klasöründen SVG ikon yükler ----------
    private static SvgImage? Ikon(string ad)
    {
        string yol = Path.Combine(AssetsYolu, "Ikonlar", ad + ".svg");
        return File.Exists(yol) ? SvgImage.FromFile(yol) : null;
    }

    // ---------- Ekranın iskeleti ----------
    private void EkraniOlustur()
    {
        // Sol panel: logo + menü + kullanıcı bilgisi
        var solPanel = new PanelControl { Dock = DockStyle.Left, Width = 260, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

        var lblLogo = new LabelControl
        {
            Text = "Kernel Bank",
            Dock = DockStyle.Top,
            Height = 64,
            AutoSizeMode = LabelAutoSizeMode.None,
            Padding = new Padding(18, 12, 0, 0)
        };
        lblLogo.Appearance.Font = new Font("Segoe UI Semibold", 16);
        lblLogo.Appearance.ForeColor = Lacivert;
        lblLogo.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        string logoYolu = Path.Combine(AssetsYolu, "kernel-logo.svg");
        if (File.Exists(logoYolu))
        {
            lblLogo.ImageOptions.SvgImage = SvgImage.FromFile(logoYolu);
            lblLogo.ImageOptions.SvgImageSize = new Size(40, 40);
            lblLogo.ImageAlignToText = ImageAlignToText.LeftCenter;
        }

        var lblSlogan = new LabelControl
        {
            Text = "Çekirdekten güvenli.",
            Dock = DockStyle.Top,
            Height = 30,
            AutoSizeMode = LabelAutoSizeMode.None,
            Padding = new Padding(70, 0, 0, 8)
        };
        lblSlogan.Appearance.ForeColor = Yesil;

        _menu.Dock = DockStyle.Fill;
        _menu.AllowItemSelection = true;
        _menu.ElementClick += MenuTiklandi;

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 72, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var personel = Oturum.AktifPersonel;
        var lblKullanici = new LabelControl
        {
            Text = personel == null ? "" : $"{personel.AdSoyad}\n{(Oturum.YoneticiMi ? "Yönetici" : "Gişe Görevlisi")} · {personel.Sube.SubeAdi}",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Padding = new Padding(18, 0, 0, 0)
        };
        lblKullanici.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        var btnCikis = new SimpleButton { Dock = DockStyle.Right, Width = 52, ToolTip = "Çıkış yap" };
        btnCikis.ImageOptions.SvgImage = Ikon("sign_out");
        btnCikis.ImageOptions.SvgImageSize = new Size(22, 22);
        btnCikis.Click += (s, e) => CikisYap();

        altPanel.Controls.Add(lblKullanici);
        altPanel.Controls.Add(btnCikis);

        solPanel.Controls.Add(_menu);
        solPanel.Controls.Add(altPanel);
        solPanel.Controls.Add(lblSlogan);
        solPanel.Controls.Add(lblLogo);

        // Sağ: sayfa başlığı + içerik alanı
        _sayfaBasligi.Dock = DockStyle.Top;
        _sayfaBasligi.Height = 60;
        _sayfaBasligi.AutoSizeMode = LabelAutoSizeMode.None;
        _sayfaBasligi.Padding = new Padding(24, 0, 0, 0);
        _sayfaBasligi.Appearance.Font = new Font("Segoe UI Semibold", 18);
        _sayfaBasligi.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        _icerik.Dock = DockStyle.Fill;
        _icerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _icerik.Padding = new Padding(16, 0, 16, 16);

        Controls.Add(_icerik);
        Controls.Add(_sayfaBasligi);
        Controls.Add(solPanel);
    }

    // ---------- Menü ----------
    private void MenuyuOlustur()
    {
        _menu.BeginUpdate();

        var grpBankacilik = new AccordionControlElement { Style = ElementStyle.Group, Text = "Bankacılık", Expanded = true };
        _anaSayfaOgesi = MenuOgesi("Ana Sayfa", "home", "anasayfa");
        grpBankacilik.Elements.Add(_anaSayfaOgesi);
        grpBankacilik.Elements.Add(MenuOgesi("Müşteriler", "people", "musteriler"));
        grpBankacilik.Elements.Add(MenuOgesi("Hesaplar", "wallet", "hesaplar"));
        grpBankacilik.Elements.Add(MenuOgesi("İşlemler", "arrow_swap", "islemler"));
        grpBankacilik.Elements.Add(MenuOgesi("Yapay Zeka Analizi", "sparkle", "analiz"));
        _menu.Elements.Add(grpBankacilik);

        if (Oturum.YoneticiMi)
        {
            var grpYonetim = new AccordionControlElement { Style = ElementStyle.Group, Text = "Yönetim", Expanded = true };
            grpYonetim.Elements.Add(MenuOgesi("Şubeler", "building_bank", "subeler"));
            grpYonetim.Elements.Add(MenuOgesi("Personeller", "people_team", "personeller"));
            _menu.Elements.Add(grpYonetim);
        }

        _menu.EndUpdate();
    }

    private static AccordionControlElement MenuOgesi(string metin, string ikon, string anahtar)
    {
        var oge = new AccordionControlElement { Style = ElementStyle.Item, Text = metin, Tag = anahtar };
        oge.ImageOptions.SvgImage = Ikon(ikon);
        oge.ImageOptions.SvgImageSize = new Size(22, 22);
        return oge;
    }

    private void MenuTiklandi(object? sender, ElementClickEventArgs e)
    {
        if (e.Element.Style != ElementStyle.Item)
            return;

        switch (e.Element.Tag as string)
        {
            case "anasayfa": AnaSayfayiGoster(); break;
            case "musteriler": EkraniAc("Müşteriler", new MusteriForm()); break;
            case "hesaplar": EkraniAc("Hesaplar", new HesapForm()); break;
            case "islemler": EkraniAc("İşlemler", new IslemForm()); break;
            case "analiz": EkraniAc("Yapay Zeka ile Müşteri Analizi", new AnalizForm()); break;
            case "subeler": EkraniAc("Şubeler", new SubeForm()); break;
            case "personeller": EkraniAc("Personeller", new PersonelForm()); break;
        }
    }

    // ---------- İçerik alanı ----------
    private void IcerigiTemizle()
    {
        foreach (Control c in _icerik.Controls.Cast<Control>().ToList())
            c.Dispose();
    }

    private void EkraniAc(string baslik, Form ekran)
    {
        IcerigiTemizle();

        ekran.TopLevel = false;
        ekran.FormBorderStyle = FormBorderStyle.None;
        ekran.Dock = DockStyle.Fill;

        _icerik.Controls.Add(ekran);
        ekran.Show();
        _sayfaBasligi.Text = baslik;
    }

    private void AnaSayfayiGoster()
    {
        IcerigiTemizle();

        var hosgeldin = new LabelControl
        {
            Text = $"Hoş geldiniz, {Oturum.AktifPersonel?.Ad}",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        hosgeldin.Appearance.Font = new Font("Segoe UI Light", 26);
        hosgeldin.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        hosgeldin.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        _icerik.Controls.Add(hosgeldin);
        _sayfaBasligi.Text = "Ana Sayfa";
        _menu.SelectedElement = _anaSayfaOgesi;
    }

    private void CikisYap()
    {
        var cevap = XtraMessageBox.Show("Oturumu kapatmak istiyor musunuz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.Yes)
            Application.Restart();
    }
}