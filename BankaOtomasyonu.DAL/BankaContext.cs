using BankaOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaOtomasyonu.DAL;

public class BankaContext : DbContext
{
    public DbSet<Sube> Subeler { get; set; } = null!;
    public DbSet<Musteri> Musteriler { get; set; } = null!;
    public DbSet<Hesap> Hesaplar { get; set; } = null!;
    public DbSet<Islem> Islemler { get; set; } = null!;
    public DbSet<Personel> Personeller { get; set; } = null!;
    public DbSet<Urun> Urunler { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        string? baglanti = Environment.GetEnvironmentVariable("BANKA_DB");

        if (string.IsNullOrWhiteSpace(baglanti))
            throw new InvalidOperationException("BANKA_DB ortam değişkeni bulunamadı. README'deki kurulum adımlarına bakın.");

        optionsBuilder.UseSqlServer(baglanti);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Subeler ----------
        modelBuilder.Entity<Sube>(e =>
        {
            e.Property(s => s.SubeKodu).HasMaxLength(4);
            e.HasIndex(s => s.SubeKodu).IsUnique();
            e.Property(s => s.SubeAdi).HasMaxLength(100);
            e.Property(s => s.Sehir).HasMaxLength(50);
            e.Property(s => s.Adres).HasMaxLength(250);
            e.Property(s => s.Telefon).HasMaxLength(15);
        });

        // ---------- Musteriler ----------
        modelBuilder.Entity<Musteri>(e =>
        {
            e.Property(m => m.TcKimlikNo).HasMaxLength(11);
            e.HasIndex(m => m.TcKimlikNo).IsUnique();
            e.Property(m => m.Ad).HasMaxLength(50);
            e.Property(m => m.Soyad).HasMaxLength(50);
            e.Property(m => m.Telefon).HasMaxLength(15);
            e.Property(m => m.Eposta).HasMaxLength(100);
            e.Property(m => m.Adres).HasMaxLength(250);
            e.Property(m => m.AylikGelir).HasPrecision(18, 2);
        });

        // ---------- Personeller ----------
        modelBuilder.Entity<Personel>(e =>
        {
            e.Property(p => p.KullaniciAdi).HasMaxLength(50);
            e.HasIndex(p => p.KullaniciAdi).IsUnique();
            e.Property(p => p.SifreHash).HasMaxLength(255);
            e.Property(p => p.Ad).HasMaxLength(50);
            e.Property(p => p.Soyad).HasMaxLength(50);
            e.Property(p => p.Rol).HasConversion<string>().HasMaxLength(20);

            e.HasOne(p => p.Sube)
             .WithMany(s => s.Personeller)
             .HasForeignKey(p => p.SubeId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Hesaplar ----------
        modelBuilder.Entity<Hesap>(e =>
        {
            e.HasDiscriminator<string>("HesapTuru")
             .HasValue<VadesizHesap>("Vadesiz")
             .HasValue<VadeliHesap>("Vadeli");
            e.Property("HesapTuru").HasMaxLength(20);

            e.Property(h => h.Iban).HasMaxLength(26);
            e.HasIndex(h => h.Iban).IsUnique();
            e.Property(h => h.Bakiye).HasPrecision(18, 2);
            e.Property(h => h.ParaBirimi).HasConversion<string>().HasMaxLength(3);

            e.HasOne(h => h.Musteri)
             .WithMany(m => m.Hesaplar)
             .HasForeignKey(h => h.MusteriId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(h => h.Sube)
             .WithMany(s => s.Hesaplar)
             .HasForeignKey(h => h.SubeId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VadeliHesap>()
            .Property(v => v.FaizOrani).HasPrecision(5, 2);

        // ---------- Islemler ----------
        modelBuilder.Entity<Islem>(e =>
        {
            e.Property(i => i.IslemTuru).HasConversion<string>().HasMaxLength(20);
            e.Property(i => i.Tutar).HasPrecision(18, 2);
            e.Property(i => i.Aciklama).HasMaxLength(250);
            e.Property(i => i.AliciIban).HasMaxLength(26);
            e.Property(i => i.AliciAdSoyad).HasMaxLength(100);
            e.Property(i => i.Masraf).HasPrecision(18, 2);

            e.HasOne(i => i.Hesap)
             .WithMany()
             .HasForeignKey(i => i.HesapId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(i => i.KarsiHesap)
             .WithMany()
             .HasForeignKey(i => i.KarsiHesapId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(i => i.Personel)
             .WithMany()
             .HasForeignKey(i => i.PersonelId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Urunler ----------
        modelBuilder.Entity<Urun>(e =>
        {
            e.Property(u => u.Ad).HasMaxLength(100);
            e.Property(u => u.Kategori).HasConversion<string>().HasMaxLength(20);
            e.Property(u => u.Aciklama).HasMaxLength(250);
            e.Property(u => u.MinimumAylikGelir).HasPrecision(18, 2);
            e.Property(u => u.MinimumToplamBakiye).HasPrecision(18, 2);

            e.HasData(
                new Urun { Id = 1, Ad = "Kernel Classic Kart", Kategori = UrunKategorisi.KrediKarti, Aciklama = "Günlük harcamalar için aidatsız kredi kartı.", MinimumYas = 18, MinimumAylikGelir = 10000, MinimumToplamBakiye = 0 },
                new Urun { Id = 2, Ad = "Kernel Gold Kart", Kategori = UrunKategorisi.KrediKarti, Aciklama = "Yüksek limit ve market/akaryakıtta puan kazancı.", MinimumYas = 21, MinimumAylikGelir = 25000, MinimumToplamBakiye = 0 },
                new Urun { Id = 3, Ad = "Kernel Platinum Kart", Kategori = UrunKategorisi.KrediKarti, Aciklama = "Havalimanı salonu, seyahat sigortası ve en yüksek limit.", MinimumYas = 25, MinimumAylikGelir = 50000, MinimumToplamBakiye = 50000 },
                new Urun { Id = 4, Ad = "İhtiyaç Kredisi", Kategori = UrunKategorisi.Kredi, Aciklama = "12-36 ay vadeli, sabit faizli ihtiyaç kredisi.", MinimumYas = 21, MinimumAylikGelir = 20000, MinimumToplamBakiye = 0 },
                new Urun { Id = 5, Ad = "Konut Kredisi", Kategori = UrunKategorisi.Kredi, Aciklama = "120 aya kadar vade, peşinat birikimi olan müşteriler için.", MinimumYas = 25, MinimumAylikGelir = 60000, MinimumToplamBakiye = 100000 },
                new Urun { Id = 6, Ad = "Kernel Vadeli Mevduat", Kategori = UrunKategorisi.Mevduat, Aciklama = "Atıl bakiyeyi faizle değerlendiren vadeli hesap.", MinimumYas = 18, MinimumAylikGelir = 0, MinimumToplamBakiye = 10000 },
                new Urun { Id = 7, Ad = "Döviz Hesabı", Kategori = UrunKategorisi.Doviz, Aciklama = "USD/EUR ile birikim yaparak kur riskine karşı koruma.", MinimumYas = 18, MinimumAylikGelir = 0, MinimumToplamBakiye = 25000 }
            );
        });
    }
}
