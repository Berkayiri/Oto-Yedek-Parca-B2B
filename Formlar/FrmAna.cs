namespace OtoParcaB2B;

/// <summary>
/// Ana pencere. Solda menü, sağda seçilen ekran bulunur.
/// Menüye yeni bir satır eklemek için kurucudaki MenuEkle satırlarına bakın.
/// </summary>
public class FrmAna : Form
{
    private readonly Panel icerik = new() { Dock = DockStyle.Fill, BackColor = Tema.Zemin };
    private readonly FlowLayoutPanel menu = new()
    {
        Dock = DockStyle.Fill, BackColor = Tema.AnaRenk, FlowDirection = FlowDirection.TopDown,
        WrapContents = false, AutoScroll = true, Padding = new Padding(13, 4, 0, 8)
    };
    private MenuDugmesi? seciliDugme;

    /// <summary>Kullanıcı "Oturumu kapat" dediyse true olur ve giriş ekranına dönülür.</summary>
    public bool OturumKapatildi { get; private set; }

    public FrmAna()
    {
        Text = "ParçaHattı B2B — Oto Yedek Parça Yönetim Sistemi";
        Font = Tema.FontNormal;
        ForeColor = Tema.Metin;
        BackColor = Tema.Zemin;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1340, 760);
        WindowState = FormWindowState.Maximized; // Tam ekran açılır
        MinimumSize = new Size(1140, 680);

        // SOL MENÜ: her satır (yetki, yazı, simge, açılacak ekran) bilgisidir
        BaslikEkle("GENEL");
        MenuEkle(Modul.AnaSayfa, "Ana Sayfa", Simge.AnaSayfa, () => new UcAnaSayfa());
        BaslikEkle("SATIŞ", Modul.Siparisler, Modul.Bayiler, Modul.CariHesap);
        MenuEkle(Modul.Siparisler, "Siparişler", Simge.Siparis, () => new UcSiparisler());
        MenuEkle(Modul.Bayiler, "Bayiler", Simge.Bayi, () => new UcBayiler());
        MenuEkle(Modul.CariHesap, "Cari Hesap", Simge.Cari, () => new UcCariHesap());
        MenuEkle(Modul.IskontoGruplari, "İskonto Grupları", Simge.Etiket, () => new UcIskontoGruplari());
        MenuEkle(Modul.Kampanyalar, "Kampanyalar", Simge.Kampanya, () => new UcKampanyalar());
        BaslikEkle("ÜRÜN VE DEPO", Modul.Urunler, Modul.Stok);
        MenuEkle(Modul.Urunler, "Ürünler", Simge.Urun, () => new UcUrunler());
        MenuEkle(Modul.GelismisArama, "Araca Göre Arama", Simge.Araba, () => new UcGelismisArama());
        MenuEkle(Modul.Stok, "Stok Hareketleri", Simge.Stok, () => new UcStok());
        BaslikEkle("YÖNETİM", Modul.Raporlar, Modul.Kullanicilar);
        MenuEkle(Modul.Raporlar, "Raporlar", Simge.Rapor, () => new UcRaporlar());
        MenuEkle(Modul.Kullanicilar, "Kullanıcılar", Simge.Kullanici, () => new UcKullanicilar());
        MenuEkle(Modul.IslemGecmisi, "İşlem Geçmişi", Simge.Gecmis, () => new UcIslemGecmisi());
        MenuEkle(Modul.Ayarlar, "Ayarlar", Simge.Ayar, () => new UcAyarlar());

        var sol = new Panel { Dock = DockStyle.Left, Width = 232, BackColor = Tema.AnaRenk };
        sol.Controls.Add(menu);
        sol.Controls.Add(LogoOlustur());
        sol.Controls.Add(KullaniciAlaniOlustur());
        Controls.Add(icerik);
        Controls.Add(sol);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        menu.Controls.OfType<MenuDugmesi>().FirstOrDefault()?.PerformClick();
    }

    private static Panel LogoOlustur()
    {
        var logo = new Panel { Dock = DockStyle.Top, Height = 76 };
        logo.Controls.Add(new Label
        {
            Text = "ParçaHattı", Font = new Font("Segoe UI", 17f, FontStyle.Bold), ForeColor = Color.White,
            Location = new Point(20, 12), AutoSize = true
        });
        logo.Controls.Add(new Label
        {
            Text = "B2B Toptan Satış Sistemi", Font = Tema.FontKucuk, ForeColor = Tema.Vurgu, Location = new Point(23, 45), AutoSize = true
        });
        return logo;
    }

    /// <summary>Menünün altındaki kullanıcı adı, şifre değiştirme ve oturumu kapatma bölümü.</summary>
    private Panel KullaniciAlaniOlustur()
    {
        var alan = new Panel { Dock = DockStyle.Bottom, Height = 124 };
        alan.Controls.Add(new Panel { Bounds = new Rectangle(16, 0, 200, 1), BackColor = Tema.AnaRenkAcik });
        alan.Controls.Add(new Label
        {
            Text = Oturum.Aktif?.AdSoyad ?? "", Font = Tema.FontKalin, ForeColor = Color.White,
            Bounds = new Rectangle(23, 9, 195, 20), AutoEllipsis = true
        });
        alan.Controls.Add(new Label
        {
            Text = Oturum.Aktif == null ? "" : Oturum.RolAdi(Oturum.Aktif.Rol), Font = Tema.FontKucuk,
            ForeColor = Color.FromArgb(148, 163, 184), Bounds = new Rectangle(23, 28, 195, 17)
        });
        var sifre = new MenuDugmesi("Şifre değiştir", Simge.Kilit) { Location = new Point(13, 47), Height = 34 };
        sifre.Click += (_, _) =>
        {
            using var form = new FrmSifreDegistir();
            if (form.ShowDialog(this) == DialogResult.OK)
                Arayuz.Basari(this, "Şifreniz değiştirildi.");
        };
        var cikis = new MenuDugmesi("Oturumu kapat", Simge.Cikis) { Location = new Point(13, 82), Height = 34 };
        cikis.Click += (_, _) => { OturumKapatildi = true; Close(); };
        alan.Controls.Add(sifre);
        alan.Controls.Add(cikis);
        return alan;
    }

    // Altında görünecek hiçbir bölüm yoksa başlık da gizlenir.
    private void BaslikEkle(string metin, params Modul[] bolumler)
    {
        if (bolumler.Length > 0 && !bolumler.Any(Oturum.YetkiVar) || metin == "GENEL" && !Oturum.YetkiVar(Modul.AnaSayfa))
            return;
        menu.Controls.Add(new Label
        {
            Text = metin, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true, Margin = new Padding(11, 7, 0, 2)
        });
    }

    private void MenuEkle(Modul modul, string ad, string simge, Func<UserControl> ekranOlustur)
    {
        if (!Oturum.YetkiVar(modul))
            return;
        var dugme = new MenuDugmesi(ad, simge);
        dugme.Click += (_, _) =>
        {
            if (seciliDugme == dugme)
                return;
            // Önceki ekranı kapat, yenisini aç
            while (icerik.Controls.Count > 0)
                icerik.Controls[0].Dispose();
            if (seciliDugme != null)
                seciliDugme.Secili = false;
            seciliDugme = dugme;
            dugme.Secili = true;

            var ekran = ekranOlustur();
            ekran.Dock = DockStyle.Fill;
            icerik.Controls.Add(ekran);
        };
        menu.Controls.Add(dugme);
    }
}
