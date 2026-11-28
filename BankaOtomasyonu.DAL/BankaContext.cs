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
    }
}