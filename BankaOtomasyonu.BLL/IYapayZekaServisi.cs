namespace BankaOtomasyonu.BLL;

public interface IYapayZekaServisi
{
    Task<string> SorAsync(string sistemTalimati, string soru);
}