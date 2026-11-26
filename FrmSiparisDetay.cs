using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class FrmSiparisDetay : Form
{
    private readonly int siparisId;
    private readonly Label bilgi = Arayuz.Etiket("");
    private readonly ComboBox durum = Arayuz.Secim(165);
    private readonly Button kaydet;
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Urun", "Ürün", 200), Arayuz.Kolon("Adet", "Adet", 55),
        Arayuz.Kolon("BirimFiyat", "Liste fiyatı", 100, Arayuz.Para),
        Arayuz.Kolon("IskontoOrani", "İskonto %", 75, "N2"), Arayuz.Kolon("NetTutar", "Net tutar", 100, Arayuz.Para));

    public FrmSiparisDetay() : this(0) { }

    public FrmSiparisDetay(int siparisId)
    {
        this.siparisId = siparisId;
        Text = "Sipariş detayı";
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(850, 465);
        MinimumSize = new Size(695, 365);
        SiparisGorunumu.DurumSecenekleri(durum);
        kaydet = Arayuz.Dugme("Durumu kaydet", DurumuKaydet);
        kaydet.Enabled = false;
        var duzen = Arayuz.Sayfa(this, "Sipariş Detayı", Arayuz.AracCubugu(bilgi), tablo);
        duzen.RowCount = 4;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.Controls.Add(Arayuz.AracCubugu(durum, kaydet), 0, 3);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Arayuz.Calistir(this, Yukle, "Sipariş detayı yüklenemedi.");
    }

    private void Yukle()
    {
        using var db = new AppDbContext();
        var siparis = db.Siparisler.AsNoTracking().Include(s => s.Bayi)
            .Include(s => s.Kalemler).ThenInclude(k => k.Urun)
            .SingleOrDefault(s => s.Id == siparisId) ?? throw new IslemUyarisi("Sipariş bulunamadı.");

        bilgi.Text = $"{siparis.SiparisNo}   ·   {siparis.Bayi.Unvan}   ·   {siparis.Tarih:dd.MM.yyyy}   ·   {Arayuz.ParaYaz(siparis.ToplamTutar)}";
        durum.SelectedIndex = (int)siparis.Durum;
        durum.Enabled = kaydet.Enabled = siparis.Durum != SiparisDurumu.Iptal;
        tablo.DataSource = siparis.Kalemler.Select(k => new
        {
            Urun = $"{k.Urun.UrunKodu} · {k.Urun.Ad}", k.Adet, k.BirimFiyat, k.IskontoOrani, k.NetTutar
        }).ToList();
    }

    private void DurumuKaydet()
    {
        if (SiparisGorunumu.SecilenDurum(durum) is not SiparisDurumu yeniDurum)
            return;
        if (yeniDurum == SiparisDurumu.Iptal && !Arayuz.Onay(this, "Sipariş iptal edilsin mi?"))
            return;

        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new SiparisServisi(db).DurumDegistir(siparisId, yeniDurum);
        }, "Sipariş durumu kaydedilemedi."))
            DialogResult = DialogResult.OK;
    }
}
