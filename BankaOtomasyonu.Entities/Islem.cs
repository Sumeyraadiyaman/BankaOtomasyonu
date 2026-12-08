namespace BankaOtomasyonu.Entities;

public class Islem
{
    private decimal _tutar;

    public int Id { get; set; }
    public IslemTuru IslemTuru { get; set; }

    public decimal Tutar
    {
        get { return _tutar; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("İşlem tutarı 0'dan büyük olmalıdır.");

            _tutar = value;
        }
    }

    public DateTime IslemTarihi { get; set; } = DateTime.Now;
    public string? Aciklama { get; set; }

    public int HesapId { get; set; }
    public Hesap Hesap { get; set; } = null!;

    public int? KarsiHesapId { get; set; }
    public Hesap? KarsiHesap { get; set; }

    // EFT'de alıcı başka bankada olduğu için hesap yerine bilgileri yazı olarak saklanır
    public string? AliciIban { get; set; }
    public string? AliciAdSoyad { get; set; }
    public decimal Masraf { get; set; }

    public int PersonelId { get; set; }
    public Personel Personel { get; set; } = null!;
}