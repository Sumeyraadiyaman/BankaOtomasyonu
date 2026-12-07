using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class UrunOneriServisi
{
    public List<Urun> UygunUrunleriGetir(int musteriId)
    {
        using var db = new BankaContext();

        var musteri = db.Musteriler
            .Include(m => m.Hesaplar)
            .FirstOrDefault(m => m.Id == musteriId)
            ?? throw new ArgumentException("Müşteri bulunamadı.");

        if (!musteri.AktifMi)
            return new List<Urun>();

        var aktifHesaplar = musteri.Hesaplar.Where(h => h.AktifMi).ToList();

        decimal toplamBakiye = aktifHesaplar
            .Where(h => h.ParaBirimi == ParaBirimi.TRY)
            .Sum(h => h.Bakiye);

        bool vadelisiVar = aktifHesaplar.Any(h => h is VadeliHesap);
        bool dovizHesabiVar = aktifHesaplar.Any(h => h.ParaBirimi != ParaBirimi.TRY);

        var urunler = db.Urunler.Where(u => u.AktifMi).ToList();

        return urunler
            .Where(u => musteri.Yas >= u.MinimumYas)
            .Where(u => musteri.AylikGelir >= u.MinimumAylikGelir)
            .Where(u => toplamBakiye >= u.MinimumToplamBakiye)
            .Where(u => !(u.Kategori == UrunKategorisi.Mevduat && vadelisiVar))
            .Where(u => !(u.Kategori == UrunKategorisi.Doviz && dovizHesabiVar))
            .GroupBy(u => u.Kategori)
            .Select(g => g.OrderByDescending(u => u.MinimumAylikGelir).First())
            .ToList();
    }
}