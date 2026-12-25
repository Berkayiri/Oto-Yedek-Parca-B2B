using System.Drawing.Drawing2D;

namespace OtoParcaB2B;

public sealed record GrafikVerisi(string Etiket, double Deger, string? AltBilgi = null);

public enum GrafikTipi { SutunVeCizgi, YatayBar }

/// <summary>
/// Ana sayfa dashboard'u için harici paket gerektirmeden GDI+ ile çizilen
/// modern sütun/çizgi ve yatay bar grafik bileşeni.
/// </summary>
public class GrafikPaneli : Panel
{
    private readonly string baslik;
    private readonly GrafikTipi tip;
    private readonly Color anaRenk;
    private List<GrafikVerisi> veriler = [];

    public GrafikPaneli(string baslik, GrafikTipi tip, Color anaRenk)
    {
        this.baslik = baslik;
        this.tip = tip;
        this.anaRenk = anaRenk;
        DoubleBuffered = true;
        BackColor = Tema.KartZemini;
        Dock = DockStyle.Fill;
        Margin = new Padding(4);
        ResizeRedraw = true;
    }

    public void VerileriAyarla(IEnumerable<GrafikVerisi> yeniVeriler)
    {
        veriler = yeniVeriler.ToList();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // İnce kart kenarlığı
        using (var pen = new Pen(Tema.Kenarlik, 1))
            g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

        // Başlık
        using (var baslikFirca = new SolidBrush(Tema.AnaRenk))
            g.DrawString(baslik, Tema.FontAltBaslik, baslikFirca, new PointF(14, 10));

        if (veriler.Count == 0 || veriler.All(v => v.Deger <= 0))
        {
            using var bosFirca = new SolidBrush(Tema.SolukMetin);
            var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Henüz grafik verisi yok", Tema.FontNormal, bosFirca,
                new RectangleF(10, 38, Width - 20, Height - 48), orta);
            return;
        }

        if (tip == GrafikTipi.SutunVeCizgi)
            SutunGrafigiCiz(g);
        else
            YatayBarCiz(g);
    }

    private void SutunGrafigiCiz(Graphics g)
    {
        int sol = 36, ust = 46, sag = 18, alt = 34;
        int alanW = Math.Max(40, Width - sol - sag);
        int alanH = Math.Max(40, Height - ust - alt);

        // En büyük değer 4'ün katına yuvarlanır ki eksende tekrar etmeyen tam sayılar görünsün
        int adimSayisi = 4;
        double maks = Math.Max(adimSayisi, Math.Ceiling(veriler.Max(v => v.Deger) / adimSayisi) * adimSayisi);

        using var izgaraPen = new Pen(Color.FromArgb(234, 238, 244), 1);
        using var solukFirca = new SolidBrush(Tema.SolukMetin);
        using var metinFirca = new SolidBrush(Tema.Metin);

        // Yatay kılavuz çizgileri ve Y ekseni değerleri
        for (int i = 0; i <= adimSayisi; i++)
        {
            float y = ust + alanH - (alanH * i / (float)adimSayisi);
            g.DrawLine(izgaraPen, sol, y, sol + alanW, y);
            int etiketDeger = (int)Math.Round(maks * i / adimSayisi);
            g.DrawString(etiketDeger.ToString(), Tema.FontKucuk, solukFirca, new PointF(6, y - 7));
        }

        float bolme = alanW / (float)veriler.Count;
        float barW = Math.Min(34f, bolme * 0.54f);
        var noktalar = new List<PointF>();

        for (int i = 0; i < veriler.Count; i++)
        {
            var v = veriler[i];
            float merkezX = sol + bolme * i + bolme / 2f;
            float barH = (float)(v.Deger / maks * alanH);
            float barY = ust + alanH - barH;

            // Sütun
            using (var barFirca = new SolidBrush(Color.FromArgb(210, anaRenk)))
                g.FillRectangle(barFirca, merkezX - barW / 2f, barY, barW, barH);

            noktalar.Add(new PointF(merkezX, barY));

            // Üstte adet değeri
            var ortaFormat = new StringFormat { Alignment = StringAlignment.Center };
            if (v.Deger > 0)
                g.DrawString(v.Deger.ToString("0"), Tema.FontRozet, metinFirca, new PointF(merkezX, Math.Max(ust - 14, barY - 16)), ortaFormat);

            // Altta gün etiketi
            g.DrawString(v.Etiket, Tema.FontKucuk, solukFirca, new PointF(merkezX, ust + alanH + 8), ortaFormat);
        }

        // Trend çizgisi + düğüm noktaları
        if (noktalar.Count >= 2)
        {
            using var cizgiPen = new Pen(Tema.AnaRenk, 2f);
            g.DrawLines(cizgiPen, noktalar.ToArray());
            using var noktaFirca = new SolidBrush(Tema.AnaRenk);
            foreach (var p in noktalar)
                g.FillEllipse(noktaFirca, p.X - 3.5f, p.Y - 3.5f, 7f, 7f);
        }
    }

    private void YatayBarCiz(Graphics g)
    {
        int sol = 155, ust = 44, sag = 52, alt = 14;
        int alanW = Math.Max(60, Width - sol - sag);
        int alanH = Math.Max(40, Height - ust - alt);

        double maks = Math.Max(1, veriler.Max(v => v.Deger));
        float satirH = alanH / (float)veriler.Count;
        float barH = Math.Min(22f, satirH * 0.58f);

        using var metinFirca = new SolidBrush(Tema.Metin);
        using var degerFirca = new SolidBrush(Tema.AnaRenk);
        using var arkaBarFirca = new SolidBrush(Tema.Zemin);

        Color[] renkler = [Tema.Vurgu, Tema.AnaRenk, Tema.Bilgi, Tema.Basari, Tema.Mor];

        for (int i = 0; i < veriler.Count; i++)
        {
            var v = veriler[i];
            float y = ust + i * satirH + (satirH - barH) / 2f;
            float barW = Math.Max(4f, (float)(v.Deger / maks * alanW));

            // Sol etiket (kısaltılmış ürün adı)
            string kisaAd = v.Etiket.Length > 21 ? v.Etiket[..20] + "…" : v.Etiket;
            var sagHiza = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            g.DrawString(kisaAd, Tema.FontKucuk, metinFirca, new RectangleF(8, y - 2, sol - 16, barH + 4), sagHiza);

            // Arka iz barı
            g.FillRectangle(arkaBarFirca, sol, y, alanW, barH);

            // Değer barı
            using (var barFirca = new SolidBrush(renkler[i % renkler.Length]))
                g.FillRectangle(barFirca, sol, y, barW, barH);

            // Sağda adet etiketi
            var solHiza = new StringFormat { LineAlignment = StringAlignment.Center };
            g.DrawString($"{v.Deger:0} ad.", Tema.FontRozet, degerFirca,
                new RectangleF(sol + barW + 6, y - 2, 54, barH + 4), solHiza);
        }
    }
}
