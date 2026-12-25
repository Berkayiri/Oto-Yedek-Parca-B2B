namespace OtoParcaB2B;

/// <summary>Program ilk kez açıldığında firma adını ve yönetici hesabını soran pencere.</summary>
public class FrmIlkKurulum : Form
{
    private readonly TextBox firmaAdi = new() { MaxLength = 150 };
    private readonly TextBox adSoyad = new() { MaxLength = 100 };
    private readonly TextBox kullaniciAdi = new() { MaxLength = 40 };
    private readonly TextBox sifre = new() { MaxLength = 100, UseSystemPasswordChar = true };
    private readonly TextBox sifreTekrar = new() { MaxLength = 100, UseSystemPasswordChar = true };
    private readonly CheckBox ornekVeri = new() { Text = "Denemek için örnek verileri yükle", Checked = true, AutoSize = true };

    public FrmIlkKurulum()
    {
        Arayuz.FormDuzeni(this, 130,
        [
            ("Firma adı", firmaAdi), ("Ad soyad", adSoyad), ("Kullanıcı adı", kullaniciAdi),
            ("Şifre", sifre), ("Şifre tekrar", sifreTekrar), ("Örnek veri", ornekVeri)
        ], Arayuz.Dugme("Kurulumu tamamla", Tamamla));
        Text = "ParçaHattı B2B — İlk kurulum";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        ShowInTaskbar = true;
        ClientSize = new Size(820, 400);

        var ust = new Label
        {
            Dock = DockStyle.Top, Height = 74, Padding = new Padding(22, 18, 10, 0), ForeColor = Tema.SolukMetin,
            Text = "Firmanızı ve yönetici hesabını oluşturun.\nŞifre en az 8 karakter olmalı, harf ve rakam içermelidir."
        };
        Controls.Add(ust);
        Controls.Add(FrmGiris.TanitimPaneli("Kuruluma hoş geldiniz", 320));
    }

    private void Tamamla()
    {
        if (sifre.Text != sifreTekrar.Text)
        {
            Arayuz.Uyari(this, "Şifreler aynı değil.");
            return;
        }
        UseWaitCursor = true;
        bool tamam = Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            using var islem = db.Database.BeginTransaction();
            var kullanici = new KullaniciServisi(db);
            if (!kullanici.HicKullaniciYok())
                throw new IslemUyarisi("Kurulum zaten tamamlanmış. Programı yeniden açın.");
            new FirmaServisi(db).Kaydet(new FirmaAyari { FirmaAdi = firmaAdi.Text });
            kullanici.Kaydet(new Kullanici
            {
                KullaniciAdi = kullaniciAdi.Text, AdSoyad = adSoyad.Text, Rol = KullaniciRolu.Yonetici
            }, sifre.Text);
            if (ornekVeri.Checked)
                Seeder.Seed(db);
            islem.Commit();
        }, "Kurulum tamamlanamadı. Veritabanı bağlantısını kontrol edin.");
        UseWaitCursor = false;
        if (tamam)
            DialogResult = DialogResult.OK;
    }
}
