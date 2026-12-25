using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Globalization;

namespace OtoParcaB2B;

/// <summary>
/// Programın başladığı yer. Sırasıyla: veritabanını hazırlar, ilk açılışsa kurulum penceresini,
/// sonra giriş penceresini ve en son ana pencereyi açar.
/// </summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = turkce;
        Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = turkce;
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => BeklenmeyenHata(e.Exception);

        bool ilkKurulum;
        try
        {
            using var db = new AppDbContext();
            db.Database.Migrate(); // Veritabanı yoksa oluşturur, eskiyse günceller
            ilkKurulum = new KullaniciServisi(db).HicKullaniciYok();
        }
        catch (Exception ex)
        {
            HataYaz(ex);
            MessageBox.Show(
                "Veritabanına bağlanılamadı.\n\nSQL Server hizmetinin çalıştığını ve appsettings.json " +
                "dosyasındaki bağlantı bilgisini kontrol edin.",
                "Başlangıç hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (ilkKurulum)
        {
            using var kurulum = new FrmIlkKurulum();
            if (kurulum.ShowDialog() != DialogResult.OK)
                return;
        }

        // Oturum kapatılınca program kapanmaz, yeniden giriş ekranına dönülür.
        while (true)
        {
            using (var giris = new FrmGiris())
                if (giris.ShowDialog() != DialogResult.OK)
                    return;

            using var ana = new FrmAna();
            Application.Run(ana);
            Oturum.Aktif = null;
            if (!ana.OturumKapatildi)
                return;
        }
    }

    private static void BeklenmeyenHata(Exception ex)
    {
        HataYaz(ex);
        MessageBox.Show("Beklenmeyen bir hata oluştu. Yaptığınız işlemi tekrar deneyin.\n\nAyrıntı hata.log dosyasına yazıldı.",
            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Hataları programın klasöründeki hata.log dosyasına yazar.</summary>
    internal static void HataYaz(Exception ex)
    {
        Debug.WriteLine(ex);
        try
        {
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "hata.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {ex}\n\n");
        }
        catch (Exception yazmaHatasi) when (yazmaHatasi is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine(yazmaHatasi);
        }
    }
}
