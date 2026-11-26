using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

public class FrmBayiDetay : Form
{
    private readonly int bayiId;
    private readonly TextBox kod = new() { MaxLength = 30 };
    private readonly TextBox unvan = new() { MaxLength = 100 };
    private readonly TextBox yetkili = new() { MaxLength = 100 };
    private readonly TextBox telefon = new() { MaxLength = 20 };
    private readonly TextBox eposta = new() { MaxLength = 120 };
    private readonly TextBox sehir = new() { MaxLength = 50 };
    private readonly NumericUpDown iskonto = Arayuz.Sayi(0, 50, 2);
    private readonly CheckBox aktif = new() { Text = "Aktif", Checked = true, AutoSize = true };

    public FrmBayiDetay() : this(null) { }

    public FrmBayiDetay(Bayi? bayi)
    {
        Text = bayi == null ? "Yeni bayi" : "Bayi düzenle";
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        BackColor = Arayuz.Zemin;
        ClientSize = new Size(450, 410);
        MinimumSize = new Size(440, 445);

        var alanlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(18) };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AlanEkle("Bayi kodu", kod);
        AlanEkle("Unvan", unvan);
        AlanEkle("Yetkili kişi", yetkili);
        AlanEkle("Telefon", telefon);
        AlanEkle("E-posta", eposta);
        AlanEkle("Şehir", sehir);
        AlanEkle("İskonto (%)", iskonto);
        AlanEkle("Durum", aktif);
        var kaydet = Arayuz.Dugme("Kaydet", Kaydet);
        alanlar.Controls.Add(kaydet, 1, 8);
        Controls.Add(alanlar);
        AcceptButton = kaydet;

        if (bayi != null)
        {
            bayiId = bayi.Id;
            kod.Text = bayi.BayiKodu;
            unvan.Text = bayi.Unvan;
            yetkili.Text = bayi.YetkiliKisi;
            telefon.Text = bayi.Telefon;
            eposta.Text = bayi.Eposta;
            sehir.Text = bayi.Sehir;
            iskonto.Value = bayi.IskontoOrani;
            aktif.Checked = bayi.Aktif;
        }

        void AlanEkle(string baslik, Control alan)
        {
            int satir = alanlar.RowCount++;
            alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            alan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            alanlar.Controls.Add(Arayuz.Etiket(baslik), 0, satir);
            alanlar.Controls.Add(alan, 1, satir);
        }
    }

    private bool AlanlariKontrolEt()
    {
        if (string.IsNullOrWhiteSpace(kod.Text))
            return AlanUyarisi(kod, "Bayi kodunu girin.");
        if (string.IsNullOrWhiteSpace(unvan.Text))
            return AlanUyarisi(unvan, "Bayi unvanını girin.");
        if (eposta.Text.Trim().Length > 0 && !new EmailAddressAttribute().IsValid(eposta.Text.Trim()))
            return AlanUyarisi(eposta, "Geçerli bir e-posta adresi girin.");
        if (string.IsNullOrWhiteSpace(iskonto.Text) || iskonto.Value is < 0 or > 50)
            return AlanUyarisi(iskonto, "İskonto oranı %0 ile %50 arasında olmalıdır.");
        return true;
    }

    private bool AlanUyarisi(Control alan, string mesaj)
    {
        Arayuz.Uyari(this, mesaj);
        alan.Focus();
        return false;
    }

    private void Kaydet()
    {
        if (!AlanlariKontrolEt())
            return;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new BayiServisi(db).Kaydet(new Bayi
            {
                Id = bayiId, BayiKodu = kod.Text, Unvan = unvan.Text, YetkiliKisi = yetkili.Text,
                Telefon = telefon.Text, Eposta = eposta.Text, Sehir = sehir.Text,
                IskontoOrani = iskonto.Value, Aktif = aktif.Checked
            });
        }, "Bayi kaydedilemedi. Bayi kodunun benzersiz olduğunu ve bağlantıyı kontrol edin."))
            DialogResult = DialogResult.OK;
    }
}
