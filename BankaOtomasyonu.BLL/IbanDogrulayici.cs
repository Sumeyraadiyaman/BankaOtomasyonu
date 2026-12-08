namespace BankaOtomasyonu.BLL;

public static class IbanDogrulayici
{
    public static string Temizle(string iban)
    {
        return iban.Replace(" ", "").Trim().ToUpperInvariant();
    }

    public static bool GecerliMi(string iban)
    {
        iban = Temizle(iban);

        if (iban.Length != 26 || !iban.StartsWith("TR") || !iban[2..].All(char.IsDigit))
            return false;

        string yeniDuzen = iban[4..] + iban[..4];

        int kalan = 0;
        foreach (char c in yeniDuzen)
        {
            if (char.IsLetter(c))
            {
                int harfDegeri = c - 'A' + 10;
                kalan = (kalan * 100 + harfDegeri) % 97;
            }
            else
            {
                kalan = (kalan * 10 + (c - '0')) % 97;
            }
        }

        return kalan == 1;
    }
}