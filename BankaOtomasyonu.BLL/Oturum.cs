using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;

namespace BankaOtomasyonu.BLL;

public static class Oturum
{
    public static Personel? AktifPersonel { get; private set; }

    public static int PersonelId =>
        AktifPersonel?.Id ?? throw new InvalidOperationException("Oturum açılmamış.");

    public static bool YoneticiMi => AktifPersonel?.Rol == Rol.Yonetici;
    public static void Ac(Personel personel)
    {
        AktifPersonel = personel;
    }

   
}