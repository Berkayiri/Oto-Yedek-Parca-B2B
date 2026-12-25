using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace OtoParcaB2B
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Bayi> Bayiler { get; set; }
        public DbSet<IskontoGrubu> IskontoGruplari { get; set; }
        public DbSet<Kampanya> Kampanyalar { get; set; }
        public DbSet<KampanyaUrun> KampanyaUrunler { get; set; }
        public DbSet<Marka> Markalar { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<AracMarka> AracMarkalari { get; set; }
        public DbSet<AracModel> AracModelleri { get; set; }
        public DbSet<UrunArac> UrunAraclar { get; set; }

        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisKalemi> SiparisKalemleri { get; set; }

        public DbSet<StokHareketi> StokHareketleri { get; set; }

        public DbSet<CariHareket> CariHareketler { get; set; }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<FirmaAyari> FirmaAyarlari { get; set; }
        public DbSet<IslemKaydi> IslemKayitlari { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bayi>()
                .HasOne(b => b.IskontoGrubu)
                .WithMany(g => g.Bayiler)
                .HasForeignKey(b => b.IskontoGrubuId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Urun>().HasIndex(u => u.UrunKodu).IsUnique();
            modelBuilder.Entity<Urun>().HasIndex(u => u.OemNo);
            modelBuilder.Entity<Urun>()
                .HasOne(u => u.Kategori)
                .WithMany()
                .HasForeignKey(u => u.KategoriId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<KampanyaUrun>()
                .HasOne(ku => ku.Kampanya)
                .WithMany(k => k.KampanyaUrunler)
                .HasForeignKey(ku => ku.KampanyaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<KampanyaUrun>()
                .HasOne(ku => ku.Urun)
                .WithMany()
                .HasForeignKey(ku => ku.UrunId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AracModel>()
                .HasOne(m => m.AracMarka)
                .WithMany(a => a.Modeller)
                .HasForeignKey(m => m.AracMarkaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UrunArac>()
                .HasOne(ua => ua.Urun)
                .WithMany(u => u.UrunAraclar)
                .HasForeignKey(ua => ua.UrunId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UrunArac>()
                .HasOne(ua => ua.AracModel)
                .WithMany(m => m.UrunAraclar)
                .HasForeignKey(ua => ua.AracModelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CariHareket>().HasOne(h => h.Bayi).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CariHareket>().HasOne(h => h.Siparis).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<StokHareketi>().HasOne(h => h.Urun).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<StokHareketi>().HasOne(h => h.Siparis).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Siparis>().HasOne(s => s.Bayi).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SiparisKalemi>().HasOne(k => k.Urun).WithMany().OnDelete(DeleteBehavior.Restrict);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
                return;

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            // OTOPARCA_BAGLANTI ortam değişkeni varsa (deneme veritabanı için) o kullanılır.
            string? baglanti = Environment.GetEnvironmentVariable("OTOPARCA_BAGLANTI");
            if (string.IsNullOrWhiteSpace(baglanti))
                baglanti = config.GetConnectionString("OtoParcaDb");

            optionsBuilder.UseSqlServer(baglanti);
        }
    }
}
