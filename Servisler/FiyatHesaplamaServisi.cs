using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Bir ürünün belirli bir bayi için hesaplanmış fiyat dökümü.
/// </summary>
public sealed record FiyatSonucu(
    decimal ListeFiyati,
    decimal BayiIskontoOrani,
    decimal GrupSonrasiFiyat,
    decimal KampanyaIndirimOrani,
    string? KampanyaAdi,
    decimal NetFiyat,
    decimal ToplamIndirimOrani)
{
    public bool KampanyaVar => KampanyaIndirimOrani > 0;
}

/// <summary>
/// Bayiye özel net ürün fiyatını hesaplayan servis.
/// Hesaplama sırası:
/// 1. Ürünün liste fiyatı alınır.
/// 2. Önce bayinin iskonto grubunun oranı (grup atanmamışsa bayinin kendi iskonto oranı) uygulanır.
/// 3. Ürün bugün itibarıyla aktif bir kampanyaya dahilse, kampanya indirimi kalan tutar üzerine uygulanır.
/// 4. Sonuç kuruş (2 ondalık) hassasiyetinde yuvarlanır ve toplam efektif indirim oranı hesaplanır.
/// </summary>
public class FiyatHesaplamaServisi(AppDbContext db)
{
    /// <summary>
    /// Belirli bir bayi ve ürün için veritabanından bilgileri okuyarak net fiyatı hesaplar.
    /// </summary>
    public FiyatSonucu Hesapla(int bayiId, int urunId, DateTime? tarih = null)
    {
        var bayi = db.Bayiler.AsNoTracking()
            .Include(b => b.IskontoGrubu)
            .SingleOrDefault(b => b.Id == bayiId);
        var urun = db.Urunler.AsNoTracking()
            .SingleOrDefault(u => u.Id == urunId)
            ?? throw new IslemUyarisi("Fiyatı hesaplanacak ürün bulunamadı.");

        var aktifKampanyalar = AktifKampanyalariGetir(tarih);
        return Hesapla(bayi, urun, aktifKampanyalar);
    }

    /// <summary>
    /// Verilen tarihte geçerli (Aktif = true ve başlangıç-bitiş aralığında) tüm kampanyaları ürünleri ile getirir.
    /// Toplu listelemelerde veritabanına tek sorgu atmak için kullanılır.
    /// </summary>
    public List<Kampanya> AktifKampanyalariGetir(DateTime? tarih = null)
    {
        DateTime gun = (tarih ?? DateTime.Today).Date;
        return db.Kampanyalar.AsNoTracking()
            .Include(k => k.KampanyaUrunler)
            .Where(k => k.Aktif && k.BaslangicTarihi.Date <= gun && k.BitisTarihi.Date >= gun)
            .ToList();
    }

    /// <summary>
    /// Hazır yüklenmiş bayi, ürün ve aktif kampanya listesi üzerinden net fiyatı hesaplar.
    /// </summary>
    public static FiyatSonucu Hesapla(Bayi? bayi, Urun urun, IReadOnlyList<Kampanya> aktifKampanyalar)
    {
        // ADIM 1: Ürünün katalogdaki liste fiyatını al.
        decimal listeFiyati = urun.Fiyat;

        // ADIM 2: Bayi iskonto oranını belirle.
        // Bayi bir iskonto grubuna bağlıysa grubun oranı geçerlidir; değilse bayinin kendi iskonto oranı kullanılır.
        decimal bayiIskonto = bayi == null
            ? 0m
            : (bayi.IskontoGrubu != null ? bayi.IskontoGrubu.IskontoOrani : bayi.IskontoOrani);

        // ADIM 3: Liste fiyatına önce bayi iskonto grubu oranını uygula.
        decimal grupSonrasi = Math.Round(listeFiyati * (1m - bayiIskonto / 100m), 2, MidpointRounding.AwayFromZero);

        // ADIM 4: Bu ürünü kapsayan aktif kampanyaları bul; birden fazla varsa bayi lehine en yüksek oranı seç.
        var enIyiKampanya = aktifKampanyalar
            .Where(k => k.KampanyaUrunler.Any(ku => ku.UrunId == urun.Id))
            .OrderByDescending(k => k.IndirimOrani)
            .FirstOrDefault();

        decimal kampanyaOrani = enIyiKampanya?.IndirimOrani ?? 0m;
        string? kampanyaAdi = enIyiKampanya?.Ad;

        // ADIM 5: Aktif kampanya varsa, grup iskontosu düşülmüş tutar üzerine kampanya indirimini uygula.  
        decimal netFiyat = kampanyaOrani > 0
            ? Math.Round(grupSonrasi * (1m - kampanyaOrani / 100m), 2, MidpointRounding.AwayFromZero)
            : grupSonrasi;

        // ADIM 6: Liste fiyatına göre toplam efektif indirim yüzdesini hesapla (rozette göstermek için).
        decimal toplamIndirim = listeFiyati > 0
            ? Math.Round((1m - (netFiyat / listeFiyati)) * 100m, 2, MidpointRounding.AwayFromZero)
            : 0m;

        return new FiyatSonucu(
            ListeFiyati: listeFiyati,
            BayiIskontoOrani: bayiIskonto,
            GrupSonrasiFiyat: grupSonrasi,
            KampanyaIndirimOrani: kampanyaOrani,
            KampanyaAdi: kampanyaAdi,
            NetFiyat: netFiyat,
            ToplamIndirimOrani: toplamIndirim);
    }
}
