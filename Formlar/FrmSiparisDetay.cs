using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Bir siparişin kalemleri, durumu, kargo bilgisi ve iadeleri.</summary>
public class FrmSiparisDetay : Form
{
    private readonly int siparisId;
    private readonly Label bilgi = Arayuz.Etiket("", kalin: true);
    private readonly Label notlar = Arayuz.Etiket("");
    private readonly Label toplam = Arayuz.Etiket("", kalin: true);
    private readonly ComboBox durum = Arayuz.Secim(150);
    private readonly TextBox kargoFirmasi = new() { MaxLength = 50, Width = 140, PlaceholderText = "Kargo firması" };
    private readonly TextBox takipNo = new() { MaxLength = 50, Width = 150, PlaceholderText = "Takip no" };
    private readonly Button durumKaydet, kargoKaydet, iadeAl;
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("UrunKodu", "Parça kodu", 120), Arayuz.Kolon("UrunAdi", "Ürün", 175), Arayuz.Kolon("Raf", "Raf", 70),
        Arayuz.Kolon("Adet", "Adet", 50, "N0"), Arayuz.Kolon("Iade", "İade", 50, "N0"),
        Arayuz.Kolon("BirimFiyat", "Liste fiyatı", 90, Arayuz.Para), Arayuz.Kolon("Iskonto", "İskonto %", 70, "N2"),
        Arayuz.Kolon("NetTutar", "Net tutar", 95, Arayuz.Para), Arayuz.Kolon("Kdv", "KDV", 85, Arayuz.Para));

    public FrmSiparisDetay(int siparisId)
    {
        this.siparisId = siparisId;
        Text = "Sipariş detayı";
        StartPosition = FormStartPosition.CenterParent;
        Font = Tema.FontNormal;
        BackColor = Tema.Zemin;
        ShowInTaskbar = false;
        ClientSize = new Size(1040, 580);
        MinimumSize = new Size(900, 460);

        durumKaydet = Arayuz.Dugme("Durumu kaydet", DurumuKaydet, simge: Simge.Onay);
        kargoKaydet = Arayuz.Dugme("Kargoyu kaydet", KargoKaydet, ikincil: true);
        iadeAl = Arayuz.Dugme("İade al", IadeAl, ikincil: true, Simge.Iade);
        var ust = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
        ust.Controls.AddRange([bilgi, notlar]);
        var duzen = Arayuz.Sayfa(this, "Sipariş Detayı", ust, tablo);
        duzen.RowCount = 5;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.Controls.Add(toplam, 0, 3);
        duzen.Controls.Add(Arayuz.AracCubugu(durum, durumKaydet, kargoFirmasi, takipNo,
            kargoKaydet, iadeAl,
            Arayuz.Dugme("Fiş", FisGoster, ikincil: true, Simge.Yazdir)), 0, 4);
    }

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); Yukle(); }

    private void Yukle() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        var s = db.Siparisler.AsNoTracking().Include(x => x.Bayi).Include(x => x.Kalemler).ThenInclude(k => k.Urun)
            .SingleOrDefault(x => x.Id == siparisId) ?? throw new IslemUyarisi("Sipariş bulunamadı.");

        bilgi.Text = $"{s.SiparisNo}   ·   {s.Bayi.Unvan}   ·   {s.Tarih:dd.MM.yyyy HH:mm}   ·   {SiparisServisi.DurumAdi(s.Durum)}";
        notlar.Text = s.Notlar.Length > 0 ? $"Not: {s.Notlar}" : "";
        notlar.Visible = s.Notlar.Length > 0;
        toplam.Text = $"Ara toplam {Arayuz.ParaYaz(s.AraToplam)}   ·   KDV {Arayuz.ParaYaz(s.KdvTutari)}   ·   Genel toplam {Arayuz.ParaYaz(s.ToplamTutar)}";
        kargoFirmasi.Text = s.KargoFirmasi;
        takipNo.Text = s.KargoTakipNo;

        // Yalnızca geçilebilecek durumlar listelenir
        var sonrakiler = SiparisServisi.SonrakiDurumlar(s.Durum);
        SiparisGorunumu.DurumSecenekleri(durum, sonrakiler);
        durum.Enabled = durumKaydet.Enabled = sonrakiler.Length > 0;
        kargoKaydet.Enabled = kargoFirmasi.Enabled = takipNo.Enabled = s.Durum != SiparisDurumu.Iptal;
        iadeAl.Enabled = s.Durum == SiparisDurumu.TeslimEdildi;
        tablo.DataSource = s.Kalemler.Select(k => new
        {
            k.Urun.UrunKodu, UrunAdi = k.Urun.Ad, Raf = k.Urun.RafNo, k.Adet, Iade = k.IadeAdedi,
            k.BirimFiyat, Iskonto = k.IskontoOrani, k.NetTutar, Kdv = k.KdvTutari
        }).ToList();
    }, "Sipariş detayı yüklenemedi.");

    private void DurumuKaydet()
    {
        if (SiparisGorunumu.SecilenDurum(durum) is not { } yeniDurum)
            return;
        if (yeniDurum == SiparisDurumu.Iptal &&
            !Arayuz.Onay(this, "Sipariş iptal edilsin mi? Ürünler stoğa döner ve bayinin borcu silinir."))
            return;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new SiparisServisi(db).DurumDegistir(siparisId, yeniDurum);
        }, "Sipariş durumu kaydedilemedi."))
        {
            Yukle();
            Arayuz.Basari(this, $"Sipariş durumu: {SiparisServisi.DurumAdi(yeniDurum)}");
        }
    }

    private void KargoKaydet()
    {
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new SiparisServisi(db).KargoKaydet(siparisId, kargoFirmasi.Text, takipNo.Text);
        }, "Kargo bilgisi kaydedilemedi."))
            Arayuz.Basari(this, "Kargo bilgisi kaydedildi.");
    }

    private void IadeAl()
    {
        using var form = new FrmIade(siparisId);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Yukle();
        Arayuz.Basari(this, $"İade alındı. Bayinin borcundan {Arayuz.ParaYaz(form.IadeTutari)} düşüldü.");
    }

    private void FisGoster()
    {
        Belge? belge = null;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            belge = BelgeHazirlayici.SiparisFisi(db, siparisId);
        }, "Sipariş fişi hazırlanamadı."))
            belge!.Onizle(this);
    }
}
