namespace BankaOtomasyonu.Entities;

public class Personel
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public Rol Rol { get; set; } = Rol.GiseGorevlisi;
    public bool AktifMi { get; set; } = true;

    public int SubeId { get; set; }
    public Sube Sube { get; set; } = null!;

    public string AdSoyad => $"{Ad} {Soyad}";
}