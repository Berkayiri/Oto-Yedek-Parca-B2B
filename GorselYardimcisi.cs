using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace OtoParcaB2B;

/// <summary>
/// Ürün görsellerini yükleyen, eksik olanlar için "Görsel yok" yer tutucusu üreten
/// ve seeder ürünleri için Resources/Gorseller altında kodla PNG görsel oluşturan yardımcı sınıf.
/// </summary>
public static class GorselYardimcisi
{
    private static readonly Color[] KartRenkleri =
    [
        Color.FromArgb(30, 58, 95),
        Color.FromArgb(44, 82, 130),
        Color.FromArgb(180, 83, 9),
        Color.FromArgb(22, 101, 52),
        Color.FromArgb(91, 33, 182),
        Color.FromArgb(153, 27, 27),
        Color.FromArgb(15, 118, 110),
        Color.FromArgb(55, 65, 81)
    ];

    /// <summary>
    /// Bir ürün için Resources/Gorseller klasöründe basit, okunaklı renkli PNG yer tutucu oluşturur
    /// ve göreli yolu döndürür. Dosya zaten varsa tekrar yazmaz.
    /// </summary>
    public static string YerTutucuGorselUret(string urunKodu, string urunAdi, string markaAdi)
    {
        string guvenliAd = string.Concat(urunKodu.Select(c => char.IsLetterOrDigit(c) || c == '-' ? c : '_'));
        string goreliYol = Path.Combine("Resources", "Gorseller", $"{guvenliAd}.png");

        // Çalışma dizini (bin/Debug/...) için tam yol
        string calismaTamYol = Path.Combine(AppContext.BaseDirectory, goreliYol);
        GorselDosyasiniYaz(calismaTamYol, urunKodu, urunAdi, markaAdi);

        // Geliştirme sırasında proje kökündeki Resources/Gorseller klasörüne de kopyala
        string? projeKoku = ProjeKokunuBul();
        if (projeKoku != null)
        {
            string projeTamYol = Path.Combine(projeKoku, goreliYol);
            GorselDosyasiniYaz(projeTamYol, urunKodu, urunAdi, markaAdi);
        }

        return goreliYol;
    }

    private static void GorselDosyasiniYaz(string tamYol, string urunKodu, string urunAdi, string markaAdi)
    {
        if (File.Exists(tamYol))
            return;

        string? klasor = Path.GetDirectoryName(tamYol);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        int renkIndex = Math.Abs(urunKodu.GetHashCode()) % KartRenkleri.Length;
        Color ana = KartRenkleri[renkIndex];
        Color acik = ControlPaint.Light(ana, 0.25f);

        using var bmp = new Bitmap(220, 160);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // Degrade arka plan
        using (var firca = new LinearGradientBrush(new Rectangle(0, 0, 220, 160), ana, acik, 45f))
            g.FillRectangle(firca, 0, 0, 220, 160);

        // Üst şerit (Marka ve Parça Kodu)
        using (var ustFirca = new SolidBrush(Color.FromArgb(65, 0, 0, 0)))
            g.FillRectangle(ustFirca, 0, 0, 220, 34);

        using var kodFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        using var adFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var altFont = new Font("Segoe UI", 8f, FontStyle.Regular);
        using var beyaz = new SolidBrush(Color.White);
        using var solukBeyaz = new SolidBrush(Color.FromArgb(220, 255, 255, 255));

        g.DrawString(urunKodu, kodFont, beyaz, new PointF(10, 9));
        var markaFormat = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString(markaAdi, altFont, solukBeyaz, new RectangleF(10, 10, 200, 20), markaFormat);

        // Ortada ürün adı
        var ortaFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        g.DrawString(urunAdi, adFont, beyaz, new RectangleF(12, 40, 196, 92), ortaFormat);

        // Alt ince vurgu çizgisi
        using (var vurgu = new SolidBrush(Tema.Vurgu))
            g.FillRectangle(vurgu, 0, 152, 220, 8);

        bmp.Save(tamYol, ImageFormat.Png);
    }

    /// <summary>
    /// Verilen ürün görselini dosya kilitlemeden yükler; dosya yoksa şık bir "Görsel yok" yer tutucu döndürür.
    /// </summary>
    public static Image UrunGorseliYukle(string? gorselYolu, int genislik = 88, int yukseklik = 66)
    {
        string? tamYol = GorselTamYolunuBul(gorselYolu);
        if (tamYol != null)
        {
            try
            {
                using var fs = new FileStream(tamYol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var ham = Image.FromStream(fs);
                return Olcekle(ham, genislik, yukseklik);
            }
            catch
            {
                // Bozuk dosya olursa yer tutucuya düş.
            }
        }

        return GorselYokOlustur(genislik, yukseklik);
    }

    private static string? GorselTamYolunuBul(string? gorselYolu)
    {
        if (string.IsNullOrWhiteSpace(gorselYolu))
            return null;
        if (Path.IsPathRooted(gorselYolu) && File.Exists(gorselYolu))
            return gorselYolu;

        string calismaYolu = Path.Combine(AppContext.BaseDirectory, gorselYolu);
        if (File.Exists(calismaYolu))
            return calismaYolu;

        string? projeKoku = ProjeKokunuBul();
        if (projeKoku != null)
        {
            string projeYolu = Path.Combine(projeKoku, gorselYolu);
            if (File.Exists(projeYolu))
                return projeYolu;
        }
        return null;
    }

    private static Bitmap Olcekle(Image kaynak, int genislik, int yukseklik)
    {
        var hedef = new Bitmap(genislik, yukseklik);
        using var g = Graphics.FromImage(hedef);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(kaynak, 0, 0, genislik, yukseklik);
        return hedef;
    }

    /// <summary>
    /// Görseli olmayan ürünler için şık bir "Görsel yok" yer tutucu görseli üretir.
    /// </summary>
    public static Bitmap GorselYokOlustur(int genislik = 88, int yukseklik = 66)
    {
        var bmp = new Bitmap(genislik, yukseklik);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Tema.GriAcik);

        using var cerceve = new Pen(Tema.Kenarlik, 1.5f) { DashStyle = DashStyle.Dash };
        g.DrawRectangle(cerceve, 2, 2, genislik - 5, yukseklik - 5);

        using var yaziFont = new Font("Segoe UI", 8f, FontStyle.Italic);
        using var firca = new SolidBrush(Tema.SolukMetin);
        var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString("Görsel yok", yaziFont, firca, new RectangleF(4, 4, genislik - 8, yukseklik - 8), format);
        return bmp;
    }

    private static string? ProjeKokunuBul()
    {
        var dizin = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 6 && dizin != null; i++)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "OtoParcaB2B.csproj")))
                return dizin.FullName;
            dizin = dizin.Parent;
        }
        return null;
    }
}
