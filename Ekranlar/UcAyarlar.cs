namespace OtoParcaB2B;

/// <summary>Firma bilgileri, varsayılan değerler ve veritabanı yedeği.</summary>
public class UcAyarlar : UserControl
{
    private readonly TextBox firmaAdi = new() { MaxLength = 150 };
    private readonly TextBox vergiDairesi = new() { MaxLength = 80 };
    private readonly TextBox vergiNo = new() { MaxLength = 11 };
    private readonly TextBox telefon = new() { MaxLength = 20 };
    private readonly TextBox eposta = new() { MaxLength = 120 };
    private readonly TextBox adres = new() { MaxLength = 300 };
    private readonly NumericUpDown riskLimiti = Arayuz.Sayi(0, 999_999_999, 2);
    private readonly NumericUpDown kdvOrani = Arayuz.Sayi(0, 100, 2);

    public UcAyarlar()
    {
        var form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = Color.White, Padding = new Padding(12) };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 470));
        (string, Control)[] alanlar =
        [
            ("Firma adı", firmaAdi), ("Vergi dairesi", vergiDairesi), ("Vergi / T.C. no", vergiNo), ("Telefon", telefon),
            ("E-posta", eposta), ("Adres", adres), ("Yeni bayi risk limiti (₺)", riskLimiti), ("Varsayılan KDV (%)", kdvOrani)
        ];
        foreach (var (baslik, alan) in alanlar)
        {
            int satir = form.RowCount++;
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            alan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            form.Controls.Add(Arayuz.Etiket(baslik), 0, satir);
            form.Controls.Add(alan, 1, satir);
        }
        form.RowCount++;
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Arayuz.Sayfa(this, "Ayarlar", Arayuz.AracCubugu(
            Arayuz.Dugme("Kaydet", Kaydet, simge: Simge.Kaydet),
            Arayuz.Dugme("Veritabanını yedekle", YedekAl, ikincil: true, Simge.Klasor)),
            Arayuz.Kart(form, "Firma bilgileri"), "Bu bilgiler sipariş fişinde, ekstrede ve raporlarda görünür.");
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var ayar = new FirmaServisi(db).Getir();
            firmaAdi.Text = ayar.FirmaAdi;
            vergiDairesi.Text = ayar.VergiDairesi;
            vergiNo.Text = ayar.VergiNo;
            telefon.Text = ayar.Telefon;
            eposta.Text = ayar.Eposta;
            adres.Text = ayar.Adres;
            riskLimiti.Value = Math.Clamp(ayar.VarsayilanRiskLimiti, 0, riskLimiti.Maximum);
            kdvOrani.Value = ayar.VarsayilanKdvOrani;
        }, "Ayarlar yüklenemedi.");
    }

    private void Kaydet()
    {
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new FirmaServisi(db).Kaydet(new FirmaAyari
            {
                FirmaAdi = firmaAdi.Text, VergiDairesi = vergiDairesi.Text, VergiNo = vergiNo.Text, Telefon = telefon.Text,
                Eposta = eposta.Text, Adres = adres.Text, VarsayilanRiskLimiti = riskLimiti.Value, VarsayilanKdvOrani = kdvOrani.Value
            });
        }, "Ayarlar kaydedilemedi."))
            Arayuz.Basari(this, "Ayarlar kaydedildi.");
    }

    private void YedekAl()
    {
        string yol = "";
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            yol = new YedekServisi(db).YedekAl();
        }, "Yedek alınamadı. SQL Server yedekleme iznini kontrol edin."))
            MessageBox.Show(this, $"Yedek alındı:\n\n{yol}", "Veritabanı yedeği", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
