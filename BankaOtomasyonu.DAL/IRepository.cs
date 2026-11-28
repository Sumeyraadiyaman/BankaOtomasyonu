namespace BankaOtomasyonu.DAL;

public interface IRepository<T> where T : class
{
    List<T> TumunuGetir();
    T? IdIleGetir(int id);
    void Ekle(T entity);
    void Guncelle(T entity);
    void Sil(T entity);
}