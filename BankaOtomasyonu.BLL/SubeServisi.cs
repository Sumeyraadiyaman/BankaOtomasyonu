using BankaOtomasyonu.DAL;
using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.BLL;

public class SubeServisi
{
    private readonly IRepository<Sube> _repo = new Repository<Sube>();

    public List<Sube> TumunuGetir()
    {
        return _repo.TumunuGetir().OrderBy(s => s.SubeKodu).ToList();
    }

    public void Kaydet(Sube sube)
    {
        if (string.IsNullOrWhiteSpace(sube.SubeAdi))
            throw new ArgumentException("Şube adı boş bırakılamaz.");

        if (string.IsNullOrWhiteSpace(sube.Sehir))
            throw new ArgumentException("Şehir boş bırakılamaz.");

        using (var db = new BankaContext())
        {
            bool kodKullaniliyor = db.Subeler.Any(s => s.SubeKodu == sube.SubeKodu && s.Id != sube.Id);
            if (kodKullaniliyor)
                throw new InvalidOperationException("Bu şube koduyla kayıtlı bir şube zaten var.");
        }

        try
        {
            if (sube.Id == 0)
                _repo.Ekle(sube);
            else
                _repo.Guncelle(sube);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Şube kaydedilemedi. Lütfen tekrar deneyin.", ex);
        }
    }

    public void Sil(int subeId)
    {
        using var db = new BankaContext();

        Sube sube = db.Subeler.Find(subeId)
            ?? throw new InvalidOperationException("Şube bulunamadı.");

        bool bagliKayitVar = db.Hesaplar.Any(h => h.SubeId == subeId)
                          || db.Personeller.Any(p => p.SubeId == subeId);

        if (bagliKayitVar)
            throw new InvalidOperationException("Hesabı veya personeli olan şube silinemez.");

        db.Subeler.Remove(sube);
        db.SaveChanges();
    }
}