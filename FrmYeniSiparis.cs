using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class FrmYeniSiparis : Form
{
    private readonly ComboBox bayiler = Arayuz.Secim(250);
    private readonly ComboBox urunler = Arayuz.Secim(300);
    private readonly TextBox ara = new() { PlaceholderText = "Ürün kodu veya adı", Width = 185 };
    private readonly NumericUpDown adet = Arayuz.Sayi(1, int.MaxValue);
    private readonly Label toplam = Arayuz.Etiket("");
    private readonly Dictionary<int, SepetSatiri> sepet = [];
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("UrunAdi", "Ürün", 220), Arayuz.Kolon("Adet", "Adet", 55),
        Arayuz.Kolon("BirimFiyat", "Liste fiyatı", 100, Arayuz.Para),
        Arayuz.Kolon("IskontoOrani", "İskonto %", 75, "N2"),
        Arayuz.Kolon("NetTutar", "Net tutar", 100, Arayuz.Para));

    public FrmYeniSiparis()
    {
        Text = "Yeni sipariş";
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(965, 590);
        MinimumSize = new Size(885, 465);

        var secimler = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 3 };
        secimler.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Bayi"), bayiler), 0, 0);
        secimler.Controls.Add(Arayuz.AracCubugu(ara, Arayuz.Dugme("Ürün ara", UrunleriYukle), urunler), 0, 1);
        secimler.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Adet"), adet,
            Arayuz.Dugme("Sepete ekle", SepeteEkle), Arayuz.Dugme("Adedi değiştir", AdediDegistir),
            Arayuz.Dugme("Sepetten çıkar", SepettenCikar)), 0, 2);

        var duzen = Arayuz.Sayfa(this, "Yeni sipariş", secimler, tablo);
        duzen.RowCount = 4;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.Controls.Add(Arayuz.AracCubugu(Arayuz.Dugme("Siparişi kaydet", Kaydet), toplam), 0, 3);

        bayiler.SelectedIndexChanged += (_, _) => SepetiGoster();
        tablo.SelectionChanged += (_, _) =>
        {
            if (tablo.CurrentRow?.DataBoundItem is SepetSatiri satir)
                adet.Value = satir.Adet;
        };
        ara.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UrunleriYukle();
            }
        };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            bayiler.DisplayMember = nameof(BayiSecenegi.Ad);
            bayiler.DataSource = db.Bayiler.AsNoTracking().Where(b => b.Aktif).OrderBy(b => b.Unvan)
                .Select(b => new BayiSecenegi(b.Id, b.BayiKodu + " · " + b.Unvan, b.IskontoOrani)).ToList();
            bayiler.SelectedIndex = -1;
        }, "Aktif bayiler yüklenemedi.");
        UrunleriYukle();
        SepetiGoster();
    }

    private void UrunleriYukle() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        string metin = ara.Text.Trim();
        urunler.DisplayMember = nameof(UrunSecenegi.GorunenAd);
        urunler.DataSource = db.Urunler.AsNoTracking().Where(u => u.UrunKodu.Contains(metin) || u.Ad.Contains(metin))
            .OrderBy(u => u.UrunKodu)
            .Select(u => new UrunSecenegi(u.Id, u.UrunKodu + " · " + u.Ad, u.Fiyat, u.Stok)).ToList();
        urunler.SelectedIndex = -1;
    }, "Ürünler yüklenemedi.");

    private void SepeteEkle()
    {
        if (bayiler.SelectedItem is not BayiSecenegi bayi || urunler.SelectedItem is not UrunSecenegi urun)
        {
            Arayuz.Uyari(this, "Önce bayi ve ürün seçin.");
            return;
        }
        sepet.TryGetValue(urun.Id, out var mevcut);
        long miktar = (long)adet.Value + (mevcut?.Adet ?? 0);
        if (miktar > urun.Stok)
        {
            Arayuz.Uyari(this, $"Bu ürün için kullanılabilir adet {urun.Stok}.");
            return;
        }
        sepet[urun.Id] = new SepetSatiri(urun.Id, urun.Ad, (int)miktar, urun.Fiyat, bayi.Iskonto, urun.Stok);
        SepetiGoster(urun.Id);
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
        sepet[satir.UrunId] = satir with { Adet = (int)adet.Value };
        SepetiGoster(satir.UrunId);
    }

    private void SepettenCikar()
    {
        if (tablo.CurrentRow?.DataBoundItem is SepetSatiri satir)
        {
            sepet.Remove(satir.UrunId);
            SepetiGoster();
        }
    }

    private void SepetiGoster(int? seciliUrunId = null)
    {
        decimal iskonto = (bayiler.SelectedItem as BayiSecenegi)?.Iskonto ?? 0;
        var satirlar = sepet.Values.Select(k => k with { IskontoOrani = iskonto }).ToList();
        tablo.DataSource = satirlar;
        if (seciliUrunId.HasValue)
        {
            int sira = satirlar.FindIndex(k => k.UrunId == seciliUrunId);
            if (sira >= 0)
                tablo.CurrentCell = tablo.Rows[sira].Cells[0];
        }
        toplam.Text = $"Toplam {Arayuz.ParaYaz(satirlar.Sum(k => k.NetTutar))}";
    }

    private void Kaydet()
    {
        if (bayiler.SelectedItem is not BayiSecenegi bayi)
        {
            Arayuz.Uyari(this, "Bir bayi seçin.");
            return;
        }
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var servis = new SiparisServisi(db);
            var siparis = servis.Kaydet(bayi.Id, sepet.ToDictionary(k => k.Key, k => k.Value.Adet));
            MessageBox.Show(this, $"{siparis.SiparisNo} kaydedildi. Toplam {Arayuz.ParaYaz(siparis.ToplamTutar)}.",
                "Sipariş kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }, "Sipariş kaydedilemedi. Veritabanı bağlantısını kontrol edip tekrar deneyin."))
            DialogResult = DialogResult.OK;
    }

    private sealed record BayiSecenegi(int Id, string Ad, decimal Iskonto);
    private sealed record UrunSecenegi(int Id, string Ad, decimal Fiyat, int Stok)
    {
        public string GorunenAd => $"{Ad} ({Stok} adet)";
    }
    private sealed record SepetSatiri(int UrunId, string UrunAdi, int Adet, decimal BirimFiyat,
        decimal IskontoOrani, int Stok)
    {
        public decimal NetTutar => SiparisServisi.NetTutarHesapla(BirimFiyat, Adet, IskontoOrani);
    }
}
