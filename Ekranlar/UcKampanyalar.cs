using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Kampanyaların listelendiği ve yönetildiği ekran.
/// Durum kolonu renklidir: Aktif (yeşil), Yakında (mavi), Süresi Doldu (gri).
/// </summary>
public class UcKampanyalar : UserControl
{
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Ad", "Kampanya adı", 190),
        Arayuz.Kolon("BaslangicTarihi", "Başlangıç", 95, Arayuz.Tarih),
        Arayuz.Kolon("BitisTarihi", "Bitiş", 95, Arayuz.Tarih),
        Arayuz.Kolon("IndirimOrani", "İndirim %", 80, "N2"),
        Arayuz.Kolon("UrunSayisi", "Ürün sayısı", 80),
        Arayuz.Kolon("Durum", "Durum", 105));

    public UcKampanyalar()
    {
        Arayuz.Sayfa(this, "Kampanya Yönetimi", Arayuz.AracCubugu(
            Arayuz.Dugme("Yeni kampanya", () => DetayAc(null), simge: Simge.Ekle),
            Arayuz.Dugme("Düzenle", Duzenle, ikincil: true, Simge.Duzenle),
            Arayuz.Dugme("Sil", Sil, ikincil: true, Simge.Sil),
            Arayuz.Dugme("Yenile", Listele, ikincil: true, Simge.Yenile)), tablo);

        tablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Duzenle(); };
        // Aktif (yeşil), Yakında (mavi), Süresi Doldu / Pasif (gri)
        Arayuz.RozetSutunu(tablo, "Durum", d => d is not KampanyaDurumu durum ? null : durum switch
        {
            KampanyaDurumu.Aktif => (KampanyaServisi.DurumAdi(durum), Tema.BasariAcik, Tema.Basari),
            KampanyaDurumu.Yakinda => (KampanyaServisi.DurumAdi(durum), Tema.BilgiAcik, Tema.Bilgi),
            _ => (KampanyaServisi.DurumAdi(durum), Tema.GriAcik, Tema.Gri)
        });
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Listele();
    }

    private void Listele() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        var kampanyalar = db.Kampanyalar.AsNoTracking()
            .Include(k => k.KampanyaUrunler)
            .OrderByDescending(k => k.BaslangicTarihi)
            .ToList();

        tablo.DataSource = kampanyalar.Select(k => new KampanyaSatiri(
            k.Id,
            k.Ad,
            k.BaslangicTarihi,
            k.BitisTarihi,
            k.IndirimOrani,
            k.KampanyaUrunler.Count,
            KampanyaServisi.DurumHesapla(k))).ToList();
    }, "Kampanyalar listelenemedi.");

    private KampanyaSatiri? Secili() => tablo.CurrentRow?.DataBoundItem as KampanyaSatiri;

    private void Duzenle()
    {
        var secili = Secili();
        if (secili == null)
        {
            Arayuz.Uyari(this, "Düzenlemek için bir kampanya seçin.");
            return;
        }
        DetayAc(secili.Id);
    }

    private void DetayAc(int? kampanyaId)
    {
        using var form = new FrmKampanyaDetay(kampanyaId);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Listele();
            Arayuz.Basari(this, kampanyaId.HasValue ? "Kampanya güncellendi." : "Yeni kampanya oluşturuldu.");
        }
    }

    private void Sil()
    {
        var secili = Secili();
        if (secili == null)
        {
            Arayuz.Uyari(this, "Silmek için bir kampanya seçin.");
            return;
        }
        if (!Arayuz.Onay(this, $"\"{secili.Ad}\" kampanyası silinsin mi?"))
            return;

        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new KampanyaServisi(db).Sil(secili.Id);
        }, "Kampanya silinemedi."))
        {
            Listele();
            Arayuz.Basari(this, "Kampanya silindi.");
        }
    }

    private sealed record KampanyaSatiri(
        int Id, string Ad, DateTime BaslangicTarihi, DateTime BitisTarihi,
        decimal IndirimOrani, int UrunSayisi, KampanyaDurumu Durum);
}
