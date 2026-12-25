using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class UcSiparisler : UserControl
{
    private readonly ComboBox durum = Arayuz.Secim(175);
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("SiparisNo", "Sipariş no", 150), Arayuz.Kolon("BayiAdi", "Bayi", 150),
        Arayuz.Kolon("Tarih", "Tarih", 85, Arayuz.Tarih), Arayuz.Kolon("Durum", "Durum"),
        Arayuz.Kolon("ToplamTutar", "Toplam", 105, Arayuz.Para));

    public UcSiparisler()
    {
        SiparisGorunumu.DurumSecenekleri(durum, tumu: true);
        Arayuz.Sayfa(this, "Sipariş Yönetimi", Arayuz.AracCubugu(durum,
            Arayuz.Dugme("Yeni sipariş", YeniSiparis), Arayuz.Dugme("Detay ve durum", DetayAc),
            Arayuz.Dugme("Yenile", Listele)), tablo);
        durum.SelectedIndexChanged += (_, _) => Listele();
        tablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) DetayAc(); };
        tablo.CellFormatting += (_, e) =>
        {
            if (e.RowIndex >= 0 && tablo.Columns[e.ColumnIndex].Name == "Durum" &&
                e.Value is SiparisDurumu deger && e.CellStyle != null)
            {
                e.Value = SiparisGorunumu.DurumAdi(deger);
                e.FormattingApplied = true;
                e.CellStyle.BackColor = SiparisGorunumu.DurumRengi(deger);
                e.CellStyle.ForeColor = SiparisGorunumu.DurumYaziRengi(deger);
                e.CellStyle.Font = Tema.FontKalin;
            }
        };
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
        var filtre = SiparisGorunumu.SecilenDurum(durum);
        var sorgu = db.Siparisler.AsNoTracking();
        if (filtre.HasValue)
            sorgu = sorgu.Where(s => s.Durum == filtre.Value);

        tablo.DataSource = sorgu.OrderByDescending(s => s.Tarih).ThenByDescending(s => s.Id)
            .Select(s => new SiparisSatiri(s.Id, s.SiparisNo, s.Bayi.Unvan, s.Tarih, s.Durum, s.ToplamTutar))
            .ToList();
    }, "Siparişler listelenemedi. Veritabanı bağlantısını kontrol edin.");

    private void YeniSiparis()
    {
        using var form = new FrmYeniSiparis();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            durum.SelectedIndex = 0;
            Listele();
            Arayuz.Basari(this, $"Sipariş kaydedildi: {form.KaydedilenSiparisNo}");
        }
    }

    private void DetayAc()
    {
        if (tablo.CurrentRow?.DataBoundItem is not SiparisSatiri siparis)
        {
            Arayuz.Uyari(this, "Detayını görmek için bir sipariş seçin.");
            return;
        }
        using var form = new FrmSiparisDetay(siparis.Id);
        if (form.ShowDialog(this) == DialogResult.OK)
            Listele();
    }

    private sealed record SiparisSatiri(int Id, string SiparisNo, string BayiAdi, DateTime Tarih,
        SiparisDurumu Durum, decimal ToplamTutar);
}
