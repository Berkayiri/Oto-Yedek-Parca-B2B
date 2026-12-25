using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B.Tests;

/// <summary>Her test için bellekte sıfırdan, birbirinden bağımsız bir veritabanı oluşturur.</summary>
internal static class TestVeritabani
{
    internal static AppDbContext Bos() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    internal static AppDbContext Olustur()
    {
        var db = Bos();
        var marka = new Marka { Id = 1, Ad = "Test marka" };
        db.Bayiler.Add(new Bayi { Id = 1, BayiKodu = "BAYI-1", Unvan = "Test bayi", IskontoOrani = 10m, RiskLimiti = 10_000m });
        db.Urunler.AddRange(
            new Urun { Id = 1, UrunKodu = "U-1", Ad = "Filtre", Fiyat = 100m, Stok = 10, Marka = marka, OemNo = "03N 115-562" },
            new Urun { Id = 2, UrunKodu = "U-2", Ad = "Buji", Fiyat = 50m, Stok = 5, Marka = marka });
        db.SaveChanges();
        db.ChangeTracker.Clear();
        return db;
    }
}
