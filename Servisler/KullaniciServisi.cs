namespace OtoParcaB2B;

/// <summary>Giriş, kullanıcı ekleme ve şifre işlemleri.</summary>
public class KullaniciServisi(AppDbContext db)
{
    private const int EnCokHataliGiris = 5;
    private const int KilitDakika = 5;

    public bool HicKullaniciYok() => !db.Kullanicilar.Any();

    private static string AdDuzelt(string ad) => ad.Trim().ToLowerInvariant();

    /// <summary>Kullanıcı adı ve şifre doğruysa kullanıcıyı döndürür, değilse uyarı verir.</summary>
    public Kullanici GirisYap(string kullaniciAdi, string sifre)
    {
        string ad = AdDuzelt(kullaniciAdi);
        var kullanici = db.Kullanicilar.SingleOrDefault(k => k.KullaniciAdi == ad);

        // Hangi bilginin yanlış olduğunu söylemiyoruz. Böylece kullanıcı adları tahmin edilemez.
        if (kullanici == null || !kullanici.Aktif)
            throw new IslemUyarisi("Kullanıcı adı veya şifre hatalı.");

        if (kullanici.KilitBitis > DateTime.Now)
            throw new IslemUyarisi($"Çok fazla hatalı deneme yapıldı. {kullanici.KilitBitis:HH:mm} sonrasında tekrar deneyin.");

        if (!SifreServisi.Dogrula(sifre, kullanici.SifreOzeti))
        {
            kullanici.HataliGiris++;
            if (kullanici.HataliGiris >= EnCokHataliGiris)
            {
                kullanici.KilitBitis = DateTime.Now.AddMinutes(KilitDakika);
                kullanici.HataliGiris = 0;
                IslemGecmisi.Ekle(db, "Giriş", $"{ad} hesabı hatalı denemeler nedeniyle {KilitDakika} dakika kilitlendi.");
            }
            db.SaveChanges();
            throw new IslemUyarisi("Kullanıcı adı veya şifre hatalı.");
        }

        kullanici.HataliGiris = 0;
        kullanici.KilitBitis = null;
        kullanici.SonGiris = DateTime.Now;
        db.SaveChanges();
        return kullanici;
    }

    /// <summary>Id = 0 ise yeni kullanıcı ekler, değilse günceller. Düzenlemede şifre boşsa eski şifre kalır.</summary>
    public Kullanici Kaydet(Kullanici bilgiler, string yeniSifre)
    {
        string ad = AdDuzelt(bilgiler.KullaniciAdi);
        string adSoyad = bilgiler.AdSoyad.Trim();
        if (ad.Length is < 3 or > 40 || ad.Any(char.IsWhiteSpace))
            throw new IslemUyarisi("Kullanıcı adı 3-40 karakter olmalı ve boşluk içermemelidir.");
        if (adSoyad.Length is 0 or > 100)
            throw new IslemUyarisi("Ad soyad girin.");
        if (db.Kullanicilar.Any(k => k.KullaniciAdi == ad && k.Id != bilgiler.Id))
            throw new IslemUyarisi("Bu kullanıcı adı zaten kullanılıyor.");

        bool yeni = bilgiler.Id == 0;
        var kullanici = yeni ? new Kullanici() : db.Kullanicilar.Find(bilgiler.Id)
            ?? throw new IslemUyarisi("Kullanıcı bulunamadı.");

        // Programda en az bir aktif yönetici kalmalı, yoksa kimse ayarlara giremez.
        bool yoneticilikBitiyor = !yeni && kullanici is { Rol: KullaniciRolu.Yonetici, Aktif: true }
            && (bilgiler.Rol != KullaniciRolu.Yonetici || !bilgiler.Aktif);
        if (yoneticilikBitiyor && !db.Kullanicilar.Any(k =>
                k.Id != kullanici.Id && k.Rol == KullaniciRolu.Yonetici && k.Aktif))
            throw new IslemUyarisi("En az bir aktif yönetici kalmalıdır.");

        if (yeni || yeniSifre.Length > 0)
        {
            SifreServisi.KurallariKontrolEt(yeniSifre);
            kullanici.SifreOzeti = SifreServisi.OzetOlustur(yeniSifre);
        }
        kullanici.KullaniciAdi = ad;
        kullanici.AdSoyad = adSoyad;
        kullanici.Rol = bilgiler.Rol;
        kullanici.Aktif = bilgiler.Aktif;
        if (yeni)
            db.Kullanicilar.Add(kullanici);

        IslemGecmisi.Ekle(db, "Kullanıcı", $"{ad} {(yeni ? "eklendi" : "güncellendi")} ({Oturum.RolAdi(kullanici.Rol)}).");
        db.SaveChanges();
        return kullanici;
    }

    public void SifreDegistir(int kullaniciId, string eskiSifre, string yeniSifre)
    {
        var kullanici = db.Kullanicilar.Find(kullaniciId) ?? throw new IslemUyarisi("Kullanıcı bulunamadı.");
        if (!SifreServisi.Dogrula(eskiSifre, kullanici.SifreOzeti))
            throw new IslemUyarisi("Mevcut şifre hatalı.");
        SifreServisi.KurallariKontrolEt(yeniSifre);
        kullanici.SifreOzeti = SifreServisi.OzetOlustur(yeniSifre);
        IslemGecmisi.Ekle(db, "Kullanıcı", $"{kullanici.KullaniciAdi} şifresini değiştirdi.");
        db.SaveChanges();
    }
}
