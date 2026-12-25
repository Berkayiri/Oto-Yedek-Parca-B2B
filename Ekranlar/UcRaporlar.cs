namespace OtoParcaB2B;

/// <summary>Satış, risk ve stok raporları. Hesaplar RaporServisi içinde yapılır.</summary>
public class UcRaporlar : UserControl
{
    private readonly ComboBox tur = Arayuz.Secim(230);
    private readonly DateTimePicker baslangic = new() { Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly DateTimePicker bitis = new() { Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly Label ozet = Arayuz.Etiket("", kalin: true);
    private readonly DataGridView tablo = Arayuz.Tablo();
    private RaporSonucu? sonuc;

    public UcRaporlar()
    {
        foreach (var t in Enum.GetValues<RaporTuru>())
            tur.Items.Add(new Secenek(t, RaporServisi.Ad(t)));
        tur.DisplayMember = nameof(Secenek.Ad);
        baslangic.Value = DateTime.Today.AddDays(-30);
        bitis.Value = DateTime.Today;

        var araclar = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
        araclar.Controls.Add(Arayuz.AracCubugu(tur, Arayuz.Etiket("Tarih"), baslangic, Arayuz.Etiket("–"), bitis,
            Arayuz.Dugme("Göster", Goster, simge: Simge.Rapor),
            Arayuz.ExcelDugmesi(tablo, "Rapor"),
            Arayuz.Dugme("Yazdır / PDF", Yazdir, ikincil: true, Simge.Yazdir)));
        araclar.Controls.Add(ozet);
        Arayuz.Sayfa(this, "Raporlar", araclar, tablo);
        tur.SelectedIndexChanged += (_, _) => Goster();
    }

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); tur.SelectedIndex = 0; }

    private void Goster() => Arayuz.Calistir(this, () =>
    {
        var secilen = ((Secenek)tur.SelectedItem!).Tur;
        baslangic.Enabled = bitis.Enabled = RaporServisi.TarihKullanir(secilen);
        using var db = new AppDbContext();
        sonuc = new RaporServisi(db).Hazirla(secilen, baslangic.Value, bitis.Value);

        tablo.Rows.Clear();
        tablo.Columns.Clear();
        for (int i = 0; i < sonuc.Sutunlar.Count; i++)
        {
            var sutun = sonuc.Sutunlar[i];
            object? ornek = sonuc.Satirlar.FirstOrDefault()?[i];
            string? bicim = ornek is decimal ? "N2" : ornek is int ? "N0" : ornek is DateTime ? Arayuz.Tarih : null;
            tablo.Columns.Add(Arayuz.Kolon($"S{i}", sutun.Baslik, sutun.Pay, bicim));
        }
        foreach (var satir in sonuc.Satirlar)
            tablo.Rows.Add(satir);
        ozet.Text = sonuc.Ozet;
    }, "Rapor hazırlanamadı.");

    private void Yazdir()
    {
        if (sonuc == null || sonuc.Satirlar.Count == 0)
        {
            Arayuz.Uyari(this, "Yazdırılacak kayıt yok.");
            return;
        }
        Belge? belge = null;
        if (!Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            belge = new Belge { Baslik = sonuc.Baslik, Firma = new FirmaServisi(db).Getir(), Dipnot = sonuc.Ozet };
        }, "Rapor yazdırılamadı."))
            return;
        if (baslangic.Enabled)
            belge!.SolBilgi.Add($"Dönem: {baslangic.Value:dd.MM.yyyy} - {bitis.Value:dd.MM.yyyy}");
        belge!.Sutunlar.AddRange(sonuc.Sutunlar);
        belge.Satirlar.AddRange(sonuc.Satirlar.Select(s => s.Select(d => d switch
        {
            decimal ondalik => ondalik.ToString("N2"), int tam => tam.ToString("N0"),
            DateTime tarih => tarih.ToString("dd.MM.yyyy"), _ => d.ToString() ?? ""
        }).ToArray()));
        belge.Onizle(this);
    }

    private sealed record Secenek(RaporTuru Tur, string Ad);
}
