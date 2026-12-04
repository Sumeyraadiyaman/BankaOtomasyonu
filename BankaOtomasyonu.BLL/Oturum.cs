using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;

namespace BankaOtomasyonu.BLL;

public static class Oturum
{
    public static Personel? AktifPersonel { get; private set; }

    public static int PersonelId =>
        AktifPersonel?.Id ?? throw new InvalidOperationException("Oturum açılmamış.");

    public static void Ac(Personel personel)
    {
        AktifPersonel = personel;
    }

    // GEÇİCİ: Giriş ekranı yapılana kadar ilk personelle oturum açar.
    public static void GeciciOturumAc()
    {
        using var db = new BankaContext();
        AktifPersonel = db.Personeller.First();
    }
}