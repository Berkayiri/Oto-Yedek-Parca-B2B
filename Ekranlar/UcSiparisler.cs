using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Sipariş listesi. Yeni sipariş girişi ve sipariş detayı buradan açılır.</summary>
public class UcSiparisler : UserControl
{
    private readonly TextBox ara = new() { PlaceholderText = "Sipariş no veya bayi", Width = 200 };
    private readonly ComboBox durum = Arayuz.Secim(150);
    private readonly DateTimePicker baslangic = new() { Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly DateTimePicker bitis = new() { Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly Label ozet = Arayuz.Etiket("", kalin: true);
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("SiparisNo", "Sipariş no", 110), Arayuz.Kolon("BayiAdi", "Bayi", 160),
        Arayuz.Kolon("Tarih", "Tarih", 95, "dd.MM.yyyy HH:mm"), Arayuz.Kolon("Kaydeden", "Kaydeden", 75),
        Arayuz.Kolon("Durum", "Durum", 90), Arayuz.Kolon("AraToplam", "KDV hariç", 95, Arayuz.Para),
        Arayuz.Kolon("ToplamTutar", "Genel toplam", 100, Arayuz.Para));

    public UcSiparisler()
    {
        SiparisGorunumu.DurumSecenekleri(durum, tumu: true);
        baslangic.Value = DateTime.Today.AddMonths(-1);
        bitis.Value = DateTime.Today;

        var araclar = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
        araclar.Controls.Add(Arayuz.AracCubugu(ara, durum, Arayuz.Etiket("Tarih"), baslangic, Arayuz.Etiket("–"), bitis,
            Arayuz.Dugme("Listele", Listele, ikincil: true, Simge.Ara)));
        var dugmeler = new List<Control>();
        if (Oturum.SiparisGirebilir)
            dugmeler.Add(Arayuz.Dugme("Yeni sipariş", YeniSiparis, simge: Simge.Ekle));
        dugmeler.AddRange([Arayuz.Dugme("Detay ve durum", DetayAc, ikincil: true, Simge.Duzenle),
            Arayuz.Dugme("Sipariş fişi", FisGoster, ikincil: true, Simge.Yazdir), Arayuz.ExcelDugmesi(tablo, "Siparisler"), ozet]);
        araclar.Controls.Add(Arayuz.AracCubugu([.. dugmeler]));
        Arayuz.Sayfa(this, "Siparişler", araclar, tablo);

        ara.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Listele(); } };
        durum.SelectedIndexChanged += (_, _) => { if (IsHandleCreated) Listele(); };
        tablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) DetayAc(); };
        SiparisGorunumu.DurumSutunu(tablo);
    }

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); Listele(); }

    private void Listele() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        DateTime ilk = baslangic.Value.Date, son = bitis.Value.Date.AddDays(1);
        string metin = ara.Text.Trim();
        var sorgu = db.Siparisler.AsNoTracking().Where(s => s.Tarih >= ilk && s.Tarih < son);
        if (SiparisGorunumu.SecilenDurum(durum) is { } filtre)
            sorgu = sorgu.Where(s => s.Durum == filtre);
        if (metin.Length > 0)
            sorgu = sorgu.Where(s => s.SiparisNo.Contains(metin) || s.Bayi.Unvan.Contains(metin));

        var liste = sorgu.OrderByDescending(s => s.Tarih).ThenByDescending(s => s.Id)
            .Select(s => new Satir(s.Id, s.SiparisNo, s.Bayi.Unvan, s.Tarih, s.Kaydeden, s.Durum, s.AraToplam, s.ToplamTutar)).ToList();
        tablo.DataSource = liste;
        ozet.Text = $"{liste.Count} sipariş   ·   {Arayuz.ParaYaz(liste.Where(s => s.Durum != SiparisDurumu.Iptal).Sum(s => s.ToplamTutar))}";
    }, "Siparişler listelenemedi. Veritabanı bağlantısını kontrol edin.");

    private void YeniSiparis()
    {
        using var form = new FrmYeniSiparis();
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        bitis.Value = DateTime.Today;
        durum.SelectedIndex = 0;
        Listele();
        Arayuz.Basari(this, $"Sipariş kaydedildi: {form.KaydedilenSiparisNo}");
    }

    private Satir? Secili()
    {
        if (tablo.CurrentRow?.DataBoundItem is Satir satir)
            return satir;
        Arayuz.Uyari(this, "Önce listeden bir sipariş seçin.");
        return null;
    }

    private void DetayAc()
    {
        if (Secili() is not { } siparis)
            return;
        using var form = new FrmSiparisDetay(siparis.Id);
        form.ShowDialog(this);
        Listele();
    }

    private void FisGoster()
    {
        if (Secili() is not { } siparis)
            return;
        Belge? belge = null;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            belge = BelgeHazirlayici.SiparisFisi(db, siparis.Id);
        }, "Sipariş fişi hazırlanamadı."))
            belge!.Onizle(this);
    }

    private sealed record Satir(int Id, string SiparisNo, string BayiAdi, DateTime Tarih, string Kaydeden,
        SiparisDurumu Durum, decimal AraToplam, decimal ToplamTutar);
}
