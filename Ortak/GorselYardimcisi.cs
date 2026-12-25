using System.Drawing.Drawing2D;

namespace OtoParcaB2B;

/// <summary>Ürün görsellerini kopyalar, yükler ve görseli olmayan ürün için yer tutucu çizer.</summary>
public static class GorselYardimcisi
{
    /// <summary>Seçilen resmi programın görsel klasörüne kopyalar ve göreli yolunu döndürür.</summary>
    public static string GorselKopyala(string kaynakYol)
    {
        using (var deneme = Image.FromFile(kaynakYol)) { } // Geçerli bir resim değilse burada hata verir
        string goreliYol = Path.Combine("Resources", "Gorseller", $"{Guid.NewGuid():N}{Path.GetExtension(kaynakYol).ToLowerInvariant()}");
        string hedef = Path.Combine(AppContext.BaseDirectory, goreliYol);
        Directory.CreateDirectory(Path.GetDirectoryName(hedef)!);
        File.Copy(kaynakYol, hedef);
        return goreliYol;
    }

    /// <summary>
    /// Verilen ürün görselini dosya kilitlemeden yükler; dosya yoksa kutu simgesi ve marka adı çizer.
    /// </summary>
    public static Image UrunGorseliYukle(string? gorselYolu, int genislik = 88, int yukseklik = 66, string marka = "")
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

        return GorselYokOlustur(genislik, yukseklik, marka);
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
        g.Clear(Color.White);
        // Resmin en-boy oranı korunur, boş kalan yer beyaz olur
        float oran = Math.Min((float)genislik / kaynak.Width, (float)yukseklik / kaynak.Height);
        float en = kaynak.Width * oran, boy = kaynak.Height * oran;
        g.DrawImage(kaynak, (genislik - en) / 2, (yukseklik - boy) / 2, en, boy);
        return hedef;
    }

    /// <summary>
    /// Görseli olmayan ürünler için kutu simgesi ve marka adı bulunan bir resim üretir.
    /// </summary>
    public static Bitmap GorselYokOlustur(int genislik = 88, int yukseklik = 66, string marka = "")
    {
        var bmp = new Bitmap(genislik, yukseklik);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Tema.ZebraSatir);
        using var cerceve = new Pen(Tema.Kenarlik);
        g.DrawRectangle(cerceve, 0, 0, genislik - 1, yukseklik - 1);

        var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var simgeFont = new Font("Segoe MDL2 Assets", yukseklik * 0.24f);
        using var simgeRengi = new SolidBrush(Color.FromArgb(176, 188, 204));
        g.DrawString(Simge.Urun, simgeFont, simgeRengi, new RectangleF(0, 2, genislik, yukseklik * 0.62f), ortala);
        using var firca = new SolidBrush(Tema.SolukMetin);
        g.DrawString(marka.Length > 0 ? marka : "Görsel yok", Tema.FontKucuk, firca,
            new RectangleF(0, yukseklik * 0.6f, genislik, yukseklik * 0.36f), ortala);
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
