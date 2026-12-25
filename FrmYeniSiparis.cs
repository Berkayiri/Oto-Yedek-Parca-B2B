using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class FrmYeniSiparis : Form
{
    private readonly ComboBox bayiler = Arayuz.Secim(280);
    private readonly ComboBox urunler = Arayuz.Secim(360);
    private readonly TextBox ara = new() { PlaceholderText = "Ürün kodu veya adı", Width = 185, Font = Tema.FontNormal };
    private readonly NumericUpDown adet = Arayuz.Sayi(1, int.MaxValue);
    private readonly Label toplam = new() { AutoSize = true, Font = Tema.FontAltBaslik, ForeColor = Tema.Basari, Margin = new Padding(12, 8, 4, 0) };
    private readonly Panel fiyatOnizleme = new() { AutoSize = true, Padding = new Padding(8, 4, 8, 4), BackColor = Tema.KartZemini, MinimumSize = new Size(340, 32) };

    private List<Kampanya> aktifKampanyalar = [];
    private List<Urun> tumUrunler = [];
    private readonly Dictionary<int, int> sepetAdetleri = [];

    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("UrunAdi", "Ürün", 200),
        Arayuz.Kolon("KampanyaEtiketi", "Kampanya", 85),
        Arayuz.Kolon("Adet", "Adet", 50),
        Arayuz.Kolon("ListeFiyati", "Liste fiyatı", 90, Arayuz.Para),
        Arayuz.Kolon("NetBirimFiyat", "Net fiyat", 90, Arayuz.Para),
        Arayuz.Kolon("IndirimRozeti", "İndirim", 95),
        Arayuz.Kolon("NetTutar", "Satır toplamı", 105, Arayuz.Para));

    public string? KaydedilenSiparisNo { get; private set; }

    public FrmYeniSiparis()
    {
        Text = "Yeni Sipariş";
        StartPosition = FormStartPosition.CenterParent;
        Font = Tema.FontNormal;
        BackColor = Tema.Zemin;
        ClientSize = new Size(1060, 640);
        MinimumSize = new Size(920, 520);

        var secimler = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 4 };
        secimler.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Bayi", kalin: true), bayiler), 0, 0);
        secimler.Controls.Add(Arayuz.AracCubugu(ara, Arayuz.Dugme("Ürün ara", UrunleriFiltrele, ikincil: true), urunler), 0, 1);
        secimler.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Seçili ürün fiyatı:"), fiyatOnizleme), 0, 2);
        secimler.Controls.Add(Arayuz.AracCubugu(
            Arayuz.Etiket("Adet"), adet,
            Arayuz.Dugme("Sepete ekle", SepeteEkle),
            Arayuz.Dugme("Adedi değiştir", AdediDegistir, ikincil: true),
            Arayuz.Dugme("Sepetten çıkar", SepettenCikar, ikincil: true)), 0, 3);

        var duzen = Arayuz.Sayfa(this, "Yeni Sipariş", secimler, tablo);
        duzen.RowCount = 4;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.Controls.Add(Arayuz.AracCubugu(Arayuz.Dugme("Siparişi kaydet", Kaydet), toplam), 0, 3);

        bayiler.SelectedIndexChanged += (_, _) =>
        {
            UrunleriFiltrele();
            SepetiGoster();
        };
        urunler.SelectedIndexChanged += (_, _) => FiyatOnizlemesiniGuncelle();
        tablo.SelectionChanged += (_, _) =>
        {
            if (tablo.CurrentRow?.DataBoundItem is SepetSatiri satir)
                adet.Value = Math.Clamp(satir.Adet, 1, int.MaxValue);
        };
        tablo.CellFormatting += Tablo_CellFormatting;
        ara.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UrunleriFiltrele();
            }
        };
    }

    private void Tablo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null)
            return;
        if (tablo.Rows[e.RowIndex].DataBoundItem is not SepetSatiri satir)
            return;

        string kolon = tablo.Columns[e.ColumnIndex].Name;
        if (kolon == "ListeFiyati" && satir.ToplamIndirimOrani > 0)
        {
            // Liste fiyatı üstü çizili gri
            e.CellStyle.Font = Tema.FontUstuCizili;
            e.CellStyle.ForeColor = Tema.SolukMetin;
        }
        else if (kolon is "NetBirimFiyat" or "NetTutar")
        {
            // Net fiyat kalın yeşil
            e.CellStyle.Font = Tema.FontKalin;
            e.CellStyle.ForeColor = Tema.Basari;
        }
        else if (kolon == "IndirimRozeti" && satir.ToplamIndirimOrani > 0)
        {
            e.CellStyle.BackColor = Tema.BasariAcik;
            e.CellStyle.ForeColor = Tema.Basari;
            e.CellStyle.Font = Tema.FontRozet;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        else if (kolon == "KampanyaEtiketi" && satir.KampanyaVar)
        {
            // Aktif kampanyalı ürünlerde turuncu KAMPANYA etiketi
            e.CellStyle.BackColor = Tema.Vurgu;
            e.CellStyle.ForeColor = Color.White;
            e.CellStyle.Font = Tema.FontRozet;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            aktifKampanyalar = new FiyatHesaplamaServisi(db).AktifKampanyalariGetir();
            tumUrunler = db.Urunler.AsNoTracking().OrderBy(u => u.UrunKodu).ToList();

            var aktifBayiler = db.Bayiler.AsNoTracking()
                .Include(b => b.IskontoGrubu)
                .Where(b => b.Aktif)
                .OrderBy(b => b.Unvan)
                .ToList();

            bayiler.DisplayMember = nameof(BayiSecenegi.Ad);
            bayiler.DataSource = aktifBayiler.Select(b => new BayiSecenegi(b)).ToList();
            bayiler.SelectedIndex = -1;
        }, "Sipariş başlangıç verileri yüklenemedi.");

        UrunleriFiltrele();
        SepetiGoster();
    }

    private Bayi? SeciliBayi() => (bayiler.SelectedItem as BayiSecenegi)?.Bayi;

    private void UrunleriFiltrele()
    {
        var seciliOnceki = (urunler.SelectedItem as UrunSecenegi)?.Urun.Id;
        string metin = ara.Text.Trim();
        var bayi = SeciliBayi();

        var filtrelenen = tumUrunler
            .Where(u => metin.Length == 0 ||
                        u.UrunKodu.Contains(metin, StringComparison.OrdinalIgnoreCase) ||
                        u.Ad.Contains(metin, StringComparison.OrdinalIgnoreCase))
            .Select(u =>
            {
                var fiyat = FiyatHesaplamaServisi.Hesapla(bayi, u, aktifKampanyalar);
                return new UrunSecenegi(u, fiyat);
            })
            .ToList();

        urunler.DisplayMember = nameof(UrunSecenegi.GorunenAd);
        urunler.DataSource = filtrelenen;

        int index = seciliOnceki.HasValue ? filtrelenen.FindIndex(x => x.Urun.Id == seciliOnceki.Value) : -1;
        urunler.SelectedIndex = index;
        FiyatOnizlemesiniGuncelle();
    }

    private void FiyatOnizlemesiniGuncelle()
    {
        fiyatOnizleme.Controls.Clear();
        if (urunler.SelectedItem is not UrunSecenegi secim)
        {
            fiyatOnizleme.Controls.Add(new Label
            {
                Text = "Bayi ve ürün seçildiğinde özel net fiyat burada görünür.",
                ForeColor = Tema.SolukMetin,
                Font = Tema.FontKucuk,
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 0)
            });
            return;
        }

        var f = secim.Fiyat;
        fiyatOnizleme.Controls.Add(Arayuz.FiyatSeridiOlustur(
            f.ListeFiyati, f.NetFiyat, f.ToplamIndirimOrani, f.KampanyaVar, f.KampanyaAdi));
    }

    private void SepeteEkle()
    {
        if (SeciliBayi() == null || urunler.SelectedItem is not UrunSecenegi secim)
        {
            Arayuz.Uyari(this, "Önce bayi ve ürün seçin.");
            return;
        }
        sepetAdetleri.TryGetValue(secim.Urun.Id, out int mevcut);
        long miktar = (long)adet.Value + mevcut;
        if (miktar > secim.Urun.Stok)
        {
            Arayuz.Uyari(this, $"Bu ürün için kullanılabilir adet {secim.Urun.Stok}.");
            return;
        }
        sepetAdetleri[secim.Urun.Id] = (int)miktar;
        SepetiGoster(secim.Urun.Id);
    }

    private void AdediDegistir()
    {
        if (tablo.CurrentRow?.DataBoundItem is not SepetSatiri satir)
        {
            Arayuz.Uyari(this, "Adedini değiştirmek için bir sepet satırı seçin.");
            return;
        }
        if (adet.Value > satir.Stok)
        {
            Arayuz.Uyari(this, $"Bu ürün için kullanılabilir adet {satir.Stok}.");
            return;
        }
        sepetAdetleri[satir.UrunId] = (int)adet.Value;
        SepetiGoster(satir.UrunId);
    }

    private void SepettenCikar()
    {
        if (tablo.CurrentRow?.DataBoundItem is SepetSatiri satir)
        {
            sepetAdetleri.Remove(satir.UrunId);
            SepetiGoster();
        }
    }

    private void SepetiGoster(int? seciliUrunId = null)
    {
        var bayi = SeciliBayi();
        var satirlar = new List<SepetSatiri>();

        foreach (var (urunId, urunAdet) in sepetAdetleri)
        {
            var urun = tumUrunler.FirstOrDefault(u => u.Id == urunId);
            if (urun == null)
                continue;
            var f = FiyatHesaplamaServisi.Hesapla(bayi, urun, aktifKampanyalar);
            decimal satirToplami = Math.Round(f.NetFiyat * urunAdet, 2, MidpointRounding.AwayFromZero);
            satirlar.Add(new SepetSatiri(
                urun.Id,
                $"{urun.UrunKodu} · {urun.Ad}",
                f.KampanyaVar ? "KAMPANYA" : "",
                f.KampanyaVar,
                urunAdet,
                f.ListeFiyati,
                f.NetFiyat,
                f.ToplamIndirimOrani,
                f.ToplamIndirimOrani > 0 ? $"%{f.ToplamIndirimOrani:0.##} indirim" : "—",
                satirToplami,
                urun.Stok));
        }

        tablo.DataSource = satirlar;
        if (seciliUrunId.HasValue)
        {
            int sira = satirlar.FindIndex(k => k.UrunId == seciliUrunId);
            if (sira >= 0)
                tablo.CurrentCell = tablo.Rows[sira].Cells[0];
        }
        toplam.Text = $"Genel Toplam: {Arayuz.ParaYaz(satirlar.Sum(k => k.NetTutar))}";
    }

    private void Kaydet()
    {
        var bayi = SeciliBayi();
        if (bayi == null)
        {
            Arayuz.Uyari(this, "Bir bayi seçin.");
            return;
        }
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var siparis = new SiparisServisi(db).Kaydet(bayi.Id, sepetAdetleri);
            KaydedilenSiparisNo = $"{siparis.SiparisNo} ({Arayuz.ParaYaz(siparis.ToplamTutar)})";
        }, "Sipariş kaydedilemedi. Veritabanı bağlantısını kontrol edip tekrar deneyin."))
        {
            DialogResult = DialogResult.OK;
        }
    }

    private sealed record BayiSecenegi(Bayi Bayi)
    {
        public string Ad => Bayi.IskontoGrubu != null
            ? $"{Bayi.BayiKodu} · {Bayi.Unvan} [{Bayi.IskontoGrubu.Ad} %{Bayi.IskontoGrubu.IskontoOrani:0.##}]"
            : $"{Bayi.BayiKodu} · {Bayi.Unvan} [%{Bayi.IskontoOrani:0.##}]";
    }

    private sealed record UrunSecenegi(Urun Urun, FiyatSonucu Fiyat)
    {
        public string GorunenAd =>
            $"{Urun.UrunKodu} · {Urun.Ad} — {Arayuz.ParaYaz(Fiyat.NetFiyat)}" +
            (Fiyat.KampanyaVar ? " [KAMPANYA]" : "") +
            $" (Stok: {Urun.Stok})";
    }

    private sealed record SepetSatiri(
        int UrunId, string UrunAdi, string KampanyaEtiketi, bool KampanyaVar,
        int Adet, decimal ListeFiyati, decimal NetBirimFiyat,
        decimal ToplamIndirimOrani, string IndirimRozeti, decimal NetTutar, int Stok);
}
