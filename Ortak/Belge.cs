using System.Drawing.Printing;

namespace OtoParcaB2B;

public sealed record BelgeSutunu(string Baslik, float Pay, bool SagaYasli = false);

/// <summary>
/// Yazdırılabilir belge: sipariş fişi, cari ekstre ve raporlar bu sınıfla hazırlanır.
/// Aynı belge önizlenebilir, yazıcıya gönderilebilir veya PDF olarak kaydedilebilir.
/// </summary>
public class Belge
{
    public required string Baslik { get; init; }
    public required FirmaAyari Firma { get; init; }
    public List<string> SolBilgi { get; } = [];
    public List<string> SagBilgi { get; } = [];
    public List<BelgeSutunu> Sutunlar { get; } = [];
    public List<string[]> Satirlar { get; } = [];
    public List<(string Ad, string Deger, bool Vurgulu)> Toplamlar { get; } = [];
    public string Dipnot { get; init; } = "";

    private int siradaki, sayfaNo;

    private static readonly Font FirmaFont = new("Segoe UI", 15, FontStyle.Bold);
    private static readonly Font BaslikFont = new("Segoe UI", 13, FontStyle.Bold);
    private static readonly Font Kalin = new("Segoe UI", 9, FontStyle.Bold);
    private static readonly Font Normal = new("Segoe UI", 9);
    private static readonly Font Kucuk = new("Segoe UI", 8);

    public PrintDocument Olustur()
    {
        var cikti = new PrintDocument { DocumentName = Baslik };
        cikti.DefaultPageSettings.Margins = new Margins(50, 50, 45, 45);
        foreach (PaperSize kagit in cikti.PrinterSettings.PaperSizes)
            if (kagit.Kind == PaperKind.A4)
                cikti.DefaultPageSettings.PaperSize = kagit;
        cikti.BeginPrint += (_, _) => { siradaki = 0; sayfaNo = 0; };
        cikti.PrintPage += SayfaCiz;
        return cikti;
    }

    private void SayfaCiz(object sender, PrintPageEventArgs e) =>
        e.HasMorePages = Ciz(e.Graphics!, e.MarginBounds);

    /// <summary>Bir sayfa çizer. Yazılmayan satır kaldıysa true döndürür ve yeni sayfa açılır.</summary>
    internal bool Ciz(Graphics g, Rectangle alan)
    {
        sayfaNo++;
        using var koyu = new SolidBrush(Tema.AnaRenk);
        using var soluk = new SolidBrush(Tema.SolukMetin);
        using var acik = new SolidBrush(Tema.ZebraSatir);
        using var cizgi = new Pen(Tema.Kenarlik);
        using var vurgu = new SolidBrush(Tema.Vurgu);
        using var sagHiza = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        using var tekSatir = new StringFormat(StringFormatFlags.NoWrap)
            { Trimming = StringTrimming.EllipsisCharacter, LineAlignment = StringAlignment.Center };
        using var sagTek = new StringFormat(StringFormatFlags.NoWrap)
            { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        float y = alan.Top;

        // 1. Üst bölüm: solda firma, sağda belge adı
        g.DrawString(Firma.FirmaAdi, FirmaFont, koyu, new RectangleF(alan.Left, y, alan.Width * 0.6f, 30), tekSatir);
        g.DrawString(Baslik, BaslikFont, vurgu, new RectangleF(alan.Left + alan.Width * 0.6f, y, alan.Width * 0.4f, 30), sagHiza);
        y += 32;
        if (sayfaNo == 1)
        {
            string iletisim = string.Join("  ·  ", new[]
            {
                Firma.Adres, Firma.Telefon, Firma.Eposta,
                Firma.VergiNo.Length > 0 ? $"{Firma.VergiDairesi} V.D. {Firma.VergiNo}" : ""
            }.Where(m => !string.IsNullOrWhiteSpace(m)));
            if (iletisim.Length > 0)
            {
                var olcu = g.MeasureString(iletisim, Kucuk, alan.Width);
                g.DrawString(iletisim, Kucuk, soluk, new RectangleF(alan.Left, y, alan.Width, olcu.Height + 2));
                y += olcu.Height + 4;
            }
            g.FillRectangle(vurgu, alan.Left, y, alan.Width, 2);
            y += 12;

            // 2. Belge bilgileri: iki sütun
            float solY = BilgiCiz(SolBilgi, alan.Left, alan.Width * 0.58f, StringAlignment.Near);
            float sagY = BilgiCiz(SagBilgi, alan.Left + alan.Width * 0.6f, alan.Width * 0.4f, StringAlignment.Far);
            y = Math.Max(solY, sagY) + 12;
        }

        // 3. Tablo başlığı
        float toplamPay = Sutunlar.Sum(s => s.Pay);
        g.FillRectangle(koyu, alan.Left, y, alan.Width, 24);
        SatirCiz([.. Sutunlar.Select(s => s.Baslik)], Kalin, Brushes.White, 24);
        y += 24;

        // 4. Tablo satırları
        const int satirBoyu = 22;
        float toplamBoyu = Toplamlar.Count * 22 + (Dipnot.Length > 0 ? 50 : 0) + 20;
        while (siradaki < Satirlar.Count && y + satirBoyu < alan.Bottom - 22)
        {
            if (siradaki % 2 == 1)
                g.FillRectangle(acik, alan.Left, y, alan.Width, satirBoyu);
            SatirCiz(Satirlar[siradaki], Normal, koyu, satirBoyu);
            y += satirBoyu;
            g.DrawLine(cizgi, alan.Left, y, alan.Right, y);
            siradaki++;
        }
        g.DrawString($"Sayfa {sayfaNo}   ·   {DateTime.Now:dd.MM.yyyy HH:mm}", Kucuk, soluk,
            new RectangleF(alan.Left, alan.Bottom - 16, alan.Width, 16), sagHiza);
        if (siradaki < Satirlar.Count || y + toplamBoyu > alan.Bottom - 22)
            return true;

        // 5. Toplamlar
        y += 12;
        foreach (var (ad, deger, vurgulu) in Toplamlar)
        {
            var kutu = new RectangleF(alan.Right - 290, y, 290, 22);
            if (vurgulu)
                g.FillRectangle(koyu, kutu);
            var renk = vurgulu ? Brushes.White : koyu;
            g.DrawString(ad, vurgulu ? Kalin : Normal, renk, new RectangleF(kutu.X + 6, y, 150, 22), tekSatir);
            g.DrawString(deger, Kalin, renk, new RectangleF(kutu.X + 130, y, 154, 22), sagTek);
            y += 22;
        }
        if (Dipnot.Length > 0)
            g.DrawString(Dipnot, Kucuk, soluk, new RectangleF(alan.Left, y + 12, alan.Width, 36));
        return false;

        float BilgiCiz(List<string> satirlar, float x, float genislik, StringAlignment hiza)
        {
            using var bicim = new StringFormat { Alignment = hiza };
            float ust = y;
            for (int i = 0; i < satirlar.Count; i++)
            {
                if (satirlar[i].Length == 0)
                    continue;
                var font = i == 0 ? Kalin : Normal;
                float boy = g.MeasureString(satirlar[i], font, (int)genislik).Height + 2;
                g.DrawString(satirlar[i], font, koyu, new RectangleF(x, ust, genislik, boy), bicim);
                ust += boy;
            }
            return ust;
        }

        void SatirCiz(string[] degerler, Font font, Brush renk, int boy)
        {
            float x = alan.Left;
            for (int i = 0; i < Sutunlar.Count; i++)
            {
                float genislik = alan.Width * Sutunlar[i].Pay / toplamPay;
                g.DrawString(degerler[i], font, renk, new RectangleF(x + 4, y, genislik - 8, boy),
                    Sutunlar[i].SagaYasli ? sagTek : tekSatir);
                x += genislik;
            }
        }
    }

    /// <summary>Belgeyi ekranda gösterir. Yazdırma ve PDF düğmeleri bu penceredeki araç çubuğundadır.</summary>
    public void Onizle(Control sahip) => Arayuz.Calistir(sahip, () =>
    {
        if (PrinterSettings.InstalledPrinters.Count == 0)
            throw new IslemUyarisi("Önizleme için Windows'ta en az bir yazıcı kurulu olmalıdır.");
        using var pencere = new FrmBelgeOnizleme(this);
        pencere.ShowDialog(sahip);
    }, "Belge önizlemesi açılamadı.");

    /// <summary>Windows'un hazır "Microsoft Print to PDF" yazıcısıyla PDF dosyası oluşturur.</summary>
    public void PdfKaydet(string yol)
    {
        using var cikti = Olustur();
        cikti.PrinterSettings.PrinterName = "Microsoft Print to PDF";
        if (!cikti.PrinterSettings.IsValid)
            throw new IslemUyarisi("Bu bilgisayarda \"Microsoft Print to PDF\" yazıcısı bulunamadı.");
        cikti.PrinterSettings.PrintToFile = true;
        cikti.PrinterSettings.PrintFileName = yol;
        cikti.PrintController = new StandardPrintController(); // "Yazdırılıyor" penceresini gizler
        cikti.Print();
    }
}
