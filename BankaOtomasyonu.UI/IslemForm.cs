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
    private readonly TextEdit txtAliciIban = new();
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
        var sagPanel = new PanelControl { Dock = DockStyle.Right, Width = 400 };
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
        rdTur.EditValue = IslemTuru.ParaYatirma;
        rdTur.SelectedIndexChanged += (s, e) => txtAliciIban.Enabled = rdTur.EditValue is IslemTuru.Havale;

        spnTutar.Properties.MinValue = 0;
        spnTutar.Properties.MaxValue = 10_000_000;
        spnTutar.Properties.Increment = 100;
        spnTutar.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        spnTutar.Properties.DisplayFormat.FormatString = "N2";

        txtAliciIban.Enabled = false;
        txtAliciIban.Properties.MaxLength = 26;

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
        layout.Root.AddItem("Alıcı IBAN", txtAliciIban);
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
                    string aliciIban = txtAliciIban.Text.Replace(" ", "").Trim().ToUpper();
                    if (aliciIban.Length == 0)
                        throw new ArgumentException("Alıcı IBAN boş bırakılamaz.");

                    _islemServisi.HavaleYap(hesapId, aliciIban, tutar, Oturum.PersonelId, aciklama);
                    break;
            }

            XtraMessageBox.Show("İşlem başarıyla tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            spnTutar.Value = 0;
            txtAliciIban.Text = "";
            txtAciklama.Text = "";
            Yenile();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}