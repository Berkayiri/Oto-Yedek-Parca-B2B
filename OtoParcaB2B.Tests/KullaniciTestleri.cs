namespace OtoParcaB2B.Tests;

public class KullaniciTestleri
{
    // Yalnızca bellekteki test veritabanında kullanılan deneme şifresi
    private const string Sifre = "deneme1234";

    private static Kullanici Yonetici() => new() { KullaniciAdi = "Patron", AdSoyad = "Test Yönetici", Rol = KullaniciRolu.Yonetici };

    [Fact]
    public void DogruSifreGirerYanlisSifreGiremez()
    {
        using var db = TestVeritabani.Bos();
        var servis = new KullaniciServisi(db);
        servis.Kaydet(Yonetici(), Sifre);

        Assert.DoesNotContain(Sifre, db.Kullanicilar.Single().SifreOzeti);
        Assert.Equal("patron", servis.GirisYap(" PATRON ", Sifre).KullaniciAdi);
        Assert.Throws<IslemUyarisi>(() => servis.GirisYap("patron", "yanlis1234"));
        Assert.Throws<IslemUyarisi>(() => servis.GirisYap("yok", Sifre));
    }

    [Fact]
    public void BesHataliDenemeHesabiKilitler()
    {
        using var db = TestVeritabani.Bos();
        var servis = new KullaniciServisi(db);
        servis.Kaydet(Yonetici(), Sifre);
        for (int i = 0; i < 5; i++)
            Assert.Throws<IslemUyarisi>(() => servis.GirisYap("patron", "yanlis1234"));
        var uyari = Assert.Throws<IslemUyarisi>(() => servis.GirisYap("patron", Sifre));
        Assert.Contains("Çok fazla", uyari.Message);

        db.Kullanicilar.Single().KilitBitis = DateTime.Now.AddMinutes(-1);
        db.SaveChanges();
        Assert.NotNull(servis.GirisYap("patron", Sifre));
    }

    [Fact]
    public void ZayifSifreVeSonYoneticininSilinmesiEngellenir()
    {
        using var db = TestVeritabani.Bos();
        var servis = new KullaniciServisi(db);
        Assert.Throws<IslemUyarisi>(() => servis.Kaydet(Yonetici(), "kisa1"));
        Assert.Throws<IslemUyarisi>(() => servis.Kaydet(Yonetici(), "sadeceharf"));
        var kayit = servis.Kaydet(Yonetici(), Sifre);
        Assert.Throws<IslemUyarisi>(() => servis.Kaydet(new Kullanici
            { Id = kayit.Id, KullaniciAdi = "patron", AdSoyad = "Test", Rol = KullaniciRolu.Yonetici, Aktif = false }, ""));
    }
}
