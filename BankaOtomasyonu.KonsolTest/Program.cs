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
// Yönetici komutu: dotnet run --project BankaOtomasyonu.KonsolTest -- demo-veri
if (args.Length == 1 && args[0] == "demo-veri")
{
    DemoVerileriEkle();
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
static void DemoVerileriEkle()
{
    using var db = new BankaContext();

    if (db.Musteriler.Any(m => m.TcKimlikNo == "34567890124"))
    {
        Console.WriteLine("Demo verileri zaten eklenmiş.");
        return;
    }

    // ---------- Şubeler ve personel ----------
    Sube merkez = db.Subeler.First(s => s.SubeKodu == "0101");
    Sube universite = db.Subeler.FirstOrDefault(s => s.SubeKodu == "0102")
        ?? new Sube { SubeKodu = "0102", SubeAdi = "Elazığ Üniversite Şubesi", Sehir = "Elazığ" };

    Personel yonetici = db.Personeller.First(p => p.KullaniciAdi == "test");
    Personel gise = db.Personeller.FirstOrDefault(p => p.KullaniciAdi == "gise1") ?? yonetici;

    DateTime baslangic = DateTime.Today.AddDays(-95);
    string Iban(int no) => $"TR{no:D24}";

    // ---------- Müşteriler ----------
    var zeynep = new Musteri { TcKimlikNo = "34567890124", Ad = "Zeynep", Soyad = "Demir", DogumTarihi = new DateOnly(1995, 4, 12), Telefon = "05321234567", Eposta = "zeynep.demir@ornek.com", KayitTarihi = baslangic, AylikGelir = 30000 };
    var aliCan = new Musteri { TcKimlikNo = "45678901236", Ad = "Ali Can", Soyad = "Öztürk", DogumTarihi = new DateOnly(1988, 9, 3), Telefon = "05339876543", KayitTarihi = baslangic, AylikGelir = 55000 };
    var elif = new Musteri { TcKimlikNo = "56789012348", Ad = "Elif", Soyad = "Şahin", DogumTarihi = new DateOnly(2003, 1, 22), Telefon = "05051112233", Eposta = "elif.sahin@ornek.com", KayitTarihi = baslangic, AylikGelir = 15000 };
    var hasan = new Musteri { TcKimlikNo = "67890123450", Ad = "Hasan", Soyad = "Yıldız", DogumTarihi = new DateOnly(1965, 11, 30), Telefon = "05423334455", Adres = "Çaydaçıra Mah. Elazığ", KayitTarihi = baslangic, AylikGelir = 85000 };
    var fatma = new Musteri { TcKimlikNo = "78901234562", Ad = "Fatma", Soyad = "Arslan", DogumTarihi = new DateOnly(1979, 6, 18), Telefon = "05445556677", KayitTarihi = baslangic, AylikGelir = 40000 };

    // ---------- Hesaplar ----------
    var zeynepVadesiz = new VadesizHesap { Iban = Iban(10), Musteri = zeynep, Sube = merkez, AcilisTarihi = baslangic };
    var aliVadesiz = new VadesizHesap { Iban = Iban(11), Musteri = aliCan, Sube = merkez, AcilisTarihi = baslangic };
    var aliDolar = new VadesizHesap { Iban = Iban(12), Musteri = aliCan, Sube = merkez, ParaBirimi = ParaBirimi.USD, AcilisTarihi = baslangic };
    var elifVadesiz = new VadesizHesap { Iban = Iban(13), Musteri = elif, Sube = universite, AcilisTarihi = baslangic };
    var hasanVadesiz = new VadesizHesap { Iban = Iban(14), Musteri = hasan, Sube = merkez, AcilisTarihi = baslangic };
    var hasanVadeli = new VadeliHesap { Iban = Iban(15), Musteri = hasan, Sube = merkez, AcilisTarihi = baslangic, FaizOrani = 42.5m, VadeBitisTarihi = DateOnly.FromDateTime(DateTime.Today.AddMonths(2)) };
    var fatmaVadesiz = new VadesizHesap { Iban = Iban(16), Musteri = fatma, Sube = universite, AcilisTarihi = baslangic };
    var fatmaEuro = new VadesizHesap { Iban = Iban(17), Musteri = fatma, Sube = universite, ParaBirimi = ParaBirimi.EUR, AcilisTarihi = baslangic };

    db.Hesaplar.AddRange(zeynepVadesiz, aliVadesiz, aliDolar, elifVadesiz, hasanVadesiz, hasanVadeli, fatmaVadesiz, fatmaEuro);

    // ---------- İşlemler için yardımcılar ----------
    void Yatir(Hesap h, decimal tutar, int gunOnce, string? aciklama, Personel p)
    {
        h.ParaYatir(tutar);
        db.Islemler.Add(new Islem { IslemTuru = IslemTuru.ParaYatirma, Tutar = tutar, Hesap = h, Personel = p, IslemTarihi = DateTime.Now.AddDays(-gunOnce), Aciklama = aciklama });
    }

    void Cek(Hesap h, decimal tutar, int gunOnce, string? aciklama, Personel p)
    {
        h.ParaCek(tutar);
        db.Islemler.Add(new Islem { IslemTuru = IslemTuru.ParaCekme, Tutar = tutar, Hesap = h, Personel = p, IslemTarihi = DateTime.Now.AddDays(-gunOnce), Aciklama = aciklama });
    }

    void Havale(Hesap gonderen, Hesap alici, decimal tutar, int gunOnce, string? aciklama, Personel p)
    {
        gonderen.ParaCek(tutar);
        alici.ParaYatir(tutar);
        db.Islemler.Add(new Islem { IslemTuru = IslemTuru.Havale, Tutar = tutar, Hesap = gonderen, KarsiHesap = alici, Personel = p, IslemTarihi = DateTime.Now.AddDays(-gunOnce), Aciklama = aciklama });
    }

    // ---------- Son 3 ayın işlemleri (eskiden yeniye) ----------
    Yatir(zeynepVadesiz, 28_000m, 90, "Maaş", gise);
    Havale(zeynepVadesiz, hasanVadesiz, 9_000m, 88, "Kira", gise);
    Yatir(aliVadesiz, 45_000m, 85, "Maaş", gise);
    Cek(aliVadesiz, 5_000m, 80, "Nakit çekim", gise);
    Yatir(elifVadesiz, 3_500m, 75, "Burs", gise);
    Yatir(hasanVadesiz, 60_000m, 70, "Emekli ikramiyesi", yonetici);
    Yatir(hasanVadeli, 150_000m, 70, "Vadeli mevduat", yonetici);
    Yatir(zeynepVadesiz, 28_000m, 60, "Maaş", gise);
    Havale(zeynepVadesiz, hasanVadesiz, 9_000m, 58, "Kira", gise);
    Yatir(aliDolar, 2_000m, 55, "Döviz alımı", gise);
    Cek(elifVadesiz, 1_200m, 45, "Kitap ve kırtasiye", gise);
    Yatir(zeynepVadesiz, 28_000m, 30, "Maaş", gise);
    Havale(zeynepVadesiz, hasanVadesiz, 9_000m, 28, "Kira", gise);
    Yatir(fatmaEuro, 1_500m, 25, "Döviz alımı", gise);
    Yatir(fatmaVadesiz, 15_000m, 20, "Maaş", gise);
    Havale(fatmaVadesiz, elifVadesiz, 2_000m, 15, "Harçlık", gise);
    Cek(aliVadesiz, 12_000m, 10, "Araç taksidi", gise);
    Cek(zeynepVadesiz, 3_000m, 5, "Nakit çekim", gise);
    Yatir(elifVadesiz, 3_500m, 2, "Burs", gise);

    db.SaveChanges();
    Console.WriteLine("Demo verileri eklendi: 5 müşteri, 8 hesap, 19 işlem.");
}