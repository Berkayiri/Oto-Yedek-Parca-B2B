using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

public class FrmBayiDetay : Form
{
    private readonly int bayiId;
    private readonly int? baslangicGrupId;
    private readonly TextBox kod = new() { MaxLength = 30, Font = Tema.FontNormal };
    private readonly TextBox unvan = new() { MaxLength = 100, Font = Tema.FontNormal };
    private readonly TextBox yetkili = new() { MaxLength = 100, Font = Tema.FontNormal };
    private readonly TextBox telefon = new() { MaxLength = 20, Font = Tema.FontNormal };
    private readonly TextBox eposta = new() { MaxLength = 120, Font = Tema.FontNormal };
    private readonly TextBox sehir = new() { MaxLength = 50, Font = Tema.FontNormal };
    private readonly ComboBox cmbGrup = Arayuz.Secim(250);
    private readonly NumericUpDown iskonto = Arayuz.Sayi(0, 50, 2);
    private readonly CheckBox aktif = new() { Text = "Aktif", Checked = true, AutoSize = true, Font = Tema.FontNormal };

    public FrmBayiDetay() : this(null) { }

    public FrmBayiDetay(Bayi? bayi)
    {
        Text = bayi == null ? "Yeni Bayi" : "Bayi Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        Font = Tema.FontNormal;
        BackColor = Tema.Zemin;
        ClientSize = new Size(465, 460);
        MinimumSize = new Size(450, 460);

        var alanlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(18) };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AlanEkle("Bayi kodu", kod);
        AlanEkle("Unvan", unvan);
        AlanEkle("Yetkili kişi", yetkili);
        AlanEkle("Telefon", telefon);
        AlanEkle("E-posta", eposta);
        AlanEkle("Şehir", sehir);
        AlanEkle("İskonto grubu", cmbGrup);
        AlanEkle("İskonto (%)", iskonto);
        AlanEkle("Durum", aktif);

        var kaydet = Arayuz.Dugme("Kaydet", Kaydet);
        alanlar.RowCount++;
        alanlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        alanlar.Controls.Add(kaydet, 1, alanlar.RowCount - 1);
        Controls.Add(alanlar);
        AcceptButton = kaydet;

        if (bayi != null)
        {
            bayiId = bayi.Id;
            baslangicGrupId = bayi.IskontoGrubuId;
            kod.Text = bayi.BayiKodu;
            unvan.Text = bayi.Unvan;
            yetkili.Text = bayi.YetkiliKisi;
            telefon.Text = bayi.Telefon;
            eposta.Text = bayi.Eposta;
            sehir.Text = bayi.Sehir;
            iskonto.Value = Math.Clamp(bayi.IskontoOrani, 0, 50);
            aktif.Checked = bayi.Aktif;
        }

        cmbGrup.SelectedIndexChanged += (_, _) =>
        {
            if (cmbGrup.SelectedItem is GrupSecenegi secim && secim.Id.HasValue)
            {
                iskonto.Value = Math.Clamp(secim.Oran, 0, 50);
                iskonto.Enabled = false;
            }
            else
            {
                iskonto.Enabled = true;
            }
        };

        void AlanEkle(string baslik, Control alan)
        {
            int satir = alanlar.RowCount++;
            alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            alan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            alanlar.Controls.Add(Arayuz.Etiket(baslik), 0, satir);
            alanlar.Controls.Add(alan, 1, satir);
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var gruplar = db.IskontoGruplari.AsNoTracking()
                .OrderByDescending(g => g.IskontoOrani)
                .Select(g => new GrupSecenegi(g.Id, $"{g.Ad} (%{g.IskontoOrani:0.##})", g.IskontoOrani))
                .ToList();
            gruplar.Insert(0, new GrupSecenegi(null, "Grup yok (özel iskonto)", 0m));

            cmbGrup.DisplayMember = nameof(GrupSecenegi.Ad);
            cmbGrup.DataSource = gruplar;

            int seciliIndex = baslangicGrupId.HasValue
                ? gruplar.FindIndex(g => g.Id == baslangicGrupId.Value)
                : 0;
            cmbGrup.SelectedIndex = seciliIndex >= 0 ? seciliIndex : 0;
        }, "İskonto grupları yüklenemedi.");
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

        int? seciliGrupId = (cmbGrup.SelectedItem as GrupSecenegi)?.Id;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new BayiServisi(db).Kaydet(new Bayi
            {
                Id = bayiId,
                BayiKodu = kod.Text,
                Unvan = unvan.Text,
                YetkiliKisi = yetkili.Text,
                Telefon = telefon.Text,
                Eposta = eposta.Text,
                Sehir = sehir.Text,
                IskontoGrubuId = seciliGrupId,
                IskontoOrani = iskonto.Value,
                Aktif = aktif.Checked
            });
        }, "Bayi kaydedilemedi. Bayi kodunun benzersiz olduğunu ve bağlantıyı kontrol edin."))
            DialogResult = DialogResult.OK;
    }

    private sealed record GrupSecenegi(int? Id, string Ad, decimal Oran);
}
