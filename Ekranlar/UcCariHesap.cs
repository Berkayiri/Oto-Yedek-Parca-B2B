using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Bayinin borç ve ödemeleri, risk durumu, tahsilat girişi ve ekstre.</summary>
public class UcCariHesap : UserControl
{
    private readonly ComboBox bayiler = Arayuz.Secim(330);
    private readonly RiskCubugu riskCubugu = new() { Margin = new Padding(14, 3, 3, 3) };
    private readonly Label bakiye = Arayuz.Etiket("", kalin: true);
    private readonly DateTimePicker baslangic = new() { Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly DateTimePicker bitis = new() { Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly ComboBox odemeTurleri = Arayuz.Secim(115);
    private readonly NumericUpDown tutar = Arayuz.Sayi(0, 999_999_999, 2);
    private readonly TextBox aciklama = new() { Width = 210, MaxLength = 200, PlaceholderText = "Açıklama" };
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Tarih", "Tarih", 80, "dd.MM.yyyy HH:mm"), Arayuz.Kolon("Aciklama", "Açıklama", 210),
        Arayuz.Kolon("OdemeTuru", "Ödeme türü", 75), Arayuz.Kolon("Borc", "Borç", 85, Arayuz.Para),
        Arayuz.Kolon("Alacak", "Alacak", 85, Arayuz.Para), Arayuz.Kolon("Bakiye", "Bakiye", 90, Arayuz.Para));

    public UcCariHesap()
    {
        foreach (var tur in Enum.GetValues<OdemeTuru>())
            odemeTurleri.Items.Add(CariServisi.OdemeAdi(tur));
        odemeTurleri.SelectedIndex = 0;
        baslangic.Value = DateTime.Today.AddMonths(-3);
        bitis.Value = DateTime.Today;

        var araclar = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
        araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Bayi", kalin: true), bayiler, bakiye, riskCubugu));
        araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Dönem"), baslangic, Arayuz.Etiket("–"), bitis,
            Arayuz.Dugme("Listele", Listele, ikincil: true, Simge.Ara),
            Arayuz.Dugme("Ekstre yazdır / PDF", EkstreGoster, ikincil: true, Simge.Yazdir), Arayuz.ExcelDugmesi(tablo, "CariHesap")));
        if (Oturum.TahsilatGirebilir)
            araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Tahsilat", kalin: true), tutar, odemeTurleri, aciklama,
                Arayuz.Dugme("Tahsilatı kaydet", OdemeKaydet, simge: Simge.Kaydet)));
        Arayuz.Sayfa(this, "Cari Hesap", araclar, tablo);
        bayiler.SelectedIndexChanged += (_, _) => Listele();
        // Sıfır olan borç ve alacak hücreleri boş görünsün
        tablo.CellFormatting += (_, e) =>
        {
            if (e.Value is 0m && tablo.Columns[e.ColumnIndex].Name is ("Borc" or "Alacak"))
            {
                e.Value = "";
                e.FormattingApplied = true;
            }
        };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            bayiler.DisplayMember = nameof(BayiSecenegi.Ad);
            bayiler.DataSource = db.Bayiler.AsNoTracking().OrderBy(b => b.Unvan).ToList()
                .Select(b => new BayiSecenegi(b, $"{b.BayiKodu} · {b.Unvan}{(b.Aktif ? "" : " (pasif)")}")).ToList();
        }, "Bayiler yüklenemedi.");
    }

    private Bayi? SeciliBayi => (bayiler.SelectedItem as BayiSecenegi)?.Bayi;

    private void Listele()
    {
        if (SeciliBayi is not { } bayi)
            return;
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var ekstre = new CariServisi(db).EkstreGetir(bayi.Id, baslangic.Value, bitis.Value);
            // En yeni hareket en üstte, devreden bakiye en altta
            tablo.DataSource = ekstre.Satirlar.AsEnumerable().Reverse()
                .Append(new EkstreSatiri(baslangic.Value.Date, "Devreden bakiye", "", 0, 0, ekstre.Devir)).ToList();

            var risk = new RiskServisi(db).DurumGetir(bayi);
            riskCubugu.Goster(risk);
            bakiye.Text = $"Güncel borç: {Arayuz.ParaYaz(risk.Bakiye)}";
            bakiye.ForeColor = risk.Bakiye > 0 ? Tema.Hata : Tema.Basari;
        }, "Cari hareketler yüklenemedi.");
    }

    private void OdemeKaydet()
    {
        if (SeciliBayi is not { } bayi)
        {
            Arayuz.Uyari(this, "Önce bayi seçin.");
            return;
        }
        var tur = (OdemeTuru)odemeTurleri.SelectedIndex;
        if (!Arayuz.Onay(this, $"{bayi.Unvan} için {Arayuz.ParaYaz(tutar.Value)} tahsilat kaydedilsin mi?"))
            return;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            string not = aciklama.Text.Trim().Length > 0 ? aciklama.Text : $"{CariServisi.OdemeAdi(tur)} tahsilat";
            new CariServisi(db).OdemeKaydet(bayi.Id, tutar.Value, tur, not);
        }, "Tahsilat kaydedilemedi."))
        {
            tutar.Value = 0;
            aciklama.Clear();
            bitis.Value = DateTime.Today;
            Listele();
            Arayuz.Basari(this, "Tahsilat kaydedildi.");
        }
    }

    private void EkstreGoster()
    {
        if (SeciliBayi is not { } bayi)
            return;
        Belge? belge = null;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            belge = BelgeHazirlayici.CariEkstre(db, bayi.Id, baslangic.Value, bitis.Value);
        }, "Ekstre hazırlanamadı."))
            belge!.Onizle(this);
    }

    private sealed record BayiSecenegi(Bayi Bayi, string Ad);
}
