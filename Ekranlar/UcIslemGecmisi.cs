using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Programda yapılan önemli işlemlerin listesi: kim, ne zaman, ne yaptı.</summary>
public class UcIslemGecmisi : UserControl
{
    private readonly TextBox ara = new() { PlaceholderText = "Kullanıcı, konu veya açıklama", Width = 260 };
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Tarih", "Tarih", 75, "dd.MM.yyyy HH:mm"), Arayuz.Kolon("KullaniciAdi", "Kullanıcı", 60),
        Arayuz.Kolon("Konu", "Konu", 50), Arayuz.Kolon("Aciklama", "Açıklama", 260));

    public UcIslemGecmisi()
    {
        Arayuz.Sayfa(this, "İşlem Geçmişi", Arayuz.AracCubugu(ara,
            Arayuz.Dugme("Ara", Listele, simge: Simge.Ara), Arayuz.ExcelDugmesi(tablo, "IslemGecmisi")), tablo,
            "Son 500 kayıt gösterilir.");
        Arayuz.RozetSutunu(tablo, "Konu", k => ((string)k!, Tema.BilgiAcik, Tema.Bilgi));
        ara.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Listele(); } };
    }

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); Listele(); }

    private void Listele() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        string metin = ara.Text.Trim();
        tablo.DataSource = db.IslemKayitlari.AsNoTracking()
            .Where(k => metin == "" || k.KullaniciAdi.Contains(metin) || k.Konu.Contains(metin) || k.Aciklama.Contains(metin))
            .OrderByDescending(k => k.Id).Take(500).ToList();
    }, "İşlem geçmişi yüklenemedi.");
}
