namespace OtoParcaB2B;

/// <summary>Sol menüdeki bölümler. Yetkiler bu listeye göre verilir.</summary>
public enum Modul
{
    AnaSayfa, Urunler, GelismisArama, Bayiler, IskontoGruplari, Kampanyalar,
    Siparisler, Stok, CariHesap, Raporlar, Kullanicilar, IslemGecmisi, Ayarlar
}

/// <summary>Şu anda programı kullanan kişiyi ve hangi bölümlere girebileceğini tutar.</summary>
public static class Oturum
{
    public static Kullanici? Aktif { get; set; }

    public static string KullaniciAdi => Aktif?.KullaniciAdi ?? "sistem";

    // Her rolün görebileceği bölümler
    private static readonly Dictionary<KullaniciRolu, Modul[]> Yetkiler = new()
    {
        [KullaniciRolu.Yonetici] = Enum.GetValues<Modul>(),
        [KullaniciRolu.Satis] = [Modul.AnaSayfa, Modul.Urunler, Modul.GelismisArama, Modul.Bayiler, Modul.Siparisler, Modul.CariHesap],
        [KullaniciRolu.Depo] = [Modul.Urunler, Modul.GelismisArama, Modul.Siparisler, Modul.Stok],
        [KullaniciRolu.Muhasebe] = [Modul.AnaSayfa, Modul.Bayiler, Modul.Siparisler, Modul.CariHesap, Modul.Raporlar]
    };

    public static bool YetkiVar(Modul modul) => Aktif != null && Yetkiler[Aktif.Rol].Contains(modul);

    /// <summary>Fiyat, stok ve ürün kartı değiştirebilenler</summary>
    public static bool UrunDuzenleyebilir => RolVar(KullaniciRolu.Yonetici, KullaniciRolu.Depo);

    /// <summary>Yeni sipariş girebilenler</summary>
    public static bool SiparisGirebilir => RolVar(KullaniciRolu.Yonetici, KullaniciRolu.Satis);

    /// <summary>Bayinin risk limitini ve iskontosunu değiştirebilenler</summary>
    public static bool RiskDegistirebilir => RolVar(KullaniciRolu.Yonetici, KullaniciRolu.Muhasebe);

    /// <summary>Tahsilat kaydedebilenler</summary>
    public static bool TahsilatGirebilir => RolVar(KullaniciRolu.Yonetici, KullaniciRolu.Muhasebe);

    // Oturum yoksa (testler ve örnek veri yükleyicisi) işlem sistem adına yapılır.
    private static bool RolVar(params KullaniciRolu[] roller) => Aktif == null || roller.Contains(Aktif.Rol);

    public static string RolAdi(KullaniciRolu rol) => rol switch
    {
        KullaniciRolu.Yonetici => "Yönetici",
        KullaniciRolu.Satis => "Satış",
        KullaniciRolu.Depo => "Depo",
        KullaniciRolu.Muhasebe => "Muhasebe",
        _ => rol.ToString()
    };
}
