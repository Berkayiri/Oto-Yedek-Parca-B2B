using ClosedXML.Excel;

namespace OtoParcaB2B;

/// <summary>Excel dosyası oluşturma ve Excel'den ürün okuma işlemleri.</summary>
public static class ExcelServisi
{
    /// <summary>Ekrandaki tabloyu, başlıkları ve biçimleriyle Excel dosyasına yazar.</summary>
    internal static void TabloyuKaydet(DataGridView tablo, string dosyaAdi)
    {
        if (tablo.Rows.Count == 0)
        {
            Arayuz.Uyari(tablo, "Aktarılacak kayıt yok.");
            return;
        }
        using var pencere = new SaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{dosyaAdi}_{DateTime.Now:yyyy-MM-dd}.xlsx"
        };
        if (pencere.ShowDialog(tablo) != DialogResult.OK)
            return;
        if (Arayuz.Calistir(tablo, () => DosyayaYaz(tablo, pencere.FileName),
                "Excel dosyası kaydedilemedi. Dosya Excel'de açıksa kapatıp tekrar deneyin."))
            Arayuz.Basari(tablo, $"Excel dosyası kaydedildi: {Path.GetFileName(pencere.FileName)}");
    }

    internal static void DosyayaYaz(DataGridView tablo, string yol)
    {
        using var kitap = new XLWorkbook();
        var sayfa = kitap.AddWorksheet("Liste");
        var sutunlar = tablo.Columns.Cast<DataGridViewColumn>()
            .Where(k => k.Visible && k is not DataGridViewImageColumn).OrderBy(k => k.DisplayIndex).ToList();

        for (int s = 0; s < sutunlar.Count; s++)
            sayfa.Cell(1, s + 1).Value = sutunlar[s].HeaderText;

        for (int r = 0; r < tablo.Rows.Count; r++)
        {
            for (int s = 0; s < sutunlar.Count; s++)
            {
                var hucre = sayfa.Cell(r + 2, s + 1);
                var kaynak = tablo.Rows[r].Cells[sutunlar[s].Index];
                switch (kaynak.Value)
                {
                    // Sayı ve tarihler metin değil, gerçek sayı ve tarih olarak yazılır ki Excel'de toplanabilsin.
                    case decimal ondalik: hucre.Value = ondalik; hucre.Style.NumberFormat.Format = "#,##0.00"; break;
                    case int tam: hucre.Value = tam; break;
                    case DateTime tarih: hucre.Value = tarih; hucre.Style.DateFormat.Format = "dd.MM.yyyy HH:mm"; break;
                    default: hucre.Value = kaynak.FormattedValue?.ToString() ?? ""; break;
                }
            }
        }

        var baslik = sayfa.Range(1, 1, 1, sutunlar.Count);
        baslik.Style.Font.Bold = true;
        baslik.Style.Font.FontColor = XLColor.White;
        baslik.Style.Fill.BackgroundColor = XLColor.FromColor(Tema.AnaRenk);
        sayfa.SheetView.FreezeRows(1);
        sayfa.RangeUsed()?.SetAutoFilter();
        sayfa.Columns().AdjustToContents(8d, 60d);
        kitap.SaveAs(yol);
    }

    public static readonly string[] UrunSutunlari =
        ["Parça kodu", "Ürün adı", "Marka", "Kategori", "OEM No", "Liste fiyatı", "KDV %", "Stok", "Kritik stok", "Raf no"];

    /// <summary>Toplu ürün yüklemek için boş, örnek satırlı Excel şablonu oluşturur.</summary>
    public static void UrunSablonuYaz(string yol)
    {
        using var kitap = new XLWorkbook();
        var sayfa = kitap.AddWorksheet("Ürünler");
        for (int s = 0; s < UrunSutunlari.Length; s++)
            sayfa.Cell(1, s + 1).Value = UrunSutunlari[s];
        object[] ornek = ["ORNEK-001", "Yağ Filtresi", "Örnek Marka", "Yağ Filtresi", "1234567890", 250.50, 20, 40, 10, "A-01-05"];
        for (int s = 0; s < ornek.Length; s++)
            sayfa.Cell(2, s + 1).Value = XLCellValue.FromObject(ornek[s]);
        sayfa.Row(1).Style.Font.Bold = true;
        sayfa.Columns().AdjustToContents();
        kitap.SaveAs(yol);
    }

    /// <summary>Excel'deki ürün satırlarını okur. Hatalı satırı numarasıyla birlikte bildirir.</summary>
    public static List<UrunSatiri> UrunleriOku(string yol)
    {
        using var kitap = new XLWorkbook(yol);
        var sayfa = kitap.Worksheets.First();
        var basliklar = sayfa.Row(1).CellsUsed()
            .GroupBy(h => h.GetString().Trim(), StringComparer.CurrentCultureIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Address.ColumnNumber, StringComparer.CurrentCultureIgnoreCase);
        foreach (string zorunlu in new[] { "Parça kodu", "Ürün adı", "Marka", "Liste fiyatı" })
            if (!basliklar.ContainsKey(zorunlu))
                throw new IslemUyarisi($"Excel dosyasında \"{zorunlu}\" sütunu bulunamadı. Önce şablonu indirin.");

        var satirlar = new List<UrunSatiri>();
        foreach (var satir in sayfa.RowsUsed().Skip(1))
        {
            string Metin(string sutun) => basliklar.TryGetValue(sutun, out int no) ? satir.Cell(no).GetFormattedString().Trim() : "";
            decimal? Sayi(string sutun)
            {
                if (!basliklar.TryGetValue(sutun, out int no) || satir.Cell(no).IsEmpty())
                    return null;
                if (satir.Cell(no).TryGetValue(out decimal deger))
                    return deger;
                throw new IslemUyarisi($"Excel'in {satir.RowNumber()}. satırında \"{sutun}\" sayı değil.");
            }

            string kod = Metin("Parça kodu");
            if (kod.Length == 0)
                continue;
            satirlar.Add(new UrunSatiri(satir.RowNumber(), kod, Metin("Ürün adı"), Metin("Marka"), Metin("Kategori"),
                Metin("OEM No"), Sayi("Liste fiyatı") ?? -1, Sayi("KDV %"), Sayi("Stok"), Sayi("Kritik stok"), Metin("Raf no")));
        }
        return satirlar;
    }
}

/// <summary>Excel'deki bir ürün satırı.</summary>
public sealed record UrunSatiri(int SatirNo, string Kod, string Ad, string Marka, string Kategori, string Oem,
    decimal Fiyat, decimal? Kdv, decimal? Stok, decimal? KritikStok, string RafNo);
