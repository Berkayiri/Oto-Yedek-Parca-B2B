using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Ana Sayfa:
/// - Üstte 4 istatistik kartı (bugünkü sipariş, aylık satış, kritik stok, toplam alacak)
/// - Ortada 2 grafik (Son 7 Günün Siparişleri, En Çok Satan 5 Ürün)
/// - Altta Kritik Stok Uyarıları ve Son Siparişler tabloları
/// Tüm veriler canlı olarak veritabanından çekilir.
/// </summary>
public class UcAnaSayfa : UserControl
{
    private readonly Label lblAylikSatis = DegerEtiketi(Tema.AnaRenk);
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
        kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++)
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kartlar.Controls.Add(OzetKart("Bugünkü sipariş", lblBugunkuSiparis, Tema.Vurgu), 0, 0);
        kartlar.Controls.Add(OzetKart("Bu ayki satış (KDV hariç)", lblAylikSatis, Tema.Bilgi), 1, 0);
        kartlar.Controls.Add(OzetKart("Kritik stoktaki ürün", lblKritikStok, Tema.Hata), 2, 0);
        kartlar.Controls.Add(OzetKart("Toplam alacak", lblToplamAlacak, Tema.Basari), 3, 0);

        var ustAraclar = new TableLayoutPanel { Dock = DockStyle.Fill, Height = 168, ColumnCount = 1, RowCount = 2 };
        ustAraclar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        ustAraclar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        ustAraclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Dugme("Yenile", () =>
        {
            if (Yukle())
                Arayuz.Basari(this, "Veriler güncellendi.");
        }, ikincil: true, Simge.Yenile)), 0, 0);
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
        listeSatiri.Controls.Add(ListeBolumu("Kritik stok uyarıları", dgvKritikStok), 0, 0);
        listeSatiri.Controls.Add(ListeBolumu("Son siparişler", dgvSonSiparisler), 1, 0);

        anaIcerik.Controls.Add(grafikSatiri, 0, 0);
        anaIcerik.Controls.Add(listeSatiri, 0, 1);

        Arayuz.Sayfa(this, $"Merhaba, {Oturum.Aktif?.AdSoyad ?? "hoş geldiniz"}", ustAraclar, anaIcerik);

        Arayuz.RozetSutunu(dgvKritikStok, "Stok", d => d is int stok ? UrunGorunumu.StokRozeti(stok, int.MaxValue) : null);
        SiparisGorunumu.DurumSutunu(dgvSonSiparisler);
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
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
        decimal aylikSatis = db.Siparisler.AsNoTracking()
            .Where(s => s.Tarih >= ayBasi && s.Tarih < yarin && s.Durum != SiparisDurumu.Iptal).Sum(s => s.AraToplam);
        int bugunkuSiparisAdedi = db.Siparisler.AsNoTracking()
            .Count(s => s.Tarih >= bugun && s.Tarih < yarin && s.Durum != SiparisDurumu.Iptal);
        int kritikStokSayisi = db.Urunler.AsNoTracking().Count(u => u.Stok < u.KritikStok);

        // Toplam Cari Alacak: borcu alacağından büyük olan bayilerin toplam net bakiyesi
        decimal toplamCariAlacak = db.CariHareketler.AsNoTracking()
            .GroupBy(h => h.BayiId)
            .Select(g => g.Sum(h => h.Tip == CariHareketTipi.Borc ? h.Tutar : -h.Tutar))
            .Where(bakiye => bakiye > 0)
            .Sum();

        lblAylikSatis.Text = Arayuz.ParaYaz(aylikSatis);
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
            .GroupBy(k => new { k.UrunId, k.Urun.Ad, Marka = k.Urun.Marka!.Ad })
            .Select(g => new { Ad = g.Key.Marka + " " + g.Key.Ad, ToplamAdet = g.Sum(k => k.Adet - k.IadeAdedi) })
            .OrderByDescending(x => x.ToplamAdet)
            .Take(5)
            .ToList();
        grafikEnCokSatan.VerileriAyarla(enCokSatanlar.Select(x => new GrafikVerisi(x.Ad, x.ToplamAdet)));

        // 4. Kritik Stok Uyarıları Listesi
        dgvKritikStok.DataSource = db.Urunler.AsNoTracking()
            .Where(u => u.Stok < u.KritikStok)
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
        Font = new Font("Segoe UI", 19, FontStyle.Bold),
        ForeColor = renk,
        Margin = new Padding(0, 4, 0, 0)
    };

    private static Control OzetKart(string baslik, Label deger, Color renk)
    {
        var kart = new KartPaneli { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 8, 2), Padding = new Padding(18, 12, 8, 6), SeritRengi = renk };
        deger.Dock = DockStyle.Top;
        kart.Controls.Add(deger);
        kart.Controls.Add(new Label
        {
            Text = baslik, Font = Tema.FontNormal, ForeColor = Tema.SolukMetin, Dock = DockStyle.Top, Height = 22
        });
        return kart;
    }

    private static Control ListeBolumu(string baslik, Control liste) 
    {
        var kart = Arayuz.Kart(liste, baslik);
        kart.Margin = new Padding(0, 4, 8, 4);
        return kart;
    }
}
