using BankaOtomasyonu.BLL;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace BankaOtomasyonu.UI;

public partial class GirisForm : KernelForm
{
    private const int MaksimumDeneme = 3;

    private readonly PersonelServisi _servis = new();
    private readonly LabelControl lblBaslik = new();
    private readonly TextEdit txtKullanici = new();
    private readonly TextEdit txtSifre = new();
    private readonly SimpleButton btnGiris = new();
    private int _hataliDeneme = 0;

    public GirisForm()
    {
        InitializeComponent();
        EkraniOlustur();
    }

    private void EkraniOlustur()
    {
        Text = "Banka Otomasyonu - Personel Girişi";
        Size = new Size(420, 250);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        lblBaslik.Text = "Lütfen giriş yapın";
        lblBaslik.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);

        txtSifre.Properties.UseSystemPasswordChar = true;

        btnGiris.Text = "Giriş Yap";
        btnGiris.Click += (s, e) => GirisYap();
        AcceptButton = btnGiris;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.BeginUpdate();
        layout.Root.AddItem("", lblBaslik).TextVisible = false;
        layout.Root.AddItem("Kullanıcı Adı", txtKullanici);
        layout.Root.AddItem("Şifre", txtSifre);
        layout.Root.AddItem("", btnGiris).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());
        layout.EndUpdate();
        Controls.Add(layout);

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
}