using BankaOtomasyonu.BLL;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BankaOtomasyonu.UI;

public partial class AnalizForm : KernelForm
{
    private readonly MusteriAnaliziServisi _analizServisi = new(new OllamaServisi());
    private readonly MusteriServisi _musteriServisi = new();

    private readonly LookUpEdit lkpMusteri = new();
    private readonly SimpleButton btnAnaliz = new();
    private readonly MemoEdit memoVeri = new();
    private readonly MemoEdit memoSonuc = new();

    public AnalizForm()
    {
        InitializeComponent();
        EkraniOlustur();
        lkpMusteri.Properties.DataSource = _musteriServisi.TumunuGetir();
    }

    private void EkraniOlustur()
    {
        Text = "Yapay Zeka ile Müşteri Analizi";
        Size = new Size(900, 650);
        StartPosition = FormStartPosition.CenterParent;

        // Üst: müşteri seçimi ve buton
        var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 50 };
        var lblMusteri = new LabelControl { Text = "Müşteri:", Location = new Point(12, 17) };

        lkpMusteri.Location = new Point(70, 13);
        lkpMusteri.Width = 350;
        lkpMusteri.Properties.NullText = "Müşteri seçin";
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Ad Soyad"));
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("TcKimlikNo", "TC Kimlik No"));
        lkpMusteri.Properties.DisplayMember = "AdSoyad";
        lkpMusteri.Properties.ValueMember = "Id";

        btnAnaliz.Text = "Analiz Et";
        Gorunum.BirincilButon(btnAnaliz);
        btnAnaliz.Location = new Point(435, 11);
        btnAnaliz.Size = new Size(150, 28);
        btnAnaliz.Click += async (s, e) => await AnalizEtAsync();

        ustPanel.Controls.AddRange(new Control[] { lblMusteri, lkpMusteri, btnAnaliz });

        // Orta: yapay zekaya gönderilen veri
        var grpVeri = new GroupControl { Text = "Yapay zekaya gönderilen bilgiler", Dock = DockStyle.Top, Height = 200 };
        memoVeri.Dock = DockStyle.Fill;
        memoVeri.Properties.ReadOnly = true;
        grpVeri.Controls.Add(memoVeri);

        // Alt: yapay zekanın değerlendirmesi
        var grpSonuc = new GroupControl { Text = "Yapay zeka değerlendirmesi", Dock = DockStyle.Fill };
        memoSonuc.Dock = DockStyle.Fill;
        memoSonuc.Properties.ReadOnly = true;
        memoSonuc.Font = new Font("Segoe UI", 11);
        grpSonuc.Controls.Add(memoSonuc);

        Controls.Add(grpSonuc);
        Controls.Add(grpVeri);
        Controls.Add(ustPanel);
    }

    private async Task AnalizEtAsync()
    {
        if (lkpMusteri.EditValue is not int musteriId)
        {
            XtraMessageBox.Show("Lütfen bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            btnAnaliz.Enabled = false;
            memoVeri.Text = _analizServisi.VeriMetniOlustur(musteriId);
            memoSonuc.Text = "Yapay zeka değerlendiriyor, lütfen bekleyin...";

            string sonuc = await _analizServisi.AnalizEtAsync(musteriId);
            memoSonuc.Text = sonuc.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        }
        catch (Exception ex)
        {
            memoSonuc.Text = "";
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnAnaliz.Enabled = true;
        }
    }
}