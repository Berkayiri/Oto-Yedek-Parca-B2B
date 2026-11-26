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
