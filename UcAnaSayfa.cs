using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Ana Sayfa Dashboard'u:
/// - Üstte 4 istatistik kartı (Toplam Bayi, Bugünkü Sipariş, Kritik Stoktaki Ürün, Toplam Cari Alacak ₺)
/// - Ortada 2 grafik (Son 7 Günün Siparişleri, En Çok Satan 5 Ürün)
/// - Altta Kritik Stok Uyarıları ve Son Siparişler tabloları
/// Tüm veriler canlı olarak veritabanından çekilir.
/// </summary>
public class UcAnaSayfa : UserControl
{
    private readonly Label lblToplamBayi = DegerEtiketi(Tema.AnaRenk);
    private readonly Label lblBugunkuSiparis = DegerEtiketi(Tema.Vurgu);
    private readonly Label lblKritikStok = DegerEtiketi(Tema.Hata);
    private readonly Label lblToplamAlacak = DegerEtiketi(Tema.Basari);

    private readonly GrafikPaneli grafikSon7Gun = new("Son 7 Günün Siparişleri (Adet)", GrafikTipi.SutunVeCizgi, Tema.Vurgu);
    private readonly GrafikPaneli grafikEnCokSatan = new("En Çok Satan 5 Ürün (Adet)", GrafikTipi.YatayBar, Tema.AnaRenk);

    private readonly DataGridView dgvKritikStok = Arayuz.Tablo(
        Arayuz.Kolon("UrunKodu", "Parça kodu", 90),
        Arayuz.Kolon("Ad", "Ürün adı", 155),
        Arayuz.Kolon("Stok", "Kalan stok", 75));

    private readonly DataGridView dgvSonSiparisler = Arayuz.Tablo(
        Arayuz.Kolon("SiparisNo", "Sipariş no", 125),
        Arayuz.Kolon("BayiAdi", "Bayi", 130),
        Arayuz.Kolon("Tarih", "Tarih", 80, Arayuz.Tarih),
        Arayuz.Kolon("Durum", "Durum", 95),
        Arayuz.Kolon("ToplamTutar", "Toplam", 95, Arayuz.Para));

    public UcAnaSayfa()
    {
        // Üst: 4 renkli istatistik kartı
        var kartlar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Height = 96,
            Margin = new Padding(0, 4, 0, 8)
        };
        for (int i = 0; i < 4; i++)
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kartlar.Controls.Add(OzetKart("🏢  Toplam Bayi", lblToplamBayi, Tema.Bilgi), 0, 0);
        kartlar.Controls.Add(OzetKart("📦  Bugünkü Sipariş", lblBugunkuSiparis, Tema.Vurgu), 1, 0);
        kartlar.Controls.Add(OzetKart("⚠️  Kritik Stoktaki Ürün", lblKritikStok, Tema.Hata), 2, 0);
        kartlar.Controls.Add(OzetKart("💰  Toplam Cari Alacak", lblToplamAlacak, Tema.Basari), 3, 0);

        var ustAraclar = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2 };
        ustAraclar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        ustAraclar.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));
        ustAraclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Dugme("🔄  Yenile", () =>
        {
            if (Yukle())
                Arayuz.Basari(this, "Dashboard verileri güncellendi.");
        })), 0, 0);
        ustAraclar.Controls.Add(kartlar, 0, 1);

        // Orta (2 Grafik) + Alt (Kritik Stok + Son Siparişler)
        var anaIcerik = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        anaIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        anaIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 52));

        var grafikSatiri = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 8) };
        grafikSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grafikSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grafikSatiri.Controls.Add(grafikSon7Gun, 0, 0);
        grafikSatiri.Controls.Add(grafikEnCokSatan, 1, 0);

        var listeSatiri = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        listeSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        listeSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        listeSatiri.Controls.Add(ListeBolumu("⚠️  Kritik Stok Uyarıları (<10)", dgvKritikStok, Tema.Hata), 0, 0);
        listeSatiri.Controls.Add(ListeBolumu("🧾  Son Siparişler", dgvSonSiparisler, Tema.AnaRenk), 1, 0);

        anaIcerik.Controls.Add(grafikSatiri, 0, 0);
        anaIcerik.Controls.Add(listeSatiri, 0, 1);

        Arayuz.Sayfa(this, "Ana Sayfa — Genel Bakış", ustAraclar, anaIcerik);

        dgvKritikStok.CellFormatting += DgvKritikStok_CellFormatting;
        dgvSonSiparisler.CellFormatting += DgvSonSiparisler_CellFormatting;
    }

    private void DgvKritikStok_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null)
            return;
        if (dgvKritikStok.Rows[e.RowIndex].Cells["Stok"].Value is int stok)
        {
            e.CellStyle.BackColor = stok == 0 ? Tema.HataAcik : Tema.UyariAcik;
            if (dgvKritikStok.Columns[e.ColumnIndex].Name == "Stok")
            {
                e.CellStyle.ForeColor = stok == 0 ? Tema.Hata : Tema.Uyari;
                e.CellStyle.Font = Tema.FontKalin;
                e.Value = stok == 0 ? "Tükendi (0)" : $"{stok} adet";
                e.FormattingApplied = true;
            }
        }
    }

    private void DgvSonSiparisler_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null)
            return;
        if (dgvSonSiparisler.Columns[e.ColumnIndex].Name == "Durum" && e.Value is SiparisDurumu durum)
        {
            e.Value = SiparisGorunumu.DurumAdi(durum);
            e.FormattingApplied = true;
            e.CellStyle.BackColor = SiparisGorunumu.DurumRengi(durum);
            e.CellStyle.ForeColor = SiparisGorunumu.DurumYaziRengi(durum);
            e.CellStyle.Font = Tema.FontKalin;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Yukle();
    }

    private bool Yukle() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        DateTime bugun = DateTime.Today;
        DateTime yarin = bugun.AddDays(1);
        DateTime yediGunOnce = bugun.AddDays(-6);

        // 1. Üst İstatistik Kartları (tamamen veritabanından canlı sorgular)
        int toplamBayi = db.Bayiler.AsNoTracking().Count(b => b.Aktif);
        int bugunkuSiparisAdedi = db.Siparisler.AsNoTracking()
            .Count(s => s.Tarih >= bugun && s.Tarih < yarin && s.Durum != SiparisDurumu.Iptal);
        int kritikStokSayisi = db.Urunler.AsNoTracking().Count(u => u.Stok < 10);

        // Toplam Cari Alacak: borcu alacağından büyük olan bayilerin toplam net bakiyesi
        decimal toplamCariAlacak = db.CariHareketler.AsNoTracking()
            .GroupBy(h => h.BayiId)
            .Select(g => g.Sum(h => h.Tip == CariHareketTipi.Borc ? h.Tutar : -h.Tutar))
            .Where(bakiye => bakiye > 0)
            .Sum();

        lblToplamBayi.Text = toplamBayi.ToString("N0");
        lblBugunkuSiparis.Text = bugunkuSiparisAdedi.ToString("N0");
        lblKritikStok.Text = kritikStokSayisi.ToString("N0");
        lblToplamAlacak.Text = Arayuz.ParaYaz(toplamCariAlacak);

        // 2. Grafik 1: Son 7 Günün Siparişleri
        var son7GunSiparisleri = db.Siparisler.AsNoTracking()
            .Where(s => s.Tarih >= yediGunOnce && s.Tarih < yarin && s.Durum != SiparisDurumu.Iptal)
            .Select(s => s.Tarih)
            .ToList();

        var gunlukVeri = Enumerable.Range(0, 7)
            .Select(i => yediGunOnce.AddDays(i))
            .Select(gun => new GrafikVerisi(
                gun.ToString("dd.MM"),
                son7GunSiparisleri.Count(t => t.Date == gun)))
            .ToList();
        grafikSon7Gun.VerileriAyarla(gunlukVeri);

        // 3. Grafik 2: En Çok Satan 5 Ürün (iptal edilmemiş sipariş kalemlerinden)
        var enCokSatanlar = db.SiparisKalemleri.AsNoTracking()
            .Where(k => k.Siparis.Durum != SiparisDurumu.Iptal)
            .GroupBy(k => new { k.UrunId, k.Urun.Ad })
            .Select(g => new { g.Key.Ad, ToplamAdet = g.Sum(k => k.Adet) })
            .OrderByDescending(x => x.ToplamAdet)
            .Take(5)
            .ToList();
        grafikEnCokSatan.VerileriAyarla(enCokSatanlar.Select(x => new GrafikVerisi(x.Ad, x.ToplamAdet)));

        // 4. Kritik Stok Uyarıları Listesi
        dgvKritikStok.DataSource = db.Urunler.AsNoTracking()
            .Where(u => u.Stok < 10)
            .OrderBy(u => u.Stok)
            .ThenBy(u => u.Ad)
            .Select(u => new { u.UrunKodu, u.Ad, u.Stok })
            .ToList();

        // 5. Son Siparişler Tablosu
        dgvSonSiparisler.DataSource = db.Siparisler.AsNoTracking()
            .OrderByDescending(s => s.Tarih)
            .ThenByDescending(s => s.Id)
            .Take(15)
            .Select(s => new { s.SiparisNo, BayiAdi = s.Bayi.Unvan, s.Tarih, s.Durum, s.ToplamTutar })
            .ToList();
    }, "Ana sayfa verileri yüklenemedi. Veritabanı bağlantısını kontrol edin.");

    private static Label DegerEtiketi(Color renk) => new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 18, FontStyle.Bold),
        ForeColor = renk,
        Margin = new Padding(0, 4, 0, 0)
    };

    private static Control OzetKart(string baslik, Label deger, Color seritRengi)
    {
        var dis = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.KartZemini,
            Margin = new Padding(4, 2, 4, 2),
            Padding = new Padding(0)
        };

        // Sol renkli vurgu şeridi
        dis.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = seritRengi });

        var ic = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(12, 10, 8, 6),
            BackColor = Color.Transparent
        };
        ic.Controls.Add(new Label
        {
            Text = baslik,
            Font = Tema.FontKalin,
            ForeColor = Tema.SolukMetin,
            AutoSize = true
        });
        ic.Controls.Add(deger);
        dis.Controls.Add(ic);
        ic.BringToFront();
        return dis;
    }

    private static Control ListeBolumu(string baslik, Control liste, Color baslikRengi)
    {
        var bolum = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(4)
        };
        bolum.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        bolum.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bolum.Controls.Add(new Label
        {
            Text = baslik,
            Font = Tema.FontAltBaslik,
            ForeColor = baslikRengi,
            AutoSize = true,
            Margin = new Padding(2, 4, 2, 0)
        }, 0, 0);
        bolum.Controls.Add(liste, 0, 1);
        return bolum;
    }
}
