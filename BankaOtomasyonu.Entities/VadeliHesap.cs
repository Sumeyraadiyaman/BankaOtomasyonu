namespace BankaOtomasyonu.Entities;

public class VadeliHesap : Hesap
{
    public decimal FaizOrani { get; set; }
    public DateOnly VadeBitisTarihi { get; set; }

    public override string HesapTuruAdi => "Vadeli";

    public override void ParaCek(decimal tutar)
    {
        if (DateOnly.FromDateTime(DateTime.Today) < VadeBitisTarihi)
            throw new InvalidOperationException("Vade bitmeden vadeli hesaptan para çekilemez.");

        base.ParaCek(tutar);
    }
}