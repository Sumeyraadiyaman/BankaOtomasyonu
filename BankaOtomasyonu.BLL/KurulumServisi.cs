using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public static class KurulumServisi
{
    public static void VeritabaniniHazirla()
    {
        using var db = new BankaContext();
        db.Database.Migrate();
    }

    public static bool YoneticiVarMi()
    {
        using var db = new BankaContext();
        return db.Personeller.Any(p => p.Rol == Rol.Yonetici && p.AktifMi);
    }

    public static void IlkYoneticiyiOlustur(string sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 6)
            throw new ArgumentException("Şifre en az 6 karakter olmalıdır.");

        using var db = new BankaContext();

        var sube = db.Subeler.FirstOrDefault();
        if (sube == null)
        {
            sube = new Sube { SubeKodu = "0101", SubeAdi = "Merkez Şubesi", Sehir = "Elazığ" };
            db.Subeler.Add(sube);
        }

        db.Personeller.Add(new Personel
        {
            KullaniciAdi = "admin",
            SifreHash = SifreHasher.Hashle(sifre),
            Ad = "Sistem",
            Soyad = "Yöneticisi",
            Rol = Rol.Yonetici,
            Sube = sube
        });

        db.SaveChanges();
    }
}