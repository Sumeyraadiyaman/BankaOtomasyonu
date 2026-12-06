namespace BankaOtomasyonu.Entities;

public class Urun
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public UrunKategorisi Kategori { get; set; }
    public string Aciklama { get; set; } = string.Empty;

    public int MinimumYas { get; set; }
    public decimal MinimumAylikGelir { get; set; }
    public decimal MinimumToplamBakiye { get; set; }

    public bool AktifMi { get; set; } = true;
}