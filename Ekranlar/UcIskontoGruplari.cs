using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// İskonto gruplarının listelendiği, eklendiği, düzenlendiği ve silindiği ekran.
/// </summary>
public class UcIskontoGruplari : UserControl
{
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Ad", "Grup adı", 120),
        Arayuz.Kolon("IskontoOrani", "İskonto %", 85, "N2"),
        Arayuz.Kolon("BayiSayisi", "Bağlı bayi", 85),
        Arayuz.Kolon("Aciklama", "Açıklama", 240));

    public UcIskontoGruplari()
    {
        Arayuz.Sayfa(this, "İskonto Grupları", Arayuz.AracCubugu(
            Arayuz.Dugme("Yeni grup", () => DetayAc(null), simge: Simge.Ekle),
            Arayuz.Dugme("Düzenle", Duzenle, ikincil: true, Simge.Duzenle),
            Arayuz.Dugme("Sil", Sil, ikincil: true, Simge.Sil),
            Arayuz.Dugme("Yenile", Listele, ikincil: true, Simge.Yenile)), tablo);

        tablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Duzenle(); };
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
        tablo.DataSource = db.IskontoGruplari.AsNoTracking()
            .OrderByDescending(g => g.IskontoOrani)
            .Select(g => new GrupSatiri(g.Id, g.Ad, g.IskontoOrani, g.Bayiler.Count, g.Aciklama))
            .ToList();
    }, "İskonto grupları listelenemedi.");

    private GrupSatiri? Secili() => tablo.CurrentRow?.DataBoundItem as GrupSatiri;

    private void Duzenle()
    {
        var secili = Secili();
        if (secili == null)
        {
            Arayuz.Uyari(this, "Düzenlemek için bir iskonto grubu seçin.");
            return;
        }
        DetayAc(secili.Id);
    }

    private void DetayAc(int? grupId)
    {
        using var form = new FrmIskontoGrubuDetay(grupId);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Listele();
            Arayuz.Basari(this, grupId.HasValue ? "İskonto grubu güncellendi." : "Yeni iskonto grubu eklendi.");
        }
    }

    private void Sil()
    {
        var secili = Secili();
        if (secili == null)
        {
            Arayuz.Uyari(this, "Silmek için bir iskonto grubu seçin.");
            return;
        }
        if (!Arayuz.Onay(this, $"\"{secili.Ad}\" iskonto grubu silinsin mi?"))
            return;

        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new IskontoGrubuServisi(db).Sil(secili.Id);
        }, "İskonto grubu silinemedi."))
        {
            Listele();
            Arayuz.Basari(this, "İskonto grubu silindi.");
        }
    }

    private sealed record GrupSatiri(int Id, string Ad, decimal IskontoOrani, int BayiSayisi, string Aciklama);
}
