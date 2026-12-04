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
}