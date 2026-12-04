using System.Text;
using BankaOtomasyonu.BLL;
using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;
// Yönetici komutu: dotnet run --project BankaOtomasyonu.KonsolTest -- sifre-belirle <kullaniciAdi> <sifre>
if (args.Length == 3 && args[0] == "sifre-belirle")
{
    new PersonelServisi().SifreBelirle(args[1], args[2]);
    Console.WriteLine($"'{args[1]}' kullanıcısının şifresi güncellendi.");
    return;
}

// ---------- 1) Örnek veriler (veritabanı boşsa) ----------
using (var db = new BankaContext())
{
    if (!db.Subeler.Any())
    {
        var sube = new Sube { SubeKodu = "0101", SubeAdi = "Elazığ Merkez Şubesi", Sehir = "Elazığ" };

        var ayse = new Musteri { TcKimlikNo = "12345678901", Ad = "Ayşe", Soyad = "Yılmaz", DogumTarihi = new DateOnly(2001, 3, 15), Telefon = "05551112233" };
        var mehmet = new Musteri { TcKimlikNo = "23456789012", Ad = "Mehmet", Soyad = "Kaya", DogumTarihi = new DateOnly(1998, 7, 2), Telefon = "05554445566" };

        db.Personeller.Add(new Personel { KullaniciAdi = "test", SifreHash = "GECICI", Ad = "Test", Soyad = "Personel", Rol = Rol.Yonetici, Sube = sube });

        db.Hesaplar.AddRange(
            new VadesizHesap { Iban = "TR000000000000000000000001", Musteri = ayse, Sube = sube },
            new VadesizHesap { Iban = "TR000000000000000000000002", Musteri = mehmet, Sube = sube },
            new VadeliHesap { Iban = "TR000000000000000000000003", Musteri = ayse, Sube = sube, FaizOrani = 45m, VadeBitisTarihi = DateOnly.FromDateTime(DateTime.Today.AddMonths(3)) });

        db.SaveChanges();
        Console.WriteLine("Örnek veriler eklendi.\n");
    }
}

// ---------- 2) Test için Id'leri bul ----------
int personelId, ayseVadesiz, mehmetVadesiz, ayseVadeli;
using (var db = new BankaContext())
{
    personelId = db.Personeller.First().Id;
    ayseVadesiz = db.Hesaplar.First(h => h.Iban == "TR000000000000000000000001").Id;
    mehmetVadesiz = db.Hesaplar.First(h => h.Iban == "TR000000000000000000000002").Id;
    ayseVadeli = db.Hesaplar.First(h => h.Iban == "TR000000000000000000000003").Id;
}

// ---------- 3) Testler ----------
var servis = new IslemServisi();

Test("Ayşe'nin vadesiz hesabına 1000 TL yatır", () => servis.ParaYatir(ayseVadesiz, 1000m, personelId));
Test("Ayşe'den Mehmet'e 250 TL havale", () => servis.HavaleYap(ayseVadesiz, "TR000000000000000000000002", 250m, personelId, "Kira"));
Test("Ayşe'nin vadeli hesabına 500 TL yatır", () => servis.ParaYatir(ayseVadeli, 500m, personelId));

Console.WriteLine("\n--- Bunlar HATA vermeli ---");
Test("Mehmet'ten 5000 TL çek", () => servis.ParaCek(mehmetVadesiz, 5000m, personelId));
Test("Vadeli hesaptan vade dolmadan 100 TL çek", () => servis.ParaCek(ayseVadeli, 100m, personelId));
Test("Eksi tutar (-50 TL) yatır", () => servis.ParaYatir(ayseVadesiz, -50m, personelId));
Test("Olmayan IBAN'a havale", () => servis.HavaleYap(ayseVadesiz, "TR999999999999999999999999", 10m, personelId));

// ---------- 4) Son durum ----------
Console.WriteLine("\n--- Hesapların son durumu ---");
using (var db = new BankaContext())
{
    foreach (var h in db.Hesaplar.Include(h => h.Musteri).OrderBy(h => h.Id))
        Console.WriteLine($"{h.Musteri.AdSoyad,-14} {h.HesapTuruAdi,-8} {h.Iban}  {h.Bakiye,10:N2} {h.ParaBirimi}");

    Console.WriteLine($"\nToplam işlem kaydı: {db.Islemler.Count()}");
}

static void Test(string ad, Action islem)
{
    try
    {
        islem();
        Console.WriteLine($"[OK]   {ad}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[HATA] {ad} → {ex.Message}");
    }
}