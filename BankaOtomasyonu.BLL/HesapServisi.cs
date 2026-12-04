using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class HesapListeSatiri
{
    public int Id { get; set; }
    public string Iban { get; set; } = "";
    public string HesapTuru { get; set; } = "";
    public string Musteri { get; set; } = "";
    public string Sube { get; set; } = "";
    public decimal Bakiye { get; set; }
    public string ParaBirimi { get; set; } = "";
    public decimal? FaizOrani { get; set; }
    public DateOnly? VadeBitisTarihi { get; set; }
    public bool AktifMi { get; set; }
}

public class HesapServisi
{
    public List<HesapListeSatiri> TumunuGetir()
    {
        using var db = new BankaContext();

        return db.Hesaplar
            .Include(h => h.Musteri)
            .Include(h => h.Sube)
            .AsNoTracking()
            .OrderBy(h => h.Musteri.Ad)
            .ToList()
            .Select(h => new HesapListeSatiri
            {
                Id = h.Id,
                Iban = h.Iban,
                HesapTuru = h.HesapTuruAdi,
                Musteri = h.Musteri.AdSoyad,
                Sube = h.Sube.SubeAdi,
                Bakiye = h.Bakiye,
                ParaBirimi = h.ParaBirimi.ToString(),
                FaizOrani = (h as VadeliHesap)?.FaizOrani,
                VadeBitisTarihi = (h as VadeliHesap)?.VadeBitisTarihi,
                AktifMi = h.AktifMi
            })
            .ToList();
    }

    public List<Musteri> AktifMusterileriGetir()
    {
        using var db = new BankaContext();
        return db.Musteriler.AsNoTracking().Where(m => m.AktifMi).OrderBy(m => m.Ad).ToList();
    }

    public List<Sube> SubeleriGetir()
    {
        return new Repository<Sube>().TumunuGetir();
    }

    public string HesapAc(int musteriId, int subeId, ParaBirimi paraBirimi, bool vadeli, decimal faizOrani, DateOnly vadeBitis)
    {
        using var db = new BankaContext();

        Hesap hesap;
        if (vadeli)
        {
            if (faizOrani <= 0)
                throw new ArgumentException("Vadeli hesap için faiz oranı 0'dan büyük olmalıdır.");

            if (vadeBitis <= DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Vade bitiş tarihi bugünden sonra olmalıdır.");

            hesap = new VadeliHesap { FaizOrani = faizOrani, VadeBitisTarihi = vadeBitis };
        }
        else
        {
            hesap = new VadesizHesap();
        }

        hesap.MusteriId = musteriId;
        hesap.SubeId = subeId;
        hesap.ParaBirimi = paraBirimi;
        hesap.Iban = YeniIbanUret(db);

        db.Hesaplar.Add(hesap);
        Kaydet(db);

        return hesap.Iban;
    }

    public string DurumDegistir(int hesapId)
    {
        using var db = new BankaContext();

        Hesap hesap = db.Hesaplar.Find(hesapId)
            ?? throw new InvalidOperationException("Hesap bulunamadı.");

        if (hesap.AktifMi && hesap.Bakiye != 0)
            throw new InvalidOperationException("Bakiyesi olan hesap kapatılamaz. Önce bakiyeyi çekin veya havale edin.");

        hesap.AktifMi = !hesap.AktifMi;
        Kaydet(db);

        return hesap.AktifMi ? "Hesap yeniden açıldı." : "Hesap kapatıldı.";
    }

    public void Sil(int hesapId)
    {
        using var db = new BankaContext();

        Hesap hesap = db.Hesaplar.Find(hesapId)
            ?? throw new InvalidOperationException("Hesap bulunamadı.");

        bool islemVar = db.Islemler.Any(i => i.HesapId == hesapId || i.KarsiHesapId == hesapId);
        if (islemVar)
            throw new InvalidOperationException("İşlem geçmişi olan hesap silinemez. Bunun yerine hesabı kapatabilirsiniz.");

        db.Hesaplar.Remove(hesap);
        Kaydet(db);
    }

    private static string YeniIbanUret(BankaContext db)
    {
        string iban;
        do
        {
            iban = "TR" + string.Concat(Enumerable.Range(0, 24).Select(_ => Random.Shared.Next(10)));
        }
        while (db.Hesaplar.Any(h => h.Iban == iban));

        return iban;
    }

    private static void Kaydet(BankaContext db)
    {
        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Hesap kaydedilemedi. Lütfen tekrar deneyin.", ex);
        }
    }
}