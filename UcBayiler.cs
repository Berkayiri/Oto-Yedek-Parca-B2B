using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class UcBayiler : UserControl
{
    private readonly TextBox ara = new() { PlaceholderText = "Kod, unvan, yetkili veya şehir", Width = 230 };
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("BayiKodu", "Bayi kodu", 85), Arayuz.Kolon("Unvan", "Unvan", 155),
        Arayuz.Kolon("YetkiliKisi", "Yetkili"), Arayuz.Kolon("Telefon", "Telefon"),
        Arayuz.Kolon("Eposta", "E-posta", 140), Arayuz.Kolon("Sehir", "Şehir", 75),
        Arayuz.Kolon("IskontoOrani", "İskonto %", 65, "N2"), Arayuz.Kolon("Durum", "Durum", 65));

    public UcBayiler()
    {
        Arayuz.Sayfa(this, "Bayi Yönetimi", Arayuz.AracCubugu(ara, Arayuz.Dugme("Ara", Listele),
            Arayuz.Dugme("Yeni bayi", () => DetayAc(null)), Arayuz.Dugme("Düzenle", Duzenle),
            Arayuz.Dugme("Pasife al", PasifeAl)), tablo);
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
            if (e.RowIndex >= 0 && tablo.Columns[e.ColumnIndex].Name == "Durum" &&
                tablo.Rows[e.RowIndex].DataBoundItem is Bayi bayi)
                e.Value = bayi.Aktif ? "Aktif" : "Pasif";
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
        tablo.DataSource = db.Bayiler.AsNoTracking()
            .Where(b => b.BayiKodu.Contains(metin) || b.Unvan.Contains(metin) ||
                        b.YetkiliKisi.Contains(metin) || b.Sehir.Contains(metin))
            .OrderBy(b => b.BayiKodu).ToList();
    }, "Bayiler listelenemedi. Veritabanı bağlantısını kontrol edin.");

    private Bayi? SeciliBayi() => tablo.CurrentRow?.DataBoundItem as Bayi;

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
            Listele();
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
            Listele();
    }
}
