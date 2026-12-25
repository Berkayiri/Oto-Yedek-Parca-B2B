using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Veritabanının tamamını tek bir .bak dosyasına yedekler.</summary>
public class YedekServisi(AppDbContext db)
{
    /// <summary>
    /// Yedek, SQL Server'ın kendi yedek klasörüne yazılır. SQL Server hizmeti kullanıcının
    /// belgeler klasörüne yazamayabildiği için klasörü SQL Server'a soruyoruz.
    /// </summary>
    public string YedekAl()
    {
        if (Oturum.Aktif?.Rol != KullaniciRolu.Yonetici)
            throw new IslemUyarisi("Yedek almak için yönetici olmalısınız.");
        string veritabani = db.Database.GetDbConnection().Database;
        string klasor = db.Database
            .SqlQueryRaw<string>("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(400)) AS [Value]")
            .AsEnumerable().FirstOrDefault() ?? throw new IslemUyarisi("SQL Server yedek klasörü bulunamadı.");
        string yol = Path.Combine(klasor, $"{veritabani}_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

        db.Database.SetCommandTimeout(300);
        db.Database.ExecuteSqlRaw("DECLARE @ad sysname = DB_NAME(); BACKUP DATABASE @ad TO DISK = @yol WITH INIT, CHECKSUM",
            new SqlParameter("@yol", yol));
        IslemGecmisi.Ekle(db, "Yedek", $"Yedek alındı: {Path.GetFileName(yol)}");
        db.SaveChanges();
        return yol;
    }
}
