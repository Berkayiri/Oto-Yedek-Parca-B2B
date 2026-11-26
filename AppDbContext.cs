using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace OtoParcaB2B
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Bayi> Bayiler { get; set; }
        public DbSet<Marka> Markalar { get; set; }
        public DbSet<Urun> Urunler { get; set; }

        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisKalemi> SiparisKalemleri { get; set; }

        public DbSet<StokHareketi> StokHareketleri { get; set; }

        public DbSet<CariHareket> CariHareketler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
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

            
            optionsBuilder.UseSqlServer(config.GetConnectionString("OtoParcaDb"));
        }
    }
}
