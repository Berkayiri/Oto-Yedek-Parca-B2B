using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Yeni sipariş penceresi. Üstte bayi ve risk durumu, solda ürün listesi, sağda sepet bulunur.
/// Ürüne çift tıklamak sepete ekler, sepette adet doğrudan yazılarak değiştirilir.
/// </summary>
public class FrmYeniSiparis : Form
{
    private readonly ComboBox bayiler = Arayuz.Secim(360);
    private readonly RiskCubugu riskCubugu = new() { Margin = new Padding(16, 3, 3, 3) };
    private readonly TextBox ara = new() { PlaceholderText = "Parça kodu, OEM no, ad veya marka", Width = 250 };
    private readonly NumericUpDown adet = Arayuz.Sayi(1, 1_000_000);
    private readonly TextBox notlar = new() { MaxLength = 300, PlaceholderText = "Sipariş notu", Width = 300 };
    private readonly Label toplam = new() { AutoSize = true, Font = Tema.FontAltBaslik, ForeColor = Tema.AnaRenk, Margin = new Padding(12, 8, 4, 0) };
    private readonly Label uyari = new() { AutoSize = true, Font = Tema.FontKalin, ForeColor = Tema.Hata, Margin = new Padding(12, 2, 4, 0) };
    private readonly Button kaydet;

    private List<Kampanya> aktifKampanyalar = [];
    private Dictionary<int, Urun> urunler = [];
    private RiskDurumu? risk;
    private readonly Dictionary<int, int> sepet = []; // Ürün Id -> adet

    private readonly DataGridView urunTablo = Arayuz.Tablo(
        Arayuz.Kolon("Kod", "Parça kodu", 122), Arayuz.Kolon("Ad", "Ürün", 140), Arayuz.Kolon("Marka", "Marka", 70),
        Arayuz.Kolon("Stok", "Stok", 80), Arayuz.Kolon("ListeFiyati", "Liste", 80, Arayuz.Para),
        Arayuz.Kolon("NetFiyat", "Net fiyat", 85, Arayuz.Para), Arayuz.Kolon("Indirim", "İndirim", 85));
    private readonly DataGridView sepetTablo = Arayuz.Tablo(
        Arayuz.Kolon("Urun", "Ürün", 215), Arayuz.Kolon("Adet", "Adet", 50),
        Arayuz.Kolon("NetFiyat", "Net fiyat", 75, Arayuz.Para), Arayuz.Kolon("Tutar", "Tutar", 85, Arayuz.Para));

    public string? KaydedilenSiparisNo { get; private set; }

    public FrmYeniSiparis()
    {
        Text = "Yeni sipariş";
        StartPosition = FormStartPosition.CenterParent;
        Font = Tema.FontNormal;
        BackColor = Tema.Zemin;
        ShowInTaskbar = false;
        ClientSize = new Size(1400, 720);
        MinimumSize = new Size(1080, 560);
        kaydet = Arayuz.Dugme("Siparişi kaydet", Kaydet, simge: Simge.Onay);
        adet.Width = 75;

        var ust = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
        ust.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Bayi", kalin: true), bayiler, riskCubugu));
        ust.Controls.Add(Arayuz.AracCubugu(ara, Arayuz.Dugme("Ara", UrunleriGoster, ikincil: true, Simge.Ara),
            Arayuz.Etiket("Adet"), adet, Arayuz.Dugme("Sepete ekle", SepeteEkle, simge: Simge.Ekle),
            Arayuz.Dugme("Sepetten çıkar", SepettenCikar, ikincil: true, Simge.Sil)));

        var orta = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        orta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        orta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        var sepetKarti = Arayuz.Kart(sepetTablo, "Sepet");
        sepetKarti.Margin = new Padding(8, 4, 0, 4);
        orta.Controls.Add(Arayuz.Kart(urunTablo, "Ürünler"), 0, 0);
        orta.Controls.Add(sepetKarti, 1, 0);

        var duzen = Arayuz.Sayfa(this, "Yeni Sipariş", ust, orta);
        duzen.RowCount = 5;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.Controls.Add(uyari, 0, 3);
        duzen.Controls.Add(Arayuz.AracCubugu(kaydet, notlar, toplam), 0, 4);

        // Sepette yalnızca adet sütununa yazılabilir
        sepetTablo.ReadOnly = false;
        foreach (DataGridViewColumn sutun in sepetTablo.Columns)
            sutun.ReadOnly = sutun.Name != "Adet";
        sepetTablo.CellEndEdit += AdetYazildi;
        sepetTablo.DataError += (_, e) =>
        {
            // Sayı olmayan bir şey yazılırsa eski adet geri gelir
            e.ThrowException = e.Cancel = false;
            Arayuz.Uyari(this, "Adedi sayı olarak girin.");
        };

        bayiler.SelectedIndexChanged += (_, _) => BayiDegisti();
        urunTablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) SepeteEkle(); };
        ara.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UrunleriGoster(); } };
        Arayuz.RozetSutunu(urunTablo, "Stok", d => d is Urun u ? UrunGorunumu.StokRozeti(u.Stok, u.KritikStok) : null);
        Arayuz.RozetSutunu(urunTablo, "Indirim", d => d is not FiyatSonucu { ToplamIndirimOrani: > 0 } f ? null
            : f.KampanyaVar ? ($"★ %{f.ToplamIndirimOrani:0.#}", Tema.UyariAcik, Tema.VurguKoyu)
            : ($"%{f.ToplamIndirimOrani:0.#}", Tema.BasariAcik, Tema.Basari));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            aktifKampanyalar = new FiyatHesaplamaServisi(db).AktifKampanyalariGetir();
            urunler = db.Urunler.AsNoTracking().Include(u => u.Marka).ToDictionary(u => u.Id);
            bayiler.DisplayMember = nameof(BayiSecenegi.Ad);
            bayiler.DataSource = db.Bayiler.AsNoTracking().Include(b => b.IskontoGrubu).Where(b => b.Aktif)
                .OrderBy(b => b.Unvan).ToList().Select(b => new BayiSecenegi(b, $"{b.BayiKodu} · {b.Unvan}")).ToList();
            bayiler.SelectedIndex = -1;
        }, "Sipariş bilgileri yüklenemedi.");
        BayiDegisti();
    }

    private Bayi? SeciliBayi => (bayiler.SelectedItem as BayiSecenegi)?.Bayi;

    private FiyatSonucu FiyatHesapla(Urun urun) => FiyatHesaplamaServisi.Hesapla(SeciliBayi, urun, aktifKampanyalar);

    /// <summary>Bayi değişince o bayinin fiyatları ve risk durumu yeniden gösterilir.</summary>
    private void BayiDegisti()
    {
        risk = null;
        if (SeciliBayi is { } bayi)
            Arayuz.Calistir(this, () =>
            {
                using var db = new AppDbContext();
                risk = new RiskServisi(db).DurumGetir(bayi);
            }, "Risk durumu okunamadı.");
        riskCubugu.Goster(risk);
        UrunleriGoster();
        SepetiGoster();
    }

    private void UrunleriGoster()
    {
        int? secili = (urunTablo.CurrentRow?.DataBoundItem as UrunSatiriGorunumu)?.Stok.Id;
        string sade = UrunServisi.Sadelestir(ara.Text.Trim());
        string metin = ara.Text.Trim();
        var liste = urunler.Values
            .Where(u => metin.Length == 0 || u.Ad.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
                || (u.Marka?.Ad.Contains(metin, StringComparison.CurrentCultureIgnoreCase) ?? false)
                || sade.Length > 0 && (UrunServisi.Sadelestir(u.UrunKodu).Contains(sade)
                    || UrunServisi.Sadelestir(u.OemNo).Contains(sade) || UrunServisi.Sadelestir(u.DigerOemNolar).Contains(sade)))
            .OrderBy(u => u.UrunKodu)
            .Select(u =>
            {
                var f = FiyatHesapla(u);
                return new UrunSatiriGorunumu(u.UrunKodu, u.Ad, u.Marka?.Ad ?? "", u, f.ListeFiyati, f.NetFiyat, f);
            }).ToList();
        urunTablo.DataSource = liste;
        int sira = liste.FindIndex(u => u.Stok.Id == secili);
        if (sira >= 0)
            urunTablo.CurrentCell = urunTablo.Rows[sira].Cells[0];
    }

    private void SepeteEkle()
    {
        if (SeciliBayi == null)
        {
            Arayuz.Uyari(this, "Önce bayi seçin.");
            return;
        }
        if (urunTablo.CurrentRow?.DataBoundItem is not UrunSatiriGorunumu { Stok: var urun })
        {
            Arayuz.Uyari(this, "Listeden bir ürün seçin.");
            return;
        }
        int yeniAdet = sepet.GetValueOrDefault(urun.Id) + (int)adet.Value;
        if (yeniAdet > urun.Stok)
        {
            Arayuz.Uyari(this, $"{urun.UrunKodu} için stokta {urun.Stok} adet var.");
            return;
        }
        sepet[urun.Id] = yeniAdet;
        adet.Value = 1;
        SepetiGoster();
    }

    private void SepettenCikar()
    {
        if (sepetTablo.CurrentRow?.DataBoundItem is SepetSatiri satir)
            sepet.Remove(satir.UrunId);
        SepetiGoster();
    }

    /// <summary>Sepette elle yazılan adedi kontrol edip sepete işler.</summary>
    private void AdetYazildi(object? sender, DataGridViewCellEventArgs e)
    {
        if (sepetTablo.Rows[e.RowIndex].DataBoundItem is not SepetSatiri satir)
            return;
        int stok = urunler[satir.UrunId].Stok;
        if (satir.Adet >= 1 && satir.Adet <= stok)
            sepet[satir.UrunId] = satir.Adet;
        else
            Arayuz.Uyari(this, $"1 ile {stok} arasında bir adet girin.");
        BeginInvoke(SepetiGoster); // Tablo düzenlemeyi bitirdikten sonra yenilenir
    }

    private void SepetiGoster()
    {
        decimal araToplam = 0, kdv = 0;
        var satirlar = new List<SepetSatiri>();
        foreach (var (urunId, urunAdet) in sepet)
        {
            var urun = urunler[urunId];
            decimal netFiyat = FiyatHesapla(urun).NetFiyat;
            decimal tutar = SiparisServisi.SatirTutari(netFiyat, urunAdet);
            araToplam += tutar;
            kdv += SiparisServisi.KdvHesapla(tutar, urun.KdvOrani);
            satirlar.Add(new SepetSatiri(urunId, $"{urun.UrunKodu} · {urun.Ad}", urunAdet, netFiyat, tutar));
        }
        sepetTablo.DataSource = satirlar;
        decimal genel = araToplam + kdv;
        toplam.Text = $"Ara toplam {Arayuz.ParaYaz(araToplam)}   +   KDV {Arayuz.ParaYaz(kdv)}   =   {Arayuz.ParaYaz(genel)}";

        // Otomatik risk kontrolü: limit aşılırsa kaydet düğmesi kapanır. Son kontrol SiparisServisi'nde tekrar yapılır.
        bool limitAsildi = risk != null && genel > risk.KullanilabilirTutar;
        uyari.Text = limitAsildi
            ? $"Risk limiti {Arayuz.ParaYaz(genel - risk!.KullanilabilirTutar)} aşılıyor. Sepeti azaltın veya önce tahsilat alın." : "";
        kaydet.Enabled = SeciliBayi != null && sepet.Count > 0 && !limitAsildi;
    }

    private void Kaydet()
    {
        if (SeciliBayi is not { } bayi)
            return;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var siparis = new SiparisServisi(db).Kaydet(bayi.Id, sepet, notlar: notlar.Text);
            KaydedilenSiparisNo = $"{siparis.SiparisNo} ({Arayuz.ParaYaz(siparis.ToplamTutar)})";
        }, "Sipariş kaydedilemedi. Tekrar deneyin."))
            DialogResult = DialogResult.OK;
    }

    private sealed record BayiSecenegi(Bayi Bayi, string Ad);
    private sealed record UrunSatiriGorunumu(string Kod, string Ad, string Marka, Urun Stok, decimal ListeFiyati, decimal NetFiyat, FiyatSonucu Indirim);

    private sealed class SepetSatiri(int urunId, string urun, int adet, decimal netFiyat, decimal tutar)
    {
        public int UrunId { get; } = urunId;
        public string Urun { get; } = urun;
        public int Adet { get; set; } = adet;
        public decimal NetFiyat { get; } = netFiyat;
        public decimal Tutar { get; } = tutar;
    }
}
