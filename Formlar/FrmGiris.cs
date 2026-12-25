namespace OtoParcaB2B;

/// <summary>Kullanıcı adı ve şifreyle giriş penceresi.</summary>
public class FrmGiris : Form
{
    private readonly TextBox kullaniciAdi = new() { MaxLength = 40 };
    private readonly TextBox sifre = new() { MaxLength = 100, UseSystemPasswordChar = true };

    public FrmGiris()
    {
        Text = "ParçaHattı B2B — Giriş";
        Font = Tema.FontNormal;
        BackColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(800, 460);

        Controls.Add(TanitimPaneli("Toptancı ve bayiler\niçin tek sistem", 350));

        var baslik = new Label { Text = "Hoş geldiniz", Font = Tema.FontBaslik, ForeColor = Tema.AnaRenk, Location = new Point(420, 74), AutoSize = true };
        var altBaslik = new Label { Text = "Devam etmek için giriş yapın.", ForeColor = Tema.SolukMetin, Location = new Point(424, 112), AutoSize = true };
        var giris = Arayuz.Dugme("Giriş yap", GirisYap);
        giris.Bounds = new Rectangle(424, 306, 310, 42);
        Controls.AddRange([baslik, altBaslik,
            AlanBasligi("Kullanıcı adı", 158), AlanBasligi("Şifre", 226), kullaniciAdi, sifre, giris]);
        kullaniciAdi.Font = sifre.Font = new Font("Segoe UI", 11.5f);
        kullaniciAdi.Bounds = new Rectangle(424, 180, 310, 30);
        sifre.Bounds = new Rectangle(424, 248, 310, 30);
        AcceptButton = giris;
        ActiveControl = kullaniciAdi;
    }

    private static Label AlanBasligi(string metin, int y) =>
        new() { Text = metin, Font = Tema.FontKalin, ForeColor = Tema.Metin, Location = new Point(421, y), AutoSize = true };

    /// <summary>Giriş ve kurulum pencerelerinin solundaki lacivert bölüm.</summary>
    internal static Panel TanitimPaneli(string slogan, int genislik)
    {
        var panel = new Panel { Dock = DockStyle.Left, Width = genislik, BackColor = Tema.AnaRenk };
        panel.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = Tema.Vurgu });
        panel.Controls.Add(new Label
        {
            Text = Simge.Araba, Font = new Font("Segoe MDL2 Assets", 34), ForeColor = Tema.Vurgu, Location = new Point(34, 62), AutoSize = true
        });
        panel.Controls.Add(new Label
        {
            Text = "ParçaHattı B2B", Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = Color.White, Location = new Point(34, 134), AutoSize = true
        });
        panel.Controls.Add(new Label
        {
            Text = slogan, Font = new Font("Segoe UI", 13), ForeColor = Color.FromArgb(203, 213, 225), Location = new Point(38, 188), AutoSize = true
        });
        panel.Controls.Add(new Label
        {
            Text = "Sipariş  ·  Stok  ·  Cari hesap  ·  Risk takibi", Font = Tema.FontKucuk,
            ForeColor = Color.FromArgb(148, 163, 184), Location = new Point(39, 262), AutoSize = true
        });
        return panel;
    }

    private void GirisYap()
    {
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            Oturum.Aktif = new KullaniciServisi(db).GirisYap(kullaniciAdi.Text, sifre.Text);
        }, "Giriş yapılamadı. Veritabanı bağlantısını kontrol edin."))
        {
            DialogResult = DialogResult.OK;
            return;
        }
        sifre.Clear();
        sifre.Focus();
    }
}
