using DevExpress.XtraBars.Ribbon;

namespace BankaOtomasyonu.UI;

public partial class AnaForm : RibbonForm
{
    public AnaForm()
    {
        InitializeComponent();
                var personel = BankaOtomasyonu.BLL.Oturum.AktifPersonel;
        if (personel != null)
            Text = $"Banka Otomasyonu - {personel.AdSoyad} ({personel.Sube.SubeAdi})";
    }

    private void btnMusteriler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        using var form = new MusteriForm();
        form.ShowDialog(this);

    }

    private void btnHesaplar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        using var form = new HesapForm();
        form.ShowDialog(this);
    }

    private void btnIslemler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        using var form = new IslemForm();
        form.ShowDialog(this);
    }

    private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
    {
        using var form = new AnalizForm();
        form.ShowDialog(this);
    }
}