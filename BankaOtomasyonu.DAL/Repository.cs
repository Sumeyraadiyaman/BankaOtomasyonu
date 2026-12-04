using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.DAL;

public class Repository<T> : IRepository<T> where T : class
{
    public List<T> TumunuGetir()
    {
        using var db = new BankaContext();
        return db.Set<T>().AsNoTracking().ToList();
    }

    public T? IdIleGetir(int id)
    {
        using var db = new BankaContext();
        return db.Set<T>().Find(id);
    }

    public void Ekle(T entity)
    {
        using var db = new BankaContext();
        db.Set<T>().Add(entity);
        db.SaveChanges();
    }

    public void Guncelle(T entity)
    {
        using var db = new BankaContext();
        db.Set<T>().Update(entity);
        db.SaveChanges();
    }

    public void Sil(T entity)
    {
        using var db = new BankaContext();
        db.Set<T>().Remove(entity);
        db.SaveChanges();
    }
}