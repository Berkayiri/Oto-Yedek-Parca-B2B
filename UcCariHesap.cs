using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class UcCariHesap : UserControl
{
    private readonly ComboBox bayiler = Arayuz.Secim(285);
    private readonly ComboBox odemeTurleri = Arayuz.Secim(115);
    private readonly NumericUpDown tutar = Arayuz.Sayi(0.01m, Arayuz.EnYuksekTutar, 2);
    private readonly TextBox aciklama = new() { Width = 185, MaxLength = 200, PlaceholderText = "Ödeme açıklaması" };
    private readonly Label bakiye = Arayuz.Etiket("");
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Tarih", "Tarih", 85, Arayuz.Tarih), Arayuz.Kolon("Tip", "Hareket", 70),
        Arayuz.Kolon("Tutar", "Tutar", 100, Arayuz.Para), Arayuz.Kolon("Aciklama", "Açıklama", 155),
        Arayuz.Kolon("OdemeTuru", "Ödeme türü", 95), Arayuz.Kolon("SiparisNo", "Sipariş no", 135));

    public UcCariHesap()
    {
        odemeTurleri.DisplayMember = nameof(OdemeSecenegi.Ad);
        odemeTurleri.DataSource = Enum.GetValues<OdemeTuru>().Select(t => new OdemeSecenegi(t, OdemeAdi(t))).ToList();
        var araclar = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2 };
        araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Bayi"), bayiler, bakiye), 0, 0);
        araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Ödeme tutarı"), tutar, odemeTurleri, aciklama,
            Arayuz.Dugme("Ödemeyi kaydet", OdemeKaydet)), 0, 1);
        Arayuz.Sayfa(this, "Cari Hesap", araclar, tablo);
        bayiler.SelectedIndexChanged += (_, _) => { if (!DesignMode) Listele(); };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Arayuz.Calistir(this, () =>
            {
                using var db = new AppDbContext();
                bayiler.DisplayMember = nameof(BayiSecenegi.Ad);
                bayiler.DataSource = db.Bayiler.AsNoTracking().OrderBy(b => b.Unvan)
                    .Select(b => new BayiSecenegi(b.Id, b.BayiKodu + " · " + b.Unvan + (b.Aktif ? "" : " (pasif)")))
                    .ToList();
            }, "Bayiler yüklenemedi.");
    }

    private void Listele()
    {
        if (bayiler.SelectedItem is not BayiSecenegi bayi)
            return;
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var hareketler = db.CariHareketler.AsNoTracking().Where(h => h.BayiId == bayi.Id)
                .OrderByDescending(h => h.Tarih).ThenByDescending(h => h.Id)
                .Select(h => new
                {
                    h.Tarih, h.Tip, h.Tutar, h.Aciklama, h.OdemeTuru,
                    SiparisNo = h.Siparis == null ? "" : h.Siparis.SiparisNo
                }).ToList();
            tablo.DataSource = hareketler.Select(h => new
            {
                h.Tarih, Tip = h.Tip == CariHareketTipi.Borc ? "Borç" : "Alacak",
                h.Tutar, h.Aciklama, OdemeTuru = OdemeAdi(h.OdemeTuru), h.SiparisNo
            }).ToList();

            decimal guncelBakiye = new CariServisi(db).BakiyeHesapla(bayi.Id);
            bakiye.Text = $"Güncel bakiye {Arayuz.ParaYaz(guncelBakiye)}";
            bakiye.ForeColor = guncelBakiye > 0 ? Color.Firebrick : Arayuz.Metin;
        }, "Cari hareketler yüklenemedi.");
    }

    private void OdemeKaydet()
    {
        if (bayiler.SelectedItem is not BayiSecenegi bayi || odemeTurleri.SelectedItem is not OdemeSecenegi odeme)
        {
            Arayuz.Uyari(this, "Bayi ve ödeme türü seçin.");
            return;
        }
        if (string.IsNullOrWhiteSpace(tutar.Text))
        {
            Arayuz.Uyari(this, "Ödeme tutarını girin.");
            tutar.Focus();
            return;
        }
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new CariServisi(db).OdemeKaydet(bayi.Id, tutar.Value, odeme.Tur, aciklama.Text);
        }, "Ödeme kaydedilemedi."))
        {
            tutar.Value = tutar.Minimum;
            aciklama.Clear();
            Listele();
            Arayuz.Basari(this, "Ödeme kaydedildi.");
        }
    }

    private static string OdemeAdi(OdemeTuru? tur) => tur switch
    {
        OdemeTuru.Nakit => "Nakit",
        OdemeTuru.Havale => "Havale",
        OdemeTuru.KrediKarti => "Kredi kartı",
        OdemeTuru.Cek => "Çek",
        _ => ""
    };

    private sealed record BayiSecenegi(int Id, string Ad);
    private sealed record OdemeSecenegi(OdemeTuru Tur, string Ad);
}
