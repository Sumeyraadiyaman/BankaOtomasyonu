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

    public int PersonelId { get; set; }
    public Personel Personel { get; set; } = null!;
}