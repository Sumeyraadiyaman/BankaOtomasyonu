using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class IslemServisi
{
    public void ParaYatir(int hesapId, decimal tutar, int personelId, string? aciklama = null)
    {
        using var db = new BankaContext();

        Hesap hesap = HesapBul(db, hesapId);
        hesap.ParaYatir(tutar);

        db.Islemler.Add(new Islem
        {
            IslemTuru = IslemTuru.ParaYatirma,
            Tutar = tutar,
            HesapId = hesap.Id,
            PersonelId = personelId,
            Aciklama = aciklama
        });

        Kaydet(db);
    }

    public void ParaCek(int hesapId, decimal tutar, int personelId, string? aciklama = null)
    {
        using var db = new BankaContext();

        Hesap hesap = HesapBul(db, hesapId);
        hesap.ParaCek(tutar);

        db.Islemler.Add(new Islem
        {
            IslemTuru = IslemTuru.ParaCekme,
            Tutar = tutar,
            HesapId = hesap.Id,
            PersonelId = personelId,
            Aciklama = aciklama
        });

        Kaydet(db);
    }

    public void HavaleYap(int gonderenHesapId, string aliciIban, decimal tutar, int personelId, string? aciklama = null)
    {
        using var db = new BankaContext();

        Hesap gonderen = HesapBul(db, gonderenHesapId);

        Hesap? alici = db.Hesaplar.FirstOrDefault(h => h.Iban == aliciIban);
        if (alici == null || !alici.AktifMi)
            throw new InvalidOperationException("Alıcı hesap bulunamadı veya kapalı.");

        if (alici.Id == gonderen.Id)
            throw new InvalidOperationException("Bir hesap kendisine havale yapamaz.");

        if (alici.ParaBirimi != gonderen.ParaBirimi)
            throw new InvalidOperationException("Havale sadece aynı para birimindeki hesaplar arasında yapılabilir.");

        gonderen.ParaCek(tutar);
        alici.ParaYatir(tutar);

        db.Islemler.Add(new Islem
        {
            IslemTuru = IslemTuru.Havale,
            Tutar = tutar,
            HesapId = gonderen.Id,
            KarsiHesapId = alici.Id,
            PersonelId = personelId,
            Aciklama = aciklama
        });

        Kaydet(db);
    }

    private static Hesap HesapBul(BankaContext db, int hesapId)
    {
        Hesap? hesap = db.Hesaplar.Find(hesapId);

        if (hesap == null || !hesap.AktifMi)
            throw new InvalidOperationException("Hesap bulunamadı veya kapalı.");

        return hesap;
    }

    private static void Kaydet(BankaContext db)
    {
        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("İşlem veritabanına kaydedilemedi. Lütfen tekrar deneyin.", ex);
        }
    }
}