using System.Globalization;
using BankaOtomasyonu.BLL;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaOtomasyonu.UI;

public class AnaSayfaKontrolu : XtraUserControl
{
    private static readonly CultureInfo Tr = new("tr-TR");
    private static readonly Color Lacivert = Color.FromArgb(0x04, 0x2C, 0x53);
    private static readonly Color Yesil = Color.FromArgb(0x1D, 0x9E, 0x75);

    private readonly OzetServisi _ozetServisi = new();
    private readonly IslemServisi _islemServisi = new();

    public AnaSayfaKontrolu()
    {
        Dock = DockStyle.Fill;
        Olustur();
    }

    private void Olustur()
    {
        OzetBilgisi ozet = _ozetServisi.OzetGetir();

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent };
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ---------- 1. satır: karşılama ----------
        int saat = DateTime.Now.Hour;
        string selam = saat < 12 ? "Günaydın" : saat < 18 ? "İyi günler" : "İyi akşamlar";

        var lblSelam = new LabelControl
        {
            Text = $"{selam}, {Oturum.AktifPersonel?.Ad}  ·  {DateTime.Today.ToString("d MMMM yyyy, dddd", Tr)}",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Padding = new Padding(6, 0, 0, 0)
        };
        lblSelam.Appearance.Font = new Font("Segoe UI", 13);
        lblSelam.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        tablo.Controls.Add(lblSelam, 0, 0);

        // ---------- 2. satır: özet kartları ----------
        var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0), BackColor = Color.Transparent };
        for (int i = 0; i < 4; i++)
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kartlar.Controls.Add(Kart("Aktif müşteri", ozet.MusteriSayisi.ToString(), Lacivert), 0, 0);
        kartlar.Controls.Add(Kart("Toplam TL mevduat", ozet.ToplamMevduat.ToString("C0", Tr), Yesil), 1, 0);
        kartlar.Controls.Add(Kart("Aktif hesap", ozet.AktifHesapSayisi.ToString(), Lacivert), 2, 0);
        kartlar.Controls.Add(Kart("Bugünkü işlem", ozet.BugunkuIslemSayisi.ToString(), Yesil), 3, 0);
        tablo.Controls.Add(kartlar, 0, 1);

        // ---------- 3. satır: grafik + son işlemler ----------
        var alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0), BackColor = Color.Transparent };
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        alt.Controls.Add(Grup("Son 6 ayın işlem hacmi (₺)", GrafikOlustur()), 0, 0);
        alt.Controls.Add(Grup("Son işlemler", SonIslemlerOlustur()), 1, 0);
        tablo.Controls.Add(alt, 0, 2);

        Controls.Add(tablo);
    }

    // ---------- Özet kartı ----------
    private static Control Kart(string baslik, string deger, Color renk)
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(6), Padding = new Padding(18, 14, 18, 14) };

        var lblDeger = new LabelControl { Text = deger, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
        lblDeger.Appearance.Font = new Font("Segoe UI Semibold", 24);
        lblDeger.Appearance.ForeColor = renk;
        lblDeger.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        var lblBaslik = new LabelControl { Text = baslik, Dock = DockStyle.Top, Height = 24, AutoSizeMode = LabelAutoSizeMode.None };
        lblBaslik.Appearance.ForeColor = Color.Gray;

        panel.Controls.Add(lblDeger);
        panel.Controls.Add(lblBaslik);
        return panel;
    }

    // ---------- Başlıklı çerçeve ----------
    private static Control Grup(string baslik, Control icerik)
    {
        var grp = new GroupControl { Text = baslik, Dock = DockStyle.Fill, Margin = new Padding(6) };
        icerik.Dock = DockStyle.Fill;
        grp.Controls.Add(icerik);
        return grp;
    }

    // ---------- Aylık işlem grafiği ----------
    private Control GrafikOlustur()
    {
        var grafik = new ChartControl();

        var seri = new Series("İşlem hacmi", ViewType.Bar);
        foreach (AylikHacim ay in _ozetServisi.AylikHacimGetir())
            seri.Points.Add(new SeriesPoint(ay.Ay, (double)ay.Tutar));

        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V:N0}";
        ((SideBySideBarSeriesView)seri.View).Color = Yesil;

        grafik.Series.Add(seri);
        ((XYDiagram)grafik.Diagram).AxisY.Label.TextPattern = "{V:N0}";
        grafik.Legend.Visibility = DefaultBoolean.False;
        return grafik;
    }

    // ---------- Son 10 işlem ----------
    // ---------- Son 10 işlem ----------
    private Control SonIslemlerOlustur()
    {
        var grid = new GridControl();
        var view = new GridView(grid);
        grid.MainView = view;
        grid.ViewCollection.Add(view);

        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.AutoPopulateColumns = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;

        var tarih = view.Columns.AddVisible("Tarih", "Tarih");
        tarih.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM HH:mm";

        view.Columns.AddVisible("Tur", "İşlem");
        view.Columns.AddVisible("Hesap", "Hesap");

        var tutar = view.Columns.AddVisible("Tutar", "Tutar");
        tutar.DisplayFormat.FormatType = FormatType.Numeric;
        tutar.DisplayFormat.FormatString = "N2";

        grid.DataSource = _islemServisi.IslemleriGetir().Take(10).ToList();
        view.BestFitColumns();
        return grid;
    }
}