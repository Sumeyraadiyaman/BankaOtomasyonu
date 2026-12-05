using BankaOtomasyonu.BLL;
using BankaOtomasyonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;

namespace BankaOtomasyonu.UI;

public partial class PersonelForm : KernelForm
{
    private readonly PersonelServisi _servis = new();
    private readonly SubeServisi _subeServisi = new();
    private Personel? _secili;

    private readonly GridControl grid = new();
    private readonly GridView gridView;
    private readonly TextEdit txtKullanici = new();
    private readonly TextEdit txtSifre = new();
    private readonly TextEdit txtAd = new();
    private readonly TextEdit txtSoyad = new();
    private readonly ComboBoxEdit cmbRol = new();
    private readonly LookUpEdit lkpSube = new();
    private readonly CheckEdit chkAktif = new();
    private readonly SimpleButton btnYeni = new();
    private readonly SimpleButton btnKaydet = new();
    private readonly SimpleButton btnSil = new();
    private readonly SimpleButton btnExcel = new();
    private readonly SimpleButton btnPdf = new();

    public PersonelForm()
    {
        InitializeComponent();
        gridView = new GridView(grid);
        EkraniOlustur();
        lkpSube.Properties.DataSource = _subeServisi.TumunuGetir();
        Listele();
        Temizle();
    }

    private void EkraniOlustur()
    {
        Text = "Personeller";
        Size = new Size(1050, 550);
        StartPosition = FormStartPosition.CenterParent;

        grid.MainView = gridView;
        grid.ViewCollection.Add(gridView);
        grid.Dock = DockStyle.Fill;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowAutoFilterRow = true;
        gridView.FocusedRowChanged += (s, e) => SecimiDoldur();
        gridView.RowClick += (s, e) => SecimiDoldur();
        Gorunum.TabloAyarla(gridView);

        var sagPanel = new PanelControl { Dock = DockStyle.Right, Width = 380 };
        var layout = new LayoutControl { Dock = DockStyle.Fill };
        sagPanel.Controls.Add(layout);

        txtSifre.Properties.UseSystemPasswordChar = true;
        txtSifre.Properties.NullValuePrompt = "Değiştirmek için doldurun";

        cmbRol.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbRol.Properties.Items.AddRange(Enum.GetValues<Rol>());

        lkpSube.Properties.NullText = "Şube seçin";
        lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeAdi", "Şube"));
        lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeKodu", "Kod"));
        lkpSube.Properties.DisplayMember = "SubeAdi";
        lkpSube.Properties.ValueMember = "Id";

        chkAktif.Text = "Aktif personel";
        btnYeni.Text = "Yeni";
        btnKaydet.Text = "Kaydet";
        btnSil.Text = "Sil";
        Gorunum.BirincilButon(btnKaydet);
        Gorunum.TehlikeButon(btnSil);
        btnExcel.Text = "Excel'e Aktar";
        btnPdf.Text = "PDF'e Aktar";
        btnExcel.Click += (s, e) => Gorunum.DisariAktar(gridView, "Personeller", "Personel Listesi", pdf: false);
        btnPdf.Click += (s, e) => Gorunum.DisariAktar(gridView, "Personeller", "Personel Listesi", pdf: true);

        layout.BeginUpdate();
        layout.Root.AddItem("Kullanıcı Adı", txtKullanici);
        layout.Root.AddItem("Şifre", txtSifre);
        layout.Root.AddItem("Ad", txtAd);
        layout.Root.AddItem("Soyad", txtSoyad);
        layout.Root.AddItem("Rol", cmbRol);
        layout.Root.AddItem("Şube", lkpSube);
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

    private void Listele()
    {
        grid.DataSource = _servis.TumunuGetir();

        foreach (string sutun in new[] { "Id", "SifreHash", "SubeId", "Sube", "AdSoyad" })
            if (gridView.Columns[sutun] != null)
                gridView.Columns[sutun].Visible = false;

        if (gridView.Columns["Sube.SubeAdi"] == null)
            gridView.Columns.AddVisible("Sube.SubeAdi", "Şube");

        BaslikVer("KullaniciAdi", "Kullanıcı Adı");
        BaslikVer("AktifMi", "Aktif");

        gridView.BestFitColumns();
        Gorunum.PasifleriSoluklastir(gridView);
    }

    private void BaslikVer(string sutun, string baslik)
    {
        if (gridView.Columns[sutun] != null)
            gridView.Columns[sutun].Caption = baslik;
    }

    private void SecimiDoldur()
    {
        if (gridView.GetFocusedRow() is not Personel p)
            return;

        _secili = p;
        txtKullanici.Text = p.KullaniciAdi;
        txtSifre.Text = "";
        txtAd.Text = p.Ad;
        txtSoyad.Text = p.Soyad;
        cmbRol.SelectedItem = p.Rol;
        lkpSube.EditValue = p.SubeId;
        chkAktif.Checked = p.AktifMi;
    }

    private void Temizle()
    {
        _secili = null;
        txtKullanici.Text = txtSifre.Text = txtAd.Text = txtSoyad.Text = "";
        cmbRol.SelectedItem = Rol.GiseGorevlisi;
        lkpSube.EditValue = null;
        chkAktif.Checked = true;
        txtKullanici.Focus();
    }

    private void Kaydet()
    {
        try
        {
            if (lkpSube.EditValue is not int subeId)
                throw new ArgumentException("Lütfen bir şube seçin.");

            var personel = new Personel
            {
                Id = _secili?.Id ?? 0,
                KullaniciAdi = txtKullanici.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Rol = (Rol)cmbRol.SelectedItem,
                AktifMi = chkAktif.Checked,
                SubeId = subeId
            };

            _servis.Kaydet(personel, txtSifre.Text);

            XtraMessageBox.Show("Personel kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Sil()
    {
        if (_secili == null)
        {
            XtraMessageBox.Show("Önce listeden bir personel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show($"{_secili.AdSoyad} silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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