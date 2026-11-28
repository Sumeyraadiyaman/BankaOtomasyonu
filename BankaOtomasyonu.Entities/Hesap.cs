namespace BankaOtomasyonu.Entities;

public abstract class Hesap
{
    public int Id { get; set; }
    public string Iban { get; set; } = string.Empty;
    public decimal Bakiye { get; protected set; }
    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;
    public DateTime AcilisTarihi { get; set; } = DateTime.Now;
    public bool AktifMi { get; set; } = true;

    public int MusteriId { get; set; }
    public Musteri Musteri { get; set; } = null!;

    public int SubeId { get; set; }
    public Sube Sube { get; set; } = null!;

    public abstract string HesapTuruAdi { get; }

    public void ParaYatir(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Tutar 0'dan büyük olmalıdır.");

        Bakiye += tutar;
    }

    public virtual void ParaCek(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Tutar 0'dan büyük olmalıdır.");

        if (tutar > Bakiye)
            throw new InvalidOperationException("Yetersiz bakiye.");

        Bakiye -= tutar;
    }
}