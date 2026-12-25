using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Programa giriş yapabilen personelin listesi. Yalnızca yönetici görür.</summary>
public class UcKullanicilar : UserControl
{
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("KullaniciAdi", "Kullanıcı adı"), Arayuz.Kolon("AdSoyad", "Ad soyad", 150),
        Arayuz.Kolon("Rol", "Rol", 80), Arayuz.Kolon("SonGiris", "Son giriş", 110, "dd.MM.yyyy HH:mm"),
        Arayuz.Kolon("Durum", "Durum", 70));

    public UcKullanicilar()
    {
        Arayuz.Sayfa(this, "Kullanıcılar", Arayuz.AracCubugu(
            Arayuz.Dugme("Yeni kullanıcı", () => DetayAc(null), simge: Simge.Ekle),
            Arayuz.Dugme("Düzenle", Duzenle, ikincil: true, Simge.Duzenle)), tablo,
            "Satış sipariş girer, Depo stok yönetir, Muhasebe tahsilat ve limitlere bakar, Yönetici her şeyi yapar.");
        Arayuz.RozetSutunu(tablo, "Durum", d => (string?)d == "Aktif"
            ? ("Aktif", Tema.BasariAcik, Tema.Basari) : ("Pasif", Tema.GriAcik, Tema.Gri));
        tablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Duzenle(); };
    }

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); Listele(); }

    private void Listele() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        tablo.DataSource = db.Kullanicilar.AsNoTracking().OrderBy(k => k.KullaniciAdi).ToList()
            .Select(k => new Satir(k, k.KullaniciAdi, k.AdSoyad, Oturum.RolAdi(k.Rol), k.SonGiris, k.Aktif ? "Aktif" : "Pasif")).ToList();
    }, "Kullanıcılar listelenemedi.");

    private void Duzenle()
    {
        if (tablo.CurrentRow?.DataBoundItem is Satir satir)
            DetayAc(satir.Kullanici);
    }

    private void DetayAc(Kullanici? kullanici)
    {
        using var form = new FrmKullaniciDetay(kullanici);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Listele();
        Arayuz.Basari(this, "Kullanıcı kaydedildi.");
    }

    private sealed record Satir(Kullanici Kullanici, string KullaniciAdi, string AdSoyad, string Rol, DateTime? SonGiris, string Durum);
}
