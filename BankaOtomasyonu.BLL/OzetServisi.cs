using System.Globalization;
using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class OzetBilgisi
{
    public int MusteriSayisi { get; set; }
    public decimal ToplamMevduat { get; set; }
    public int AktifHesapSayisi { get; set; }
    public int BugunkuIslemSayisi { get; set; }
}

public class AylikHacim
{
    public string Ay { get; set; } = "";
    public decimal Tutar { get; set; }
}

public class OzetServisi
{
    public OzetBilgisi OzetGetir()
    {
        using var db = new BankaContext();

        return new OzetBilgisi
        {
            MusteriSayisi = db.Musteriler.Count(m => m.AktifMi),
            ToplamMevduat = db.Hesaplar
                .Where(h => h.AktifMi && h.ParaBirimi == ParaBirimi.TRY)
                .Sum(h => (decimal?)h.Bakiye) ?? 0,
            AktifHesapSayisi = db.Hesaplar.Count(h => h.AktifMi),
            BugunkuIslemSayisi = db.Islemler.Count(i => i.IslemTarihi >= DateTime.Today)
        };
    }

    public List<AylikHacim> AylikHacimGetir(int aySayisi = 6)
    {
        using var db = new BankaContext();

        var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var baslangic = buAy.AddMonths(-(aySayisi - 1));

        var islemler = db.Islemler.AsNoTracking()
            .Where(i => i.IslemTarihi >= baslangic && i.Hesap.ParaBirimi == ParaBirimi.TRY)
            .Select(i => new { i.IslemTarihi, i.Tutar })
            .ToList();

        var tr = new CultureInfo("tr-TR");

        return Enumerable.Range(0, aySayisi)
            .Select(k => baslangic.AddMonths(k))
            .Select(ay => new AylikHacim
            {
                Ay = ay.ToString("MMMM", tr),
                Tutar = islemler
                    .Where(i => i.IslemTarihi.Year == ay.Year && i.IslemTarihi.Month == ay.Month)
                    .Sum(i => i.Tutar)
            })
            .ToList();
    }
}