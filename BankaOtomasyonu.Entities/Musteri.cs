namespace BankaOtomasyonu.Entities;

public class Musteri
{
    private string _tcKimlikNo = string.Empty;

    public int Id { get; set; }

    public string TcKimlikNo
    {
        get { return _tcKimlikNo; }
        set
        {
            if (value.Length != 11 || !value.All(char.IsDigit) || value[0] == '0')
                throw new ArgumentException("TC kimlik no 11 haneli olmalı ve 0 ile başlamamalıdır.");

            _tcKimlikNo = value;
        }
    }

    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public DateOnly DogumTarihi { get; set; }
    public string Telefon { get; set; } = string.Empty;
    public string? Eposta { get; set; }
    public string? Adres { get; set; }
    private decimal _aylikGelir;

    public decimal AylikGelir
    {
        get { return _aylikGelir; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Aylık gelir negatif olamaz.");

            _aylikGelir = value;
        }
    }
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    public bool AktifMi { get; set; } = true;
    public List<Hesap> Hesaplar { get; set; } = new();

    public string AdSoyad => $"{Ad} {Soyad}";

    public int Yas
    {
        get
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);
            int yas = bugun.Year - DogumTarihi.Year;
            if (DogumTarihi > bugun.AddYears(-yas))
                yas--;
            return yas;
        }
    }
}