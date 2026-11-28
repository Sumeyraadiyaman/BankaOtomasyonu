namespace BankaOtomasyonu.Entities;

public class Sube
{
    private string _subeKodu = string.Empty;

    public int Id { get; set; }

    public string SubeKodu
    {
        get { return _subeKodu; }
        set
        {
            if (value.Length != 4 || !value.All(char.IsDigit))
                throw new ArgumentException("Şube kodu 4 haneli bir sayı olmalıdır.");

            _subeKodu = value;
        }
    }

    public string SubeAdi { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public string? Adres { get; set; }
    public string? Telefon { get; set; }

    public List<Personel> Personeller { get; set; } = new();
    public List<Hesap> Hesaplar { get; set; } = new();
}
