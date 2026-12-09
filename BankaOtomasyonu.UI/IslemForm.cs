using BankaOtomasyonu.BLL;
using BankaOtomasyonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;

namespace BankaOtomasyonu.UI;

public partial class IslemForm : KernelForm
{
    private readonly IslemServisi _islemServisi = new();
    private readonly HesapServisi _hesapServisi = new();

    private readonly GridControl grid = new();
    private readonly GridView gridView;
    private readonly LookUpEdit lkpHesap = new();
    private readonly LabelControl lblBakiye = new();
    private readonly RadioGroup rdTur = new();
    private readonly SpinEdit spnTutar = new();
    private readonly LookUpEdit lkpAlici = new();
    private readonly TextEdit txtEftIban = new();
    private readonly TextEdit txtEftAd = new();
    private readonly TextEdit txtAciklama = new();
    private readonly SimpleButton btnIslemYap = new();
    private readonly SimpleButton btnExcel = new();
    private readonly SimpleButton btnPdf = new();

    public IslemForm()
    {
        InitializeComponent();
        gridView = new GridView(grid);
        EkraniOlustur();
        Yenile();
    }

    // ---------- Ekranın görünümü ----------
    private void EkraniOlustur()
    {
        Text = "İşlemler";
        Size = new Size(1300, 650);
        StartPosition = FormStartPosition.CenterParent;

        // Sol: işlem geçmişi
        grid.MainView = gridView;
        grid.ViewCollection.Add(gridView);
        grid.Dock = DockStyle.Fill;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowAutoFilterRow = true;
        Gorunum.TabloAyarla(gridView);

        // Sağ: yeni işlem paneli
        var sagPanel = new PanelControl { Dock = DockStyle.Right, Width = 460 };
        var layout = new LayoutControl { Dock = DockStyle.Fill };
        sagPanel.Controls.Add(layout);

        lkpHesap.Properties.NullText = "Hesap seçin";
        lkpHesap.Properties.Columns.Add(new LookUpColumnInfo("Musteri", "Müşteri"));
        lkpHesap.Properties.Columns.Add(new LookUpColumnInfo("Iban", "IBAN"));
        lkpHesap.Properties.Columns.Add(new LookUpColumnInfo("HesapTuru", "Tür"));
        lkpHesap.Properties.Columns.Add(new LookUpColumnInfo("ParaBirimi", "Birim"));
        lkpHesap.Properties.DisplayMember = "Iban";
        lkpHesap.Properties.ValueMember = "Id";
        lkpHesap.Properties.PopupWidth = 650;
        lkpHesap.EditValueChanged += (s, e) => BakiyeyiGoster();

        rdTur.Properties.Items.Add(new RadioGroupItem(IslemTuru.ParaYatirma, "Para Yatırma"));
        rdTur.Properties.Items.Add(new RadioGroupItem(IslemTuru.ParaCekme, "Para Çekme"));
        rdTur.Properties.Items.Add(new RadioGroupItem(IslemTuru.Havale, "Havale"));
        rdTur.Properties.Items.Add(new RadioGroupItem(IslemTuru.Eft, "EFT"));
        rdTur.Properties.Columns = 2;
        rdTur.EditValue = IslemTuru.ParaYatirma;
        rdTur.SelectedIndexChanged += (s, e) => TurAlanlariniAyarla();

        spnTutar.Properties.MinValue = 0;
        spnTutar.Properties.MaxValue = 10_000_000;
        spnTutar.Properties.Increment = 100;
        spnTutar.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        spnTutar.Properties.DisplayFormat.FormatString = "N2";

        lkpAlici.Properties.NullText = "Alıcı hesap seçin";
        lkpAlici.Properties.Columns.Add(new LookUpColumnInfo("Musteri", "Müşteri"));
        lkpAlici.Properties.Columns.Add(new LookUpColumnInfo("Iban", "IBAN"));
        lkpAlici.Properties.Columns.Add(new LookUpColumnInfo("ParaBirimi", "Birim"));
        lkpAlici.Properties.DisplayMember = "Iban";
        lkpAlici.Properties.ValueMember = "Iban";
        lkpAlici.Properties.PopupWidth = 650;
        lkpAlici.Properties.TextEditStyle = TextEditStyles.Standard;
        lkpAlici.Properties.SearchMode = SearchMode.AutoFilter;
        lkpAlici.Properties.AutoSearchColumnIndex = 0;

        txtEftIban.Properties.MaxLength = 32;
        txtEftIban.Properties.NullValuePrompt = "TR00 0000 0000 0000 0000 0000 00";
        txtEftIban.Properties.NullValuePromptShowForEmptyValue = true;
        txtEftAd.Properties.MaxLength = 100;
        TurAlanlariniAyarla();

        lblBakiye.Text = "-";
        btnIslemYap.Text = "İşlemi Yap";
        Gorunum.BirincilButon(btnIslemYap);
        btnExcel.Text = "Excel'e Aktar";
        btnPdf.Text = "PDF'e Aktar";
        btnExcel.Click += (s, e) => Gorunum.DisariAktar(gridView, "Islemler", "İşlem Dökümü", pdf: false);
        btnPdf.Click += (s, e) => Gorunum.DisariAktar(gridView, "Islemler", "İşlem Dökümü", pdf: true);

        layout.BeginUpdate();
        layout.Root.AddItem("Hesap", lkpHesap);
        layout.Root.AddItem("Güncel Bakiye", lblBakiye);
        layout.Root.AddItem("İşlem Türü", rdTur);
        layout.Root.AddItem("Tutar", spnTutar);
        layout.Root.AddItem("Alıcı Hesap", lkpAlici);
        layout.Root.AddItem("EFT Alıcı IBAN", txtEftIban);
        layout.Root.AddItem("EFT Alıcı Ad Soyad", txtEftAd);
        layout.Root.AddItem("Açıklama", txtAciklama);
        layout.Root.AddItem("", btnIslemYap).TextVisible = false;
        layout.Root.AddItem("", btnExcel).TextVisible = false;
        layout.Root.AddItem("", btnPdf).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());
        layout.EndUpdate();

        Controls.Add(grid);
        Controls.Add(sagPanel);

        btnIslemYap.Click += (s, e) => IslemYap();
    }

    // ---------- Listeleri yenile ----------
    private void Yenile()
    {
        object? seciliHesap = lkpHesap.EditValue;
        lkpHesap.Properties.DataSource = _hesapServisi.TumunuGetir().Where(h => h.AktifMi).ToList();
        lkpHesap.EditValue = seciliHesap;
        lkpAlici.Properties.DataSource = lkpHesap.Properties.DataSource;
        BakiyeyiGoster();

        grid.DataSource = _islemServisi.IslemleriGetir();

        BaslikVer("Tur", "İşlem");
        BaslikVer("ParaBirimi", "Birim");
        BaslikVer("KarsiHesap", "Karşı Hesap");
        BaslikVer("Aciklama", "Açıklama");

        if (gridView.Columns["Tarih"] != null)
        {
            gridView.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
            gridView.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }

        if (gridView.Columns["Tutar"] != null)
        {
            gridView.Columns["Tutar"].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns["Tutar"].DisplayFormat.FormatString = "N2";
        }

        gridView.BestFitColumns();
    }

    private void BaslikVer(string sutun, string baslik)
    {
        if (gridView.Columns[sutun] != null)
            gridView.Columns[sutun].Caption = baslik;
    }

    // ---------- Seçilen işlem türüne göre kutuları aç/kapat ----------
    private void TurAlanlariniAyarla()
    {
        lkpAlici.Enabled = rdTur.EditValue is IslemTuru.Havale;

        bool eft = rdTur.EditValue is IslemTuru.Eft;
        txtEftIban.Enabled = eft;
        txtEftAd.Enabled = eft;
    }

    private void BakiyeyiGoster()
    {
        var hesap = lkpHesap.GetSelectedDataRow() as HesapListeSatiri;
        lblBakiye.Text = hesap == null ? "-" : $"{hesap.Bakiye:N2} {hesap.ParaBirimi}";
    }

    // ---------- İşlemi yap ----------
    private void IslemYap()
    {
        try
        {
            if (lkpHesap.EditValue is not int hesapId)
                throw new ArgumentException("Lütfen bir hesap seçin.");

            decimal tutar = spnTutar.Value;
            string? aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim();

            switch ((IslemTuru)rdTur.EditValue)
            {
                case IslemTuru.ParaYatirma:
                    _islemServisi.ParaYatir(hesapId, tutar, Oturum.PersonelId, aciklama);
                    break;

                case IslemTuru.ParaCekme:
                    _islemServisi.ParaCek(hesapId, tutar, Oturum.PersonelId, aciklama);
                    break;

                case IslemTuru.Havale:
                    if (lkpAlici.EditValue is not string aliciIban)
                        throw new ArgumentException("Lütfen alıcı hesabı seçin.");

                    _islemServisi.HavaleYap(hesapId, aliciIban, tutar, Oturum.PersonelId, aciklama);
                    break;

                case IslemTuru.Eft:
                    if (tutar <= 0)
                        throw new ArgumentException("İşlem tutarı 0'dan büyük olmalıdır.");
                    var onay = XtraMessageBox.Show(
                        $"{tutar:N2} TL tutarındaki EFT için {IslemServisi.EftMasrafi:N2} TL masraf alınacaktır. Onaylıyor musunuz?",
                        "EFT Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (onay != DialogResult.Yes)
                        return;

                    _islemServisi.EftYap(hesapId, txtEftIban.Text, txtEftAd.Text, tutar, Oturum.PersonelId, aciklama);
                    break;
            }

            XtraMessageBox.Show("İşlem başarıyla tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            spnTutar.Value = 0;
            lkpAlici.EditValue = null;
            txtEftIban.Text = "";
            txtEftAd.Text = "";
            txtAciklama.Text = "";
            Yenile();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}