using System.Security.Cryptography;

namespace BankaOtomasyonu.BLL;

public static class SifreHasher
{
    private const int TuzBoyutu = 16;
    private const int AnahtarBoyutu = 32;
    private const int TekrarSayisi = 100_000;

    public static string Hashle(string sifre)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        byte[] anahtar = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, TekrarSayisi, HashAlgorithmName.SHA256, AnahtarBoyutu);

        return $"{TekrarSayisi}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(anahtar)}";
    }

    public static bool Dogrula(string sifre, string kayitliHash)
    {
        string[] parcalar = kayitliHash.Split('.');
        if (parcalar.Length != 3)
            return false;

        int tekrar = int.Parse(parcalar[0]);
        byte[] tuz = Convert.FromBase64String(parcalar[1]);
        byte[] beklenen = Convert.FromBase64String(parcalar[2]);

        byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, tekrar, HashAlgorithmName.SHA256, beklenen.Length);

        return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
    }
}