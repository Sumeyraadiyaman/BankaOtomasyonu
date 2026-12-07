using BankaOtomasyonu.BLL;
using BankaOtomasyonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;

namespace BankaOtomasyonu.UI;

public partial class HesapForm : KernelForm
{
    private readonly HesapServisi _servis = new();
    private int? _seciliId;

    private readonly GridControl grid = new();
    private readonly GridView gridView;
    private readonly LookUpEdit lkpMusteri = new();
    private readonly LookUpEdit lkpSube = new();
    private readonly ComboBoxEdit cmbParaBirimi = new();
    private readonly RadioGroup rdTur = new();
    private readonly SpinEdit spnFaiz = new();
    private readonly DateEdit dtVade = new();
    private readonly SimpleButton btnHesapAc = new();
    private readonly SimpleButton btnDurum = new();
    private readonly SimpleButton btnSil = new();
    private readonly SimpleButton btnExcel = new();
    private readonly SimpleButton btnPdf = new();
    private readonly LabelControl lblSecili = new();

    public HesapForm()
    {
        InitializeComponent();
        gridView = new GridView(grid);
        EkraniOlustur();
        SecimListeleriniDoldur();
        Listele();
    }

    // ---------- Ekranın görünümü ----------
    private void EkraniOlustur()
    {
        Text = "Hesaplar";
        Size = new Size(1250, 650);
        StartPosition = FormStartPosition.CenterParent;

        // Sol: hesap listesi
        grid.MainView = gridView;
        grid.ViewCollection.Add(gridView);
        grid.Dock = DockStyle.Fill;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowAutoFilterRow = true;
        gridView.FocusedRowChanged += (s, e) => SecimiAl();
        gridView.RowClick += (s, e) => SecimiAl();
        Gorunum.TabloAyarla(gridView);

        // Sağ: yeni hesap paneli
        var sagPanel = new PanelControl { Dock = DockStyle.Right, Width = 420 };
        var layout = new LayoutControl { Dock = DockStyle.Fill };
        sagPanel.Controls.Add(layout);

        lkpMusteri.Properties.NullText = "Müşteri seçin";
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Ad Soyad"));
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("TcKimlikNo", "TC Kimlik No"));
        lkpMusteri.Properties.DisplayMember = "AdSoyad";
        lkpMusteri.Properties.ValueMember = "Id";

        lkpSube.Properties.NullText = "Şube seçin";
        lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeAdi", "Şube"));
        lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeKodu", "Kod"));
        lkpSube.Properties.DisplayMember = "SubeAdi";
        lkpSube.Properties.ValueMember = "Id";

        cmbParaBirimi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbParaBirimi.Properties.Items.AddRange(Enum.GetValues<ParaBirimi>());
        cmbParaBirimi.SelectedItem = ParaBirimi.TRY;

        rdTur.Properties.Items.Add(new RadioGroupItem(false, "Vadesiz"));
        rdTur.Properties.Items.Add(new RadioGroupItem(true, "Vadeli"));
        rdTur.EditValue = false;
        rdTur.SelectedIndexChanged += (s, e) => VadeliAlanlariniAyarla();

        spnFaiz.Properties.MinValue = 0;
        spnFaiz.Properties.MaxValue = 100;
        spnFaiz.Properties.Increment = 0.5m;

        dtVade.DateTime = DateTime.Today.AddMonths(3);
        lblSecili.AutoSizeMode = LabelAutoSizeMode.Vertical;
        lblSecili.Text = "Listeden bir hesap seçin";

        btnHesapAc.Text = "Yeni Hesap Aç";
        btnDurum.Text = "Seçili Hesabı Kapat / Aç";
        btnSil.Text = "Seçili Hesabı Sil";
        Gorunum.BirincilButon(btnHesapAc);
        Gorunum.TehlikeButon(btnSil);
        btnExcel.Text = "Excel'e Aktar";
        btnPdf.Text = "PDF'e Aktar";
        btnExcel.Click += (s, e) => Gorunum.DisariAktar(gridView, "Hesaplar", "Hesap Listesi", pdf: false);
        btnPdf.Click += (s, e) => Gorunum.DisariAktar(gridView, "Hesaplar", "Hesap Listesi", pdf: true);

        layout.BeginUpdate();

        var grpYeni = layout.Root.AddGroup();
        grpYeni.Text = "Yeni Hesap Aç";
        grpYeni.AddItem("Müşteri", lkpMusteri);
        grpYeni.AddItem("Şube", lkpSube);
        grpYeni.AddItem("Para Birimi", cmbParaBirimi);
        grpYeni.AddItem("Hesap Türü", rdTur);
        grpYeni.AddItem("Faiz Oranı (%)", spnFaiz);
        grpYeni.AddItem("Vade Bitişi", dtVade);
        grpYeni.AddItem("", btnHesapAc).TextVisible = false;

        var grpSecili = layout.Root.AddGroup();
        grpSecili.Text = "Listede Seçili Hesap";
        grpSecili.AddItem("", lblSecili).TextVisible = false;
        grpSecili.AddItem("", btnDurum).TextVisible = false;
        grpSecili.AddItem("", btnSil).TextVisible = false;

        layout.Root.AddItem("", btnExcel).TextVisible = false;
        layout.Root.AddItem("", btnPdf).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());
        layout.EndUpdate();

        Controls.Add(grid);
        Controls.Add(sagPanel);

        btnHesapAc.Click += (s, e) => HesapAc();
        btnDurum.Click += (s, e) => DurumDegistir();
        btnSil.Click += (s, e) => Sil();

        VadeliAlanlariniAyarla();
    }

    private void SecimListeleriniDoldur()
    {
        lkpMusteri.Properties.DataSource = _servis.AktifMusterileriGetir();
        lkpSube.Properties.DataSource = _servis.SubeleriGetir();
    }

    private void VadeliAlanlariniAyarla()
    {
        bool vadeli = rdTur.EditValue is true;
        spnFaiz.Enabled = vadeli;
        dtVade.Enabled = vadeli;
    }

    // ---------- Listeleme ----------
    private void Listele()
    {
        grid.DataSource = _servis.TumunuGetir();

        if (gridView.Columns["Id"] != null)
            gridView.Columns["Id"].Visible = false;

        BaslikVer("Iban", "IBAN");
        BaslikVer("HesapTuru", "Tür");
        BaslikVer("Musteri", "Müşteri");
        BaslikVer("Sube", "Şube");
        BaslikVer("ParaBirimi", "Para Birimi");
        BaslikVer("FaizOrani", "Faiz (%)");
        BaslikVer("VadeBitisTarihi", "Vade Bitişi");
        BaslikVer("AktifMi", "Aktif");

        if (gridView.Columns["Bakiye"] != null)
        {
            gridView.Columns["Bakiye"].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns["Bakiye"].DisplayFormat.FormatString = "N2";
        }

        gridView.BestFitColumns();
        Gorunum.PasifleriSoluklastir(gridView);
    }

    private void BaslikVer(string sutun, string baslik)
    {
        if (gridView.Columns[sutun] != null)
            gridView.Columns[sutun].Caption = baslik;
    }

    private void SecimiAl()
    {
        var satir = gridView.GetFocusedRow() as HesapListeSatiri;
        _seciliId = satir?.Id;

        if (satir == null)
        {
            lblSecili.Text = "Listeden bir hesap seçin";
            return;
        }

        string bilgi = $"{satir.Musteri}\n"
                     + $"{satir.HesapTuru} hesap · {satir.ParaBirimi}\n"
                     + $"IBAN: {satir.Iban}\n"
                     + $"Bakiye: {satir.Bakiye:N2} {satir.ParaBirimi}\n"
                     + $"Durum: {(satir.AktifMi ? "Açık" : "Kapalı")}";

        if (satir.FaizOrani is decimal faiz)
            bilgi += $"\nFaiz: %{faiz:N2} · Vade: {satir.VadeBitisTarihi:dd.MM.yyyy}";

        lblSecili.Text = bilgi;
    }

    // ---------- Butonlar ----------
    private void HesapAc()
    {
        try
        {
            if (lkpMusteri.EditValue is not int musteriId)
                throw new ArgumentException("Lütfen bir müşteri seçin.");

            if (lkpSube.EditValue is not int subeId)
                throw new ArgumentException("Lütfen bir şube seçin.");

            var paraBirimi = (ParaBirimi)cmbParaBirimi.SelectedItem;
            bool vadeli = rdTur.EditValue is true;

            string iban = _servis.HesapAc(musteriId, subeId, paraBirimi, vadeli,
                                          spnFaiz.Value, DateOnly.FromDateTime(dtVade.DateTime));

            XtraMessageBox.Show($"Hesap açıldı.\nIBAN: {iban}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            YeniHesapFormunuTemizle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void DurumDegistir()
    {
        if (_seciliId is not int id)
        {
            XtraMessageBox.Show("Önce listeden bir hesap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string mesaj = _servis.DurumDegistir(id);
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Sil()
    {
        if (_seciliId is not int id)
        {
            XtraMessageBox.Show("Önce listeden bir hesap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show("Seçili hesap silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _servis.Sil(id);
            XtraMessageBox.Show("Hesap silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    private void YeniHesapFormunuTemizle()
    {
        lkpMusteri.EditValue = null;
        cmbParaBirimi.SelectedItem = ParaBirimi.TRY;
        rdTur.EditValue = false;
        spnFaiz.Value = 0;
        dtVade.DateTime = DateTime.Today.AddMonths(3);
        VadeliAlanlariniAyarla();
    }
}