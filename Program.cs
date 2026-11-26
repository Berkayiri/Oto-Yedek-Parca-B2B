using System.Diagnostics;
using System.Globalization;

namespace OtoParcaB2B;

internal static class Program
{
    [STAThread] 
    private static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
        ApplicationConfiguration.Initialize();

        try
        {
         
            using (var db = new AppDbContext())
            {
                Seeder.Seed(db);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(
                "Uygulama başlatılamadı. Başlangıç verileri veritabanına yüklenemedi.\n\n" +
                "SQL Server hizmetinin çalıştığını, appsettings.json bağlantı bilgisini " +
                "ve mevcut migration'ların veritabanına uygulanmış olduğunu kontrol edin.",
                "Başlangıç hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new FrmUrunler());
    }
}
