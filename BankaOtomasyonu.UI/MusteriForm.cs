using BankaOtomasyonu.BLL;
using BankaOtomasyonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;

namespace BankaOtomasyonu.UI;

public partial class MusteriForm : KernelForm
{
    private readonly MusteriServisi _servis = new();
    private Musteri? _secili;

    private readonly GridControl grid = new();
    private readonly GridView gridView;
    private readonly TextEdit txtTc = new();
    private readonly TextEdit txtAd = new();
    private readonly TextEdit txtSoyad = new();
    private readonly DateEdit dtDogum = new();
    private readonly TextEdit txtTelefon = new();
    private readonly TextEdit txtEposta = new();
    private readonly SpinEdit spnGelir = new();
    private readonly MemoEdit txtAdres = new();
    private readonly CheckEdit chkAktif = new();
    private readonly SimpleButton btnYeni = new();
    private readonly SimpleButton btnKaydet = new();
    private readonly SimpleButton btnSil = new();
    private readonly SimpleButton btnExcel = new();
    private readonly SimpleButton btnPdf = new();

    public MusteriForm()
    {
        InitializeComponent();
        gridView = new GridView(grid);
        EkraniOlustur();
        Listele();
        Temizle();
    }

    // ---------- Ekranın görünümü ----------
    private void EkraniOlustur()
    {
        Text = "Müşteriler";
        Size = new Size(1100, 650);
        StartPosition = FormStartPosition.CenterParent;

        // Sol: müşteri listesi
        grid.MainView = gridView;
        grid.ViewCollection.Add(gridView);
        grid.Dock = DockStyle.Fill;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowAutoFilterRow = true;
        gridView.OptionsDetail.EnableMasterViewMode = false;
        gridView.FocusedRowChanged += (s, e) => SecimiDoldur();
        gridView.RowClick += (s, e) => SecimiDoldur();
        Gorunum.TabloAyarla(gridView);

        // Sağ: bilgi paneli
        var sagPanel = new PanelControl { Dock = DockStyle.Right, Width = 380 };
        var layout = new LayoutControl { Dock = DockStyle.Fill };
        sagPanel.Controls.Add(layout);

        txtTc.Properties.MaxLength = 11;
        spnGelir.Properties.IsFloatValue = true;
        spnGelir.Properties.Increment = 1000;
        spnGelir.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnGelir.Properties.DisplayFormat.FormatString = "N2";
        chkAktif.Text = "Aktif müşteri";
        btnYeni.Text = "Yeni";
        btnKaydet.Text = "Kaydet";
        btnSil.Text = "Sil";
        Gorunum.BirincilButon(btnKaydet);
        Gorunum.TehlikeButon(btnSil);
        btnExcel.Text = "Excel'e Aktar";
        btnPdf.Text = "PDF'e Aktar";
        btnExcel.Click += (s, e) => Gorunum.DisariAktar(gridView, "Musteriler", "Müşteri Listesi", pdf: false);
        btnPdf.Click += (s, e) => Gorunum.DisariAktar(gridView, "Musteriler", "Müşteri Listesi", pdf: true);

        layout.BeginUpdate();
        layout.Root.AddItem("TC Kimlik No", txtTc);
        layout.Root.AddItem("Ad", txtAd);
        layout.Root.AddItem("Soyad", txtSoyad);
        layout.Root.AddItem("Doğum Tarihi", dtDogum);
        layout.Root.AddItem("Telefon", txtTelefon);
        layout.Root.AddItem("E-posta", txtEposta);
        layout.Root.AddItem("Aylık Gelir (TL)", spnGelir);
        layout.Root.AddItem("Adres", txtAdres);
        layout.Root.AddItem("", chkAktif).TextVisible = false;
        layout.Root.AddItem("", btnYeni).TextVisible = false;
        layout.Root.AddItem("", btnKaydet).TextVisible = false;
        layout.Root.AddItem("", btnSil).TextVisible = false;
        layout.Root.AddItem("", btnExcel).TextVisible = false;
        layout.Root.AddItem("", btnPdf).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());
        layout.EndUpdate();

        Controls.Add(grid);
        Controls.Add(sagPanel);

        btnYeni.Click += (s, e) => Temizle();
        btnKaydet.Click += (s, e) => Kaydet();
        btnSil.Click += (s, e) => Sil();
    }

    // ---------- Listeleme ----------
    private void Listele()
    {
        grid.DataSource = _servis.TumunuGetir();

        foreach (string sutun in new[] { "Id", "AdSoyad", "Adres", "KayitTarihi", "Hesaplar" })
            if (gridView.Columns[sutun] != null)
                gridView.Columns[sutun].Visible = false;

        BaslikVer("TcKimlikNo", "TC Kimlik No");
        BaslikVer("DogumTarihi", "Doğum Tarihi");
        BaslikVer("Eposta", "E-posta");
        BaslikVer("AktifMi", "Aktif");
        BaslikVer("Yas", "Yaş");
        BaslikVer("AylikGelir", "Aylık Gelir");
        if (gridView.Columns["AylikGelir"] != null)
        {
            gridView.Columns["AylikGelir"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            gridView.Columns["AylikGelir"].DisplayFormat.FormatString = "N2";
        }

        gridView.BestFitColumns();
        Gorunum.PasifleriSoluklastir(gridView);
    }

    private void BaslikVer(string sutun, string baslik)
    {
        if (gridView.Columns[sutun] != null)
            gridView.Columns[sutun].Caption = baslik;
    }

    // ---------- Seçilen müşteriyi sağa doldur ----------
    private void SecimiDoldur()
    {
        if (gridView.GetFocusedRow() is not Musteri m)
            return;

        _secili = m;
        txtTc.Text = m.TcKimlikNo;
        txtAd.Text = m.Ad;
        txtSoyad.Text = m.Soyad;
        dtDogum.DateTime = m.DogumTarihi.ToDateTime(TimeOnly.MinValue);
        txtTelefon.Text = m.Telefon;
        txtEposta.Text = m.Eposta;
        spnGelir.Value = m.AylikGelir;
        txtAdres.Text = m.Adres;
        chkAktif.Checked = m.AktifMi;
    }

    // ---------- Yeni (formu temizle) ----------
    private void Temizle()
    {
        _secili = null;
        txtTc.Text = txtAd.Text = txtSoyad.Text = txtTelefon.Text = txtEposta.Text = txtAdres.Text = "";
        dtDogum.EditValue = null;
        spnGelir.Value = 0;
        chkAktif.Checked = true;
        txtTc.Focus();
    }

    // ---------- Kaydet (ekle veya güncelle) ----------
    private void Kaydet()
    {
        try
        {
            if (dtDogum.EditValue == null)
                throw new ArgumentException("Doğum tarihi seçilmelidir.");

            var m = new Musteri
            {
                Id = _secili?.Id ?? 0,
                KayitTarihi = _secili?.KayitTarihi ?? DateTime.Now,
                TcKimlikNo = txtTc.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                DogumTarihi = DateOnly.FromDateTime(dtDogum.DateTime),
                Telefon = txtTelefon.Text.Trim(),
                Eposta = string.IsNullOrWhiteSpace(txtEposta.Text) ? null : txtEposta.Text.Trim(),
                AylikGelir = spnGelir.Value,
                Adres = string.IsNullOrWhiteSpace(txtAdres.Text) ? null : txtAdres.Text.Trim(),
                AktifMi = chkAktif.Checked
            };

            _servis.Kaydet(m);

            XtraMessageBox.Show("Müşteri kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ---------- Sil ----------
    private void Sil()
    {
        if (_secili == null)
        {
            XtraMessageBox.Show("Önce listeden bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cevap = XtraMessageBox.Show($"{_secili.AdSoyad} silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            string mesaj = _servis.Sil(_secili.Id);
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}