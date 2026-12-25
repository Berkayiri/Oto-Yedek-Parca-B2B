using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Bayi (müşteri) listesi. Her bayinin borcu ve risk limitinin doluluğu burada görünür.</summary>
public class UcBayiler : UserControl
{
    private readonly TextBox ara = new() { PlaceholderText = "Kod, unvan, yetkili veya şehir", Width = 250 };
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("BayiKodu", "Bayi kodu", 75), Arayuz.Kolon("Unvan", "Unvan", 150), Arayuz.Kolon("YetkiliKisi", "Yetkili", 95),
        Arayuz.Kolon("Telefon", "Telefon", 95), Arayuz.Kolon("Sehir", "Şehir", 65), Arayuz.Kolon("Grup", "İskonto", 95),
        Arayuz.Kolon("RiskLimiti", "Risk limiti", 95, Arayuz.Para), Arayuz.Kolon("Bakiye", "Güncel borç", 95, Arayuz.Para),
        Arayuz.Kolon("Risk", "Risk", 60), Arayuz.Kolon("Durum", "Durum", 60));

    public UcBayiler()
    {
        Arayuz.Sayfa(this, "Bayiler", Arayuz.AracCubugu(ara,
            Arayuz.Dugme("Ara", Listele, ikincil: true, Simge.Ara),
            Arayuz.Dugme("Yeni bayi", () => DetayAc(null), simge: Simge.Ekle),
            Arayuz.Dugme("Düzenle", Duzenle, ikincil: true, Simge.Duzenle),
            Arayuz.Dugme("Pasife al", PasifeAl, ikincil: true),
            Arayuz.ExcelDugmesi(tablo, "Bayiler")), tablo,
            "Risk limiti dolan bayiye sipariş girilemez. Kontrol otomatiktir.");

        ara.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Listele(); } };
        tablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Duzenle(); };
        Arayuz.RozetSutunu(tablo, "Durum", d => (string?)d == "Aktif"
            ? ("Aktif", Tema.BasariAcik, Tema.Basari) : ("Pasif", Tema.GriAcik, Tema.Gri));
        // %90 üstü kırmızı, %70 üstü turuncu, altı yeşil
        Arayuz.RozetSutunu(tablo, "Risk", d => d is int yuzde
            ? yuzde >= 90 ? ($"%{yuzde}", Tema.HataAcik, Tema.Hata)
            : yuzde >= 70 ? ($"%{yuzde}", Tema.UyariAcik, Tema.VurguKoyu)
            : ($"%{yuzde}", Tema.BasariAcik, Tema.Basari) : null);
    }

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); Listele(); }

    private void Listele() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        string metin = ara.Text.Trim();
        var bayiler = db.Bayiler.AsNoTracking().Include(b => b.IskontoGrubu)
            .Where(b => b.BayiKodu.Contains(metin) || b.Unvan.Contains(metin) || b.YetkiliKisi.Contains(metin) || b.Sehir.Contains(metin))
            .OrderBy(b => b.BayiKodu).ToList();
        var bakiyeler = new CariServisi(db).TumBakiyeler();

        tablo.DataSource = bayiler.Select(b =>
        {
            var risk = new RiskDurumu(b.RiskLimiti, bakiyeler.GetValueOrDefault(b.Id));
            string grup = b.IskontoGrubu == null ? $"%{b.IskontoOrani:0.##}" : $"{b.IskontoGrubu.Ad} (%{b.IskontoGrubu.IskontoOrani:0.##})";
            return new Satir(b, b.BayiKodu, b.Unvan, b.YetkiliKisi, b.Telefon, b.Sehir, grup,
                risk.Limit, risk.Bakiye, risk.DolulukYuzdesi, b.Aktif ? "Aktif" : "Pasif");
        }).ToList();
    }, "Bayiler listelenemedi. Veritabanı bağlantısını kontrol edin.");

    private Bayi? SeciliBayi() => (tablo.CurrentRow?.DataBoundItem as Satir)?.Bayi;

    private void Duzenle()
    {
        if (SeciliBayi() is { } bayi)
            DetayAc(bayi);
        else
            Arayuz.Uyari(this, "Düzenlemek için bir bayi seçin.");
    }

    private void DetayAc(Bayi? bayi)
    {
        using var form = new FrmBayiDetay(bayi);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Listele();
        Arayuz.Basari(this, "Bayi kaydedildi.");
    }

    private void PasifeAl()
    {
        if (SeciliBayi() is not { Aktif: true } bayi)
        {
            Arayuz.Uyari(this, "Pasife almak için aktif bir bayi seçin.");
            return;
        }
        if (!Arayuz.Onay(this, $"{bayi.Unvan} pasife alınsın mı?"))
            return;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new BayiServisi(db).PasifeAl(bayi.Id);
        }, "Bayi pasife alınamadı."))
        {
            Listele();
            Arayuz.Basari(this, $"{bayi.Unvan} pasife alındı.");
        }
    }

    private sealed record Satir(Bayi Bayi, string BayiKodu, string Unvan, string YetkiliKisi, string Telefon, string Sehir,
        string Grup, decimal RiskLimiti, decimal Bakiye, int Risk, string Durum);
}
