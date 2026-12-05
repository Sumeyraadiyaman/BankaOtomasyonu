using BankaOtomasyonu.BLL;
using BankaOtomasyonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;

namespace BankaOtomasyonu.UI;

public partial class SubeForm : KernelForm
{
    private readonly SubeServisi _servis = new();
    private Sube? _secili;

    private readonly GridControl grid = new();
    private readonly GridView gridView;
    private readonly TextEdit txtKod = new();
    private readonly TextEdit txtAd = new();
    private readonly TextEdit txtSehir = new();
    private readonly TextEdit txtTelefon = new();
    private readonly MemoEdit txtAdres = new();
    private readonly SimpleButton btnYeni = new();
    private readonly SimpleButton btnKaydet = new();
    private readonly SimpleButton btnSil = new();

    public SubeForm()
    {
        InitializeComponent();
        gridView = new GridView(grid);
        EkraniOlustur();
        Listele();
        Temizle();
    }

    private void EkraniOlustur()
    {
        Text = "Şubeler";
        Size = new Size(1000, 550);
        StartPosition = FormStartPosition.CenterParent;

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

        var sagPanel = new PanelControl { Dock = DockStyle.Right, Width = 360 };
        var layout = new LayoutControl { Dock = DockStyle.Fill };
        sagPanel.Controls.Add(layout);

        txtKod.Properties.MaxLength = 4;
        btnYeni.Text = "Yeni";
        btnKaydet.Text = "Kaydet";
        btnSil.Text = "Sil";
        Gorunum.BirincilButon(btnKaydet);
        Gorunum.TehlikeButon(btnSil);

        layout.BeginUpdate();
        layout.Root.AddItem("Şube Kodu", txtKod);
        layout.Root.AddItem("Şube Adı", txtAd);
        layout.Root.AddItem("Şehir", txtSehir);
        layout.Root.AddItem("Telefon", txtTelefon);
        layout.Root.AddItem("Adres", txtAdres);
        layout.Root.AddItem("", btnYeni).TextVisible = false;
        layout.Root.AddItem("", btnKaydet).TextVisible = false;
        layout.Root.AddItem("", btnSil).TextVisible = false;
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

        foreach (string sutun in new[] { "Id", "Hesaplar", "Personeller" })
            if (gridView.Columns[sutun] != null)
                gridView.Columns[sutun].Visible = false;

        BaslikVer("SubeKodu", "Şube Kodu");
        BaslikVer("SubeAdi", "Şube Adı");
        BaslikVer("Sehir", "Şehir");

        gridView.BestFitColumns();
    }

    private void BaslikVer(string sutun, string baslik)
    {
        if (gridView.Columns[sutun] != null)
            gridView.Columns[sutun].Caption = baslik;
    }

    private void SecimiDoldur()
    {
        if (gridView.GetFocusedRow() is not Sube s)
            return;

        _secili = s;
        txtKod.Text = s.SubeKodu;
        txtAd.Text = s.SubeAdi;
        txtSehir.Text = s.Sehir;
        txtTelefon.Text = s.Telefon;
        txtAdres.Text = s.Adres;
    }

    private void Temizle()
    {
        _secili = null;
        txtKod.Text = txtAd.Text = txtSehir.Text = txtTelefon.Text = txtAdres.Text = "";
        txtKod.Focus();
    }

    private void Kaydet()
    {
        try
        {
            var sube = new Sube
            {
                Id = _secili?.Id ?? 0,
                SubeKodu = txtKod.Text.Trim(),
                SubeAdi = txtAd.Text.Trim(),
                Sehir = txtSehir.Text.Trim(),
                Telefon = string.IsNullOrWhiteSpace(txtTelefon.Text) ? null : txtTelefon.Text.Trim(),
                Adres = string.IsNullOrWhiteSpace(txtAdres.Text) ? null : txtAdres.Text.Trim()
            };

            _servis.Kaydet(sube);

            XtraMessageBox.Show("Şube kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            XtraMessageBox.Show("Önce listeden bir şube seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show($"{_secili.SubeAdi} silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _servis.Sil(_secili.Id);
            XtraMessageBox.Show("Şube silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}