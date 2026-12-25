namespace OtoParcaB2B;

/// <summary>Kullanıcı ekleme ve düzenleme penceresi.</summary>
public class FrmKullaniciDetay : Form
{
    private readonly int kullaniciId;
    private readonly TextBox kullaniciAdi = new() { MaxLength = 40 };
    private readonly TextBox adSoyad = new() { MaxLength = 100 };
    private readonly ComboBox rol = Arayuz.Secim();
    private readonly TextBox sifre = new() { MaxLength = 100, UseSystemPasswordChar = true };
    private readonly CheckBox aktif = new() { Text = "Giriş yapabilir", Checked = true, AutoSize = true };

    public FrmKullaniciDetay(Kullanici? kullanici = null)
    {
        Text = kullanici == null ? "Yeni kullanıcı" : "Kullanıcı düzenle";
        ClientSize = new Size(460, 290);
        rol.DisplayMember = nameof(RolSecenegi.Ad);
        rol.Items.AddRange([.. Enum.GetValues<KullaniciRolu>().Select(r => new RolSecenegi(r, Oturum.RolAdi(r)))]);
        rol.SelectedIndex = (int)(kullanici?.Rol ?? KullaniciRolu.Satis);
        if (kullanici != null)
        {
            kullaniciId = kullanici.Id;
            kullaniciAdi.Text = kullanici.KullaniciAdi;
            adSoyad.Text = kullanici.AdSoyad;
            aktif.Checked = kullanici.Aktif;
            sifre.PlaceholderText = "Değişmeyecekse boş bırakın";
        }
        Arayuz.FormDuzeni(this, 120,
            [("Kullanıcı adı", kullaniciAdi), ("Ad soyad", adSoyad), ("Rol", rol), ("Şifre", sifre), ("Durum", aktif)],
            Arayuz.Dugme("Kaydet", Kaydet));
    }

    private void Kaydet()
    {
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new KullaniciServisi(db).Kaydet(new Kullanici
            {
                Id = kullaniciId, KullaniciAdi = kullaniciAdi.Text, AdSoyad = adSoyad.Text,
                Rol = ((RolSecenegi)rol.SelectedItem!).Rol, Aktif = aktif.Checked
            }, sifre.Text);
        }, "Kullanıcı kaydedilemedi."))
            DialogResult = DialogResult.OK;
    }

    private sealed record RolSecenegi(KullaniciRolu Rol, string Ad);
}
