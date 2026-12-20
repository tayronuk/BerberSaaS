using BerberSaaS.Models;
using Microsoft.EntityFrameworkCore;

namespace BerberSaaS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Berber> Berberler { get; set; }
        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<Randevu> Randevular { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aynı personele aynı saatte iki randevu yazılamaz; iptal edilen saat tekrar alınabilir.
            modelBuilder.Entity<Randevu>()
                .HasIndex(r => new { r.PersonelId, r.RandevuTarihi, r.RandevuSaati })
                .IsUnique()
                .HasFilter("[Durum] <> N'İptal Edildi'");

            modelBuilder.Entity<Musteri>().HasIndex(m => m.Telefon).IsUnique();

            modelBuilder.Entity<Randevu>()
                .HasOne(r => r.Hizmet)
                .WithMany()
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Randevu>()
                .HasOne(r => r.Personel)
                .WithMany()
                .HasForeignKey(r => r.PersonelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Randevu>()
                .HasOne(r => r.Musteri)
                .WithMany(m => m.Randevular)
                .HasForeignKey(r => r.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}