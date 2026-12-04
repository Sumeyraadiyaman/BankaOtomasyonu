using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class PersonelServisi
{
    public Personel GirisYap(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            throw new ArgumentException("Kullanıcı adı ve şifre boş bırakılamaz.");

        using var db = new BankaContext();

        Personel? personel = db.Personeller
            .Include(p => p.Sube)
            .AsNoTracking()
            .FirstOrDefault(p => p.KullaniciAdi == kullaniciAdi.Trim());

        if (personel == null || !SifreHasher.Dogrula(sifre, personel.SifreHash))
            throw new InvalidOperationException("Kullanıcı adı veya şifre hatalı.");

        if (!personel.AktifMi)
            throw new InvalidOperationException("Bu personel hesabı pasif durumda.");

        Oturum.Ac(personel);
        return personel;
    }

    public void SifreBelirle(string kullaniciAdi, string yeniSifre)
    {
        if (yeniSifre.Length < 6)
            throw new ArgumentException("Şifre en az 6 karakter olmalıdır.");

        using var db = new BankaContext();

        Personel personel = db.Personeller.FirstOrDefault(p => p.KullaniciAdi == kullaniciAdi)
            ?? throw new InvalidOperationException("Personel bulunamadı.");

        personel.SifreHash = SifreHasher.Hashle(yeniSifre);
        db.SaveChanges();
    }
    public List<Personel> TumunuGetir()
    {
        using var db = new BankaContext();
        return db.Personeller.Include(p => p.Sube).AsNoTracking().OrderBy(p => p.Ad).ToList();
    }

    public void Kaydet(Personel personel, string? yeniSifre)
    {
        if (string.IsNullOrWhiteSpace(personel.KullaniciAdi))
            throw new ArgumentException("Kullanıcı adı boş bırakılamaz.");

        if (string.IsNullOrWhiteSpace(personel.Ad) || string.IsNullOrWhiteSpace(personel.Soyad))
            throw new ArgumentException("Ad ve soyad boş bırakılamaz.");

        if (!string.IsNullOrEmpty(yeniSifre) && yeniSifre.Length < 6)
            throw new ArgumentException("Şifre en az 6 karakter olmalıdır.");

        using var db = new BankaContext();

        bool adKullaniliyor = db.Personeller.Any(p => p.KullaniciAdi == personel.KullaniciAdi && p.Id != personel.Id);
        if (adKullaniliyor)
            throw new InvalidOperationException("Bu kullanıcı adı başka bir personel tarafından kullanılıyor.");

        if (personel.Id == 0)
        {
            if (string.IsNullOrEmpty(yeniSifre))
                throw new ArgumentException("Yeni personel için şifre girilmelidir.");

            personel.SifreHash = SifreHasher.Hashle(yeniSifre);
            db.Personeller.Add(personel);
        }
        else
        {
            Personel mevcut = db.Personeller.Find(personel.Id)
                ?? throw new InvalidOperationException("Personel bulunamadı.");

            if (mevcut.Id == Oturum.PersonelId && (personel.Rol != Rol.Yonetici || !personel.AktifMi))
                throw new InvalidOperationException("Kendi yönetici yetkinizi kaldıramaz veya kendinizi pasife alamazsınız.");

            mevcut.KullaniciAdi = personel.KullaniciAdi;
            mevcut.Ad = personel.Ad;
            mevcut.Soyad = personel.Soyad;
            mevcut.Rol = personel.Rol;
            mevcut.AktifMi = personel.AktifMi;
            mevcut.SubeId = personel.SubeId;

            if (!string.IsNullOrEmpty(yeniSifre))
                mevcut.SifreHash = SifreHasher.Hashle(yeniSifre);
        }

        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Personel kaydedilemedi. Lütfen tekrar deneyin.", ex);
        }
    }

    public string Sil(int personelId)
    {
        if (personelId == Oturum.PersonelId)
            throw new InvalidOperationException("Kendi hesabınızı silemezsiniz.");

        using var db = new BankaContext();

        Personel personel = db.Personeller.Find(personelId)
            ?? throw new InvalidOperationException("Personel bulunamadı.");

        if (db.Islemler.Any(i => i.PersonelId == personelId))
        {
            personel.AktifMi = false;
            db.SaveChanges();
            return "Personelin işlem kaydı olduğu için silinmedi, pasife alındı.";
        }

        db.Personeller.Remove(personel);
        db.SaveChanges();
        return "Personel silindi.";
    }
}