using System.Text;
using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class MusteriAnaliziServisi
{
    private readonly IYapayZekaServisi _yapayZeka;
    private readonly UrunOneriServisi _urunOneri = new();

    public MusteriAnaliziServisi(IYapayZekaServisi yapayZeka)
    {
        _yapayZeka = yapayZeka;
    }

    private const string SistemTalimati = """
        Sen bir Türk bankasında çalışan deneyimli bir müşteri temsilcisi asistanısın.
        Sana bir müşterinin hesap ve işlem bilgileri verilecek.
        Kurallar:
        - Sadece Türkçe yaz.
        - Sadece verilen bilgilere dayan, bilgi uydurma.
        - Seçenek sunma, tek bir değerlendirme yaz.
        - Markdown, yıldız işareti veya emoji kullanma.
        - Tarihleri, verilen "Bugünün tarihi" bilgisine göre yorumla.
        - Bakiyeleri ve tutarları yorumunda somut olarak kullan.
        - Öneri bölümünde "şartlarını sağladığı ürünler" listesindeki her ürün için, müşterinin verilerine dayanan bir cümle yaz. Listede olmayan bir ürünü asla önerme.
        - Liste boşsa ürün önerme, hesap kullanımıyla ilgili somut bir tavsiye ver.
        - Cevabın tam olarak şu üç başlıktan oluşsun, her başlığın altında en fazla 2 cümle olsun (Öneri başlığı hariç):
        Genel Durum:
        Dikkat Çeken Noktalar:
        Öneri:
        """;

    public async Task<string> AnalizEtAsync(int musteriId)
    {
        string veri = VeriMetniOlustur(musteriId);
        return await _yapayZeka.SorAsync(SistemTalimati, veri);
    }

    public string VeriMetniOlustur(int musteriId)
    {
        using var db = new BankaContext();

        Musteri musteri = db.Musteriler.AsNoTracking().FirstOrDefault(m => m.Id == musteriId)
            ?? throw new InvalidOperationException("Müşteri bulunamadı.");

        List<Hesap> hesaplar = db.Hesaplar.AsNoTracking().Where(h => h.MusteriId == musteriId).ToList();
        List<int> hesapIdler = hesaplar.Select(h => h.Id).ToList();

        List<Islem> islemler = db.Islemler.AsNoTracking()
            .Where(i => hesapIdler.Contains(i.HesapId)
                     || (i.KarsiHesapId != null && hesapIdler.Contains(i.KarsiHesapId.Value)))
            .OrderByDescending(i => i.IslemTarihi)
            .Take(20)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"Bugünün tarihi: {DateTime.Today:dd.MM.yyyy}");
        sb.AppendLine($"Müşteri: {musteri.AdSoyad}, Yaş: {musteri.Yas}, Müşteri olma tarihi: {musteri.KayitTarihi:dd.MM.yyyy}, Durum: {(musteri.AktifMi ? "Aktif" : "Pasif")}");
        sb.AppendLine($"Aylık gelir: {musteri.AylikGelir:N2} TRY");
        sb.AppendLine();

        sb.AppendLine("Hesaplar:");
        if (hesaplar.Count == 0)
            sb.AppendLine("- Müşterinin hesabı yok.");

        foreach (Hesap h in hesaplar)
        {
            string ek = h is VadeliHesap v
                ? $", faiz oranı %{v.FaizOrani:N2}, vade bitişi {v.VadeBitisTarihi:dd.MM.yyyy}"
                : "";
            sb.AppendLine($"- {h.HesapTuruAdi} hesap, bakiye {h.Bakiye:N2} {h.ParaBirimi}{ek}, {(h.AktifMi ? "açık" : "kapalı")}");
        }
        sb.AppendLine();

        sb.AppendLine("Son işlemler (en yeniden en eskiye):");
        if (islemler.Count == 0)
            sb.AppendLine("- Hiç işlem yok.");

        foreach (Islem i in islemler)
        {
            bool gidenMi = hesapIdler.Contains(i.HesapId);
            int benimHesabim = gidenMi ? i.HesapId : i.KarsiHesapId!.Value;
            ParaBirimi birim = hesaplar.First(h => h.Id == benimHesabim).ParaBirimi;

            string tur = i.IslemTuru switch
            {
                IslemTuru.ParaYatirma => "para yatırma",
                IslemTuru.ParaCekme => "para çekme",
                IslemTuru.Eft => $"giden EFT (başka bankaya, alıcı: {i.AliciAdSoyad})",
                _ => gidenMi ? "giden havale" : "gelen havale"
            };

            string aciklama = string.IsNullOrEmpty(i.Aciklama) ? "" : $", açıklama: {i.Aciklama}";
            sb.AppendLine($"- {i.IslemTarihi:dd.MM.yyyy}: {tur}, {i.Tutar:N2} {birim}{aciklama}");
        }
        sb.AppendLine();
        sb.AppendLine("Kural motoruna göre müşterinin şartlarını sağladığı ürünler:");

        List<Urun> uygunUrunler = _urunOneri.UygunUrunleriGetir(musteriId);
        if (uygunUrunler.Count == 0)
            sb.AppendLine("- Şartları sağlanan ürün yok.");

        foreach (Urun u in uygunUrunler)
            sb.AppendLine($"- {u.Ad}: {u.Aciklama}");
        return sb.ToString();
    }
}