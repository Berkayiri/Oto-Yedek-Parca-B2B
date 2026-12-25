namespace OtoParcaB2B;

/// <summary>Giriş yapan kullanıcının kendi şifresini değiştirdiği pencere.</summary>
public class FrmSifreDegistir : Form
{
    private readonly TextBox eski = new() { UseSystemPasswordChar = true, MaxLength = 100 };
    private readonly TextBox yeni = new() { UseSystemPasswordChar = true, MaxLength = 100 };
    private readonly TextBox tekrar = new() { UseSystemPasswordChar = true, MaxLength = 100 };

    public FrmSifreDegistir()
    {
        Text = "Şifre değiştir";
        ClientSize = new Size(440, 210);
        Arayuz.FormDuzeni(this, 130, [("Mevcut şifre", eski), ("Yeni şifre", yeni), ("Yeni şifre tekrar", tekrar)],
            Arayuz.Dugme("Değiştir", Degistir));
    }

    private void Degistir()
    {
        if (yeni.Text != tekrar.Text)
        {
            Arayuz.Uyari(this, "Yeni şifreler aynı değil.");
            return;
        }
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new KullaniciServisi(db).SifreDegistir(Oturum.Aktif!.Id, eski.Text, yeni.Text);
        }, "Şifre değiştirilemedi."))
            DialogResult = DialogResult.OK;
    }
}
