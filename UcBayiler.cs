using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class UcBayiler : UserControl
{
    private readonly TextBox ara = new() { PlaceholderText = "Kod, unvan, yetkili veya şehir", Width = 230, Font = Tema.FontNormal };
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("BayiKodu", "Bayi kodu", 80),
        Arayuz.Kolon("Unvan", "Unvan", 150),
        Arayuz.Kolon("YetkiliKisi", "Yetkili", 100),
        Arayuz.Kolon("Telefon", "Telefon", 95),
        Arayuz.Kolon("Sehir", "Şehir", 75),
        Arayuz.Kolon("GrupAdi", "İskonto grubu", 105),
        Arayuz.Kolon("IskontoOrani", "İskonto %", 65, "N2"),
        Arayuz.Kolon("Durum", "Durum", 65));

    public UcBayiler()
    {
        Arayuz.Sayfa(this, "Bayi Yönetimi", Arayuz.AracCubugu(
            ara,
            Arayuz.Dugme("Ara", Listele, ikincil: true),
            Arayuz.Dugme("Yeni bayi", () => DetayAc(null)),
            Arayuz.Dugme("Düzenle", Duzenle, ikincil: true),
            Arayuz.Dugme("Pasife al", PasifeAl, ikincil: true)), tablo);

        ara.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Listele();
            }
        };
        tablo.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.CellStyle == null)
                return;
            if (tablo.Columns[e.ColumnIndex].Name == "Durum" && tablo.Rows[e.RowIndex].DataBoundItem is BayiSatiri satir)
            {
                e.Value = satir.Bayi.Aktif ? "Aktif" : "Pasif";
                e.FormattingApplied = true;
                e.CellStyle.BackColor = satir.Bayi.Aktif ? Tema.BasariAcik : Tema.GriAcik;
                e.CellStyle.ForeColor = satir.Bayi.Aktif ? Tema.Basari : Tema.Gri;
                e.CellStyle.Font = Tema.FontKalin;
            }
        };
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
        string metin = ara.Text.Trim();
        var liste = db.Bayiler.AsNoTracking()
            .Include(b => b.IskontoGrubu)
            .Where(b => b.BayiKodu.Contains(metin) || b.Unvan.Contains(metin) ||
                        b.YetkiliKisi.Contains(metin) || b.Sehir.Contains(metin))
            .OrderBy(b => b.BayiKodu)
            .ToList();

        tablo.DataSource = liste.Select(b => new BayiSatiri(
            b,
            b.BayiKodu,
            b.Unvan,
            b.YetkiliKisi,
            b.Telefon,
            b.Sehir,
            b.IskontoGrubu?.Ad ?? "Özel oran",
            b.IskontoGrubu?.IskontoOrani ?? b.IskontoOrani)).ToList();
    }, "Bayiler listelenemedi. Veritabanı bağlantısını kontrol edin.");

    private Bayi? SeciliBayi() => (tablo.CurrentRow?.DataBoundItem as BayiSatiri)?.Bayi;

    private void Duzenle()
    {
        var bayi = SeciliBayi();
        if (bayi == null)
        {
            Arayuz.Uyari(this, "Düzenlemek için bir bayi seçin.");
            return;
        }
        DetayAc(bayi);
    }

    private void DetayAc(Bayi? bayi)
    {
        using var form = new FrmBayiDetay(bayi);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Listele();
            Arayuz.Basari(this, bayi == null ? "Yeni bayi kaydedildi." : "Bayi bilgileri güncellendi.");
        }
    }

    private void PasifeAl()
    {
        var bayi = SeciliBayi();
        if (bayi == null || !bayi.Aktif)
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

    private sealed record BayiSatiri(
        Bayi Bayi, string BayiKodu, string Unvan, string YetkiliKisi,
        string Telefon, string Sehir, string GrupAdi, decimal IskontoOrani);
}
