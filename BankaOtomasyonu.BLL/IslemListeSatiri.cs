namespace BankaOtomasyonu.BLL;

public class IslemListeSatiri
{
    public DateTime Tarih { get; set; }
    public string Tur { get; set; } = "";
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = "";
    public string Hesap { get; set; } = "";
    public string KarsiHesap { get; set; } = "";
    public string Personel { get; set; } = "";
    public string Aciklama { get; set; } = "";
}