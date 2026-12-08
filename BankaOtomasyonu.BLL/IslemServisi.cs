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

    public const decimal EftMasrafi = 5m;

    public void EftYap(int gonderenHesapId, string aliciIban, string aliciAdSoyad, decimal tutar, int personelId, string? aciklama = null)
    {
        aliciIban = IbanDogrulayici.Temizle(aliciIban);

        if (string.IsNullOrWhiteSpace(aliciAdSoyad))
            throw new ArgumentException("Alıcı adı soyadı boş bırakılamaz.");

        using var db = new BankaContext();

        if (db.Hesaplar.Any(h => h.Iban == aliciIban))
            throw new InvalidOperationException("Bu IBAN bankamıza ait. Lütfen havale kullanın.");

        if (!IbanDogrulayici.GecerliMi(aliciIban))
            throw new ArgumentException("Alıcı IBAN geçersiz. Lütfen kontrol edin.");

        Hesap gonderen = HesapBul(db, gonderenHesapId);

        if (gonderen.ParaBirimi != ParaBirimi.TRY)
            throw new InvalidOperationException("EFT sadece TL hesaplardan yapılabilir.");

        gonderen.ParaCek(tutar + EftMasrafi);

        db.Islemler.Add(new Islem
        {
            IslemTuru = IslemTuru.Eft,
            Tutar = tutar,
            Masraf = EftMasrafi,
            HesapId = gonderen.Id,
            AliciIban = aliciIban,
            AliciAdSoyad = aliciAdSoyad.Trim(),
            PersonelId = personelId,
            Aciklama = aciklama
        });

        Kaydet(db);
    }
    public List<IslemListeSatiri> IslemleriGetir()
    {
        using var db = new BankaContext();

        return db.Islemler
            .Include(i => i.Hesap).ThenInclude(h => h.Musteri)
            .Include(i => i.KarsiHesap).ThenInclude(h => h!.Musteri)
            .Include(i => i.Personel)
            .AsNoTracking()
            .OrderByDescending(i => i.IslemTarihi)
            .ToList()
            .Select(i => new IslemListeSatiri
            {
                Tarih = i.IslemTarihi,
                Tur = i.IslemTuru switch
                {
                    IslemTuru.ParaYatirma => "Para Yatırma",
                    IslemTuru.ParaCekme => "Para Çekme",
                    IslemTuru.Eft => $"EFT (+{i.Masraf:N2} masraf)",
                    _ => "Havale"
                },
                Tutar = i.Tutar,
                ParaBirimi = i.Hesap.ParaBirimi.ToString(),
                Hesap = $"{i.Hesap.Musteri.AdSoyad} - {i.Hesap.Iban}",
                KarsiHesap = i.IslemTuru == IslemTuru.Eft
                    ? $"{i.AliciAdSoyad} - {i.AliciIban} (başka banka)"
                    : i.KarsiHesap == null ? "" : $"{i.KarsiHesap.Musteri.AdSoyad} - {i.KarsiHesap.Iban}",
                Personel = i.Personel.AdSoyad,
                Aciklama = i.Aciklama ?? ""
            })
            .ToList();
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