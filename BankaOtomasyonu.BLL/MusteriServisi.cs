using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class MusteriServisi
{
    private readonly IRepository<Musteri> _repo = new Repository<Musteri>();

    public List<Musteri> TumunuGetir()
    {
        return _repo.TumunuGetir()
                    .OrderBy(m => m.Ad)
                    .ThenBy(m => m.Soyad)
                    .ToList();
    }

    public void Kaydet(Musteri musteri)
    {
        Dogrula(musteri);

        using (var db = new BankaContext())
        {
            bool tcKullaniliyor = db.Musteriler.Any(m => m.TcKimlikNo == musteri.TcKimlikNo && m.Id != musteri.Id);
            if (tcKullaniliyor)
                throw new InvalidOperationException("Bu TC kimlik numarasıyla kayıtlı bir müşteri zaten var.");
        }

        try
        {
            if (musteri.Id == 0)
                _repo.Ekle(musteri);
            else
                _repo.Guncelle(musteri);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Müşteri kaydedilemedi. Lütfen tekrar deneyin.", ex);
        }
    }

    public string Sil(int musteriId)
    {
        using var db = new BankaContext();

        Musteri musteri = db.Musteriler.Find(musteriId)
            ?? throw new InvalidOperationException("Müşteri bulunamadı.");

        bool hesabiVar = db.Hesaplar.Any(h => h.MusteriId == musteriId);

        if (hesabiVar)
        {
            musteri.AktifMi = false;
            db.SaveChanges();
            return "Müşterinin hesapları olduğu için silinmedi, pasife alındı.";
        }

        db.Musteriler.Remove(musteri);
        db.SaveChanges();
        return "Müşteri silindi.";
    }

    private static void Dogrula(Musteri m)
    {
        if (string.IsNullOrWhiteSpace(m.Ad))
            throw new ArgumentException("Ad boş bırakılamaz.");

        if (string.IsNullOrWhiteSpace(m.Soyad))
            throw new ArgumentException("Soyad boş bırakılamaz.");

        if (string.IsNullOrWhiteSpace(m.Telefon))
            throw new ArgumentException("Telefon boş bırakılamaz.");

        if (m.Yas < 18)
            throw new ArgumentException("Müşteri 18 yaşından küçük olamaz.");
    }
}