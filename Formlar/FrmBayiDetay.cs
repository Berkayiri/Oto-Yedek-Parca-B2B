using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>Bayi ekleme ve düzenleme penceresi.</summary>
public class FrmBayiDetay : Form
{
    private readonly Bayi? mevcut;
    private readonly TextBox kod = new() { MaxLength = 30 };
    private readonly TextBox unvan = new() { MaxLength = 100 };
    private readonly TextBox yetkili = new() { MaxLength = 100 };
    private readonly TextBox telefon = new() { MaxLength = 20 };
    private readonly TextBox eposta = new() { MaxLength = 120 };
    private readonly TextBox sehir = new() { MaxLength = 50 };
    private readonly TextBox adres = new() { MaxLength = 300 };
    private readonly TextBox vergiDairesi = new() { MaxLength = 80 };
    private readonly TextBox vergiNo = new() { MaxLength = 11 };
    private readonly NumericUpDown riskLimiti = Arayuz.Sayi(0, 999_999_999, 2);
    private readonly ComboBox grup = Arayuz.Secim(250);
    private readonly NumericUpDown iskonto = Arayuz.Sayi(0, 50, 2);
    private readonly CheckBox aktif = new() { Text = "Aktif", Checked = true, AutoSize = true };

    public FrmBayiDetay(Bayi? bayi = null)
    {
        mevcut = bayi;
        Text = bayi == null ? "Yeni bayi" : "Bayi düzenle";
        ClientSize = new Size(500, 590);
        Arayuz.FormDuzeni(this, 130,
        [
            ("Bayi kodu", kod), ("Unvan", unvan), ("Yetkili kişi", yetkili), ("Telefon", telefon), ("E-posta", eposta),
            ("Şehir", sehir), ("Adres", adres), ("Vergi dairesi", vergiDairesi), ("Vergi / T.C. no", vergiNo),
            ("Risk limiti (₺)", riskLimiti), ("İskonto grubu", grup), ("İskonto (%)", iskonto), ("Durum", aktif)
        ], Arayuz.Dugme("Kaydet", Kaydet, simge: Simge.Kaydet));

        if (bayi != null)
        {
            kod.Text = bayi.BayiKodu;
            unvan.Text = bayi.Unvan;
            yetkili.Text = bayi.YetkiliKisi;
            telefon.Text = bayi.Telefon;
            eposta.Text = bayi.Eposta;
            sehir.Text = bayi.Sehir;
            adres.Text = bayi.Adres;
            vergiDairesi.Text = bayi.VergiDairesi;
            vergiNo.Text = bayi.VergiNo;
            riskLimiti.Value = Math.Min(bayi.RiskLimiti, riskLimiti.Maximum);
            iskonto.Value = bayi.IskontoOrani;
            aktif.Checked = bayi.Aktif;
        }

        // Limit ve iskontoyu yalnızca yönetici ve muhasebe değiştirebilir
        riskLimiti.Enabled = grup.Enabled = Oturum.RiskDegistirebilir;
        grup.SelectedIndexChanged += (_, _) =>
        {
            var secim = grup.SelectedItem as GrupSecenegi;
            if (secim?.Id != null)
                iskonto.Value = secim.Oran;
            iskonto.Enabled = secim?.Id == null && Oturum.RiskDegistirebilir;
        };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            if (mevcut == null)
                riskLimiti.Value = Math.Min(new FirmaServisi(db).Getir().VarsayilanRiskLimiti, riskLimiti.Maximum);
            var gruplar = db.IskontoGruplari.AsNoTracking().OrderByDescending(g => g.IskontoOrani).ToList()
                .Select(g => new GrupSecenegi(g.Id, $"{g.Ad} (%{g.IskontoOrani:0.##})", g.IskontoOrani))
                .Prepend(new GrupSecenegi(null, "Grup yok (özel iskonto)", 0m)).ToList();
            grup.DisplayMember = nameof(GrupSecenegi.Ad);
            grup.DataSource = gruplar;
            grup.SelectedIndex = Math.Max(0, gruplar.FindIndex(g => g.Id == mevcut?.IskontoGrubuId));
        }, "İskonto grupları yüklenemedi.");
    }

    private void Kaydet()
    {
        if (eposta.Text.Trim().Length > 0 && !new EmailAddressAttribute().IsValid(eposta.Text.Trim()))
        {
            Arayuz.Uyari(this, "Geçerli bir e-posta adresi girin.");
            eposta.Focus();
            return;
        }
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new BayiServisi(db).Kaydet(new Bayi
            {
                Id = mevcut?.Id ?? 0, BayiKodu = kod.Text, Unvan = unvan.Text, YetkiliKisi = yetkili.Text,
                Telefon = telefon.Text, Eposta = eposta.Text, Sehir = sehir.Text, Adres = adres.Text,
                VergiDairesi = vergiDairesi.Text, VergiNo = vergiNo.Text, RiskLimiti = riskLimiti.Value,
                IskontoGrubuId = (grup.SelectedItem as GrupSecenegi)?.Id, IskontoOrani = iskonto.Value, Aktif = aktif.Checked
            });
        }, "Bayi kaydedilemedi."))
            DialogResult = DialogResult.OK;
    }

    private sealed record GrupSecenegi(int? Id, string Ad, decimal Oran);
}
