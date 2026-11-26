using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class UcAnaSayfa : UserControl
{
    private readonly Label urunSayisi = DegerEtiketi();
    private readonly Label kritikStok = DegerEtiketi();
    private readonly Label bugunkuSiparis = DegerEtiketi();
    private readonly Label bugunkuTutar = DegerEtiketi();
    private readonly DataGridView bekleyenler = Arayuz.Tablo(
        Arayuz.Kolon("SiparisNo", "Sipariş no", 120), Arayuz.Kolon("BayiAdi", "Bayi", 100),
        Arayuz.Kolon("Tarih", "Tarih", 75, Arayuz.Tarih), Arayuz.Kolon("ToplamTutar", "Toplam", 85, Arayuz.Para));
    private readonly DataGridView borclar = Arayuz.Tablo(
        Arayuz.Kolon("BayiAdi", "Bayi", 140), Arayuz.Kolon("Bakiye", "Bakiye", 100, Arayuz.Para));

    public UcAnaSayfa()
    {
        var ozet = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Height = 101 };
        for (int i = 0; i < 4; i++)
            ozet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        ozet.Controls.Add(OzetKart("Toplam ürün", urunSayisi), 0, 0);
        ozet.Controls.Add(OzetKart("Kritik stoklu ürün", kritikStok), 1, 0);
        ozet.Controls.Add(OzetKart("Bugünkü sipariş adedi", bugunkuSiparis), 2, 0);
        ozet.Controls.Add(OzetKart("Bugünkü sipariş tutarı", bugunkuTutar), 3, 0);
        kritikStok.ForeColor = Color.Firebrick;

        var listeler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        listeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        listeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        listeler.Controls.Add(ListeBolumu("Alındı durumundaki siparişler", bekleyenler), 0, 0);
        listeler.Controls.Add(ListeBolumu("En yüksek borçlu 5 bayi", borclar), 1, 0);

        var araclar = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2 };
        araclar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        araclar.RowStyles.Add(new RowStyle(SizeType.Absolute, 101));
        araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Dugme("Yenile", Yukle)), 0, 0);
        araclar.Controls.Add(ozet, 0, 1);
        Arayuz.Sayfa(this, "Ana Sayfa", araclar, listeler);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Yukle();
    }

    private void Yukle() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        DateTime bugun = DateTime.Today;
        DateTime yarin = bugun.AddDays(1);
        var bugunkuSiparisler = db.Siparisler.AsNoTracking().Where(s =>
            s.Tarih >= bugun && s.Tarih < yarin && s.Durum != SiparisDurumu.Iptal);

        urunSayisi.Text = db.Urunler.Count().ToString("N0");
        kritikStok.Text = db.Urunler.Count(u => u.Stok < 10).ToString("N0");
        bugunkuSiparis.Text = bugunkuSiparisler.Count().ToString("N0");
        bugunkuTutar.Text = Arayuz.ParaYaz(bugunkuSiparisler.Sum(s => s.ToplamTutar));

        bekleyenler.DataSource = db.Siparisler.AsNoTracking().Where(s => s.Durum == SiparisDurumu.Alindi)
            .OrderByDescending(s => s.Tarih).ThenByDescending(s => s.Id)
            .Select(s => new { s.SiparisNo, BayiAdi = s.Bayi.Unvan, s.Tarih, s.ToplamTutar }).ToList();

        var bakiye = db.CariHareketler.AsNoTracking().GroupBy(h => new { h.BayiId, h.Bayi.Unvan })
            .Select(g => new
            {
                BayiAdi = g.Key.Unvan,
                Bakiye = g.Sum(h => h.Tip == CariHareketTipi.Borc ? h.Tutar : -h.Tutar)
            });
        borclar.DataSource = bakiye.Where(b => b.Bakiye > 0).OrderByDescending(b => b.Bakiye)
            .ThenBy(b => b.BayiAdi).Take(5).ToList();
    }, "Ana sayfa verileri yüklenemedi. Veritabanı bağlantısını kontrol edin.");

    private static Label DegerEtiketi() => new()
    {
        AutoSize = true, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Arayuz.Vurgu
    };

    private static Control OzetKart(string baslik, Label deger)
    {
        var kart = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, BackColor = Color.White, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(10, 3, 10, 3)
        };
        kart.Controls.Add(Arayuz.Etiket(baslik));
        kart.Controls.Add(deger);
        return kart;
    }

    private static Control ListeBolumu(string baslik, Control liste)
    {
        var bolum = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        bolum.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        bolum.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bolum.Controls.Add(Arayuz.Etiket(baslik), 0, 0);
        bolum.Controls.Add(liste, 0, 1);
        return bolum;
    }
}
