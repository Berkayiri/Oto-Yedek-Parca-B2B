using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public enum RaporTuru { GunlukSatis, BayiSatis, UrunSatis, MarkaSatis, BayiRisk, StokDegeri, KritikStok }

/// <summary>Bir raporun ekranda gösterilecek sonucu: sütunlar, satırlar ve özet cümlesi.</summary>
public sealed record RaporSonucu(string Baslik, List<BelgeSutunu> Sutunlar, List<object[]> Satirlar, string Ozet);

/// <summary>
/// Raporlar ekranındaki bütün raporları hesaplar. Satış raporlarında iptal edilen siparişler sayılmaz,
/// iade edilen adetler düşülür ve tutarlar KDV hariçtir.
/// </summary>
public class RaporServisi(AppDbContext db)
{
    public static string Ad(RaporTuru tur) => tur switch
    {
        RaporTuru.GunlukSatis => "Günlük satışlar",
        RaporTuru.BayiSatis => "Bayilere göre satış",
        RaporTuru.UrunSatis => "Ürünlere göre satış",
        RaporTuru.MarkaSatis => "Markalara göre satış",
        RaporTuru.BayiRisk => "Bayi risk durumu",
        RaporTuru.StokDegeri => "Stok değeri",
        RaporTuru.KritikStok => "Kritik stok (sipariş önerisi)",
        _ => tur.ToString()
    };

    /// <summary>Rapor seçilen tarih aralığını kullanıyor mu? Stok ve risk raporları bugünü gösterir.</summary>
    public static bool TarihKullanir(RaporTuru tur) => tur is RaporTuru.GunlukSatis or RaporTuru.BayiSatis
        or RaporTuru.UrunSatis or RaporTuru.MarkaSatis;

    public RaporSonucu Hazirla(RaporTuru tur, DateTime baslangic, DateTime bitis)
    {
        if (TarihKullanir(tur) && bitis.Date < baslangic.Date)
            throw new IslemUyarisi("Bitiş tarihi başlangıçtan önce olamaz.");
        return tur switch
        {
            RaporTuru.BayiRisk => BayiRisk(),
            RaporTuru.StokDegeri => StokDegeri(),
            RaporTuru.KritikStok => KritikStok(),
            _ => Satis(tur, baslangic.Date, bitis.Date.AddDays(1))
        };
    }

    private RaporSonucu Satis(RaporTuru tur, DateTime ilk, DateTime son)
    {
        var kalemler = db.SiparisKalemleri.AsNoTracking()
            .Where(k => k.Siparis.Durum != SiparisDurumu.Iptal && k.Siparis.Tarih >= ilk && k.Siparis.Tarih < son)
            .Select(k => new
            {
                k.SiparisId, k.Siparis.Tarih, Bayi = k.Siparis.Bayi.Unvan, k.Urun.UrunKodu, UrunAdi = k.Urun.Ad,
                Marka = k.Urun.Marka == null ? "" : k.Urun.Marka.Ad, k.Adet, k.IadeAdedi, k.NetTutar
            }).ToList()
            .Select(k => new
            {
                k.SiparisId, k.Tarih, k.Bayi, k.UrunKodu, k.UrunAdi, k.Marka, Adet = k.Adet - k.IadeAdedi,
                Tutar = Math.Round(k.NetTutar * (k.Adet - k.IadeAdedi) / k.Adet, 2, MidpointRounding.AwayFromZero)
            }).ToList();

        string ozet = $"Toplam satış {kalemler.Sum(k => k.Tutar):N2} ₺ (KDV hariç)   ·   " +
                      $"{kalemler.Select(k => k.SiparisId).Distinct().Count():N0} sipariş   ·   {kalemler.Sum(k => k.Adet):N0} adet";
        BelgeSutunu siparis = new("Sipariş", 12, true), adet = new("Adet", 12, true), tutar = new("Net satış", 20, true);

        return tur switch
        {
            RaporTuru.GunlukSatis => new(Ad(tur), [new("Tarih", 30), siparis, adet, tutar],
                kalemler.GroupBy(k => k.Tarih.Date).OrderByDescending(g => g.Key).Select(g => new object[]
                    { g.Key, g.Select(k => k.SiparisId).Distinct().Count(), g.Sum(k => k.Adet), g.Sum(k => k.Tutar) }).ToList(), ozet),
            RaporTuru.BayiSatis => new(Ad(tur), [new("Bayi", 45), siparis, adet, tutar],
                kalemler.GroupBy(k => k.Bayi).OrderByDescending(g => g.Sum(k => k.Tutar)).Select(g => new object[]
                    { g.Key, g.Select(k => k.SiparisId).Distinct().Count(), g.Sum(k => k.Adet), g.Sum(k => k.Tutar) }).ToList(), ozet),
            RaporTuru.UrunSatis => new(Ad(tur), [new("Parça kodu", 20), new("Ürün", 40), new("Marka", 18), adet, tutar],
                kalemler.GroupBy(k => new { k.UrunKodu, k.UrunAdi, k.Marka }).OrderByDescending(g => g.Sum(k => k.Tutar))
                    .Select(g => new object[] { g.Key.UrunKodu, g.Key.UrunAdi, g.Key.Marka, g.Sum(k => k.Adet), g.Sum(k => k.Tutar) }).ToList(), ozet),
            _ => new(Ad(tur), [new("Marka", 45), siparis, adet, tutar],
                kalemler.GroupBy(k => k.Marka).OrderByDescending(g => g.Sum(k => k.Tutar)).Select(g => new object[]
                    { g.Key, g.Select(k => k.SiparisId).Distinct().Count(), g.Sum(k => k.Adet), g.Sum(k => k.Tutar) }).ToList(), ozet)
        };
    }

    private RaporSonucu BayiRisk()
    {
        var bakiyeler = new CariServisi(db).TumBakiyeler();
        var satirlar = db.Bayiler.AsNoTracking().Where(b => b.Aktif).ToList()
            .Select(b => (Bayi: b, Risk: new RiskDurumu(b.RiskLimiti, bakiyeler.GetValueOrDefault(b.Id))))
            .OrderByDescending(x => x.Risk.DolulukYuzdesi).ThenBy(x => x.Bayi.Unvan).ToList();
        return new(Ad(RaporTuru.BayiRisk),
            [new("Bayi kodu", 15), new("Bayi", 35), new("Risk limiti", 18, true), new("Güncel borç", 18, true),
             new("Kullanılabilir", 18, true), new("Doluluk %", 12, true)],
            satirlar.Select(x => new object[]
                { x.Bayi.BayiKodu, x.Bayi.Unvan, x.Risk.Limit, x.Risk.Bakiye, x.Risk.KullanilabilirTutar, x.Risk.DolulukYuzdesi }).ToList(),
            $"Toplam alacak {satirlar.Sum(x => Math.Max(0, x.Risk.Bakiye)):N2} ₺   ·   " +
            $"{satirlar.Count(x => x.Risk.DolulukYuzdesi >= 90)} bayinin limiti dolmak üzere");
    }

    private RaporSonucu StokDegeri()
    {
        var satirlar = db.Urunler.AsNoTracking().GroupBy(u => u.Marka!.Ad)
            .Select(g => new { Marka = g.Key, Cesit = g.Count(), Adet = g.Sum(u => u.Stok), Deger = g.Sum(u => u.Stok * u.Fiyat) })
            .OrderByDescending(x => x.Deger).ToList();
        return new(Ad(RaporTuru.StokDegeri), [new("Marka", 40), new("Ürün çeşidi", 15, true), new("Stok adedi", 15, true), new("Liste değeri", 25, true)],
            satirlar.Select(x => new object[] { x.Marka, x.Cesit, x.Adet, x.Deger }).ToList(),
            $"Toplam stok değeri {satirlar.Sum(x => x.Deger):N2} ₺ (liste fiyatı, KDV hariç)");
    }

    private RaporSonucu KritikStok()
    {
        var satirlar = db.Urunler.AsNoTracking().Include(u => u.Marka).Where(u => u.Stok < u.KritikStok)
            .OrderBy(u => u.Stok).ThenBy(u => u.UrunKodu).ToList();
        // Öneri: stoku kritik seviyenin iki katına çıkaracak kadar sipariş ver
        return new(Ad(RaporTuru.KritikStok),
            [new("Parça kodu", 18), new("Ürün", 36), new("Marka", 16), new("Raf", 10), new("Stok", 10, true), new("Kritik stok", 12, true), new("Önerilen sipariş", 16, true)],
            satirlar.Select(u => new object[] { u.UrunKodu, u.Ad, u.Marka?.Ad ?? "", u.RafNo, u.Stok, u.KritikStok, u.KritikStok * 2 - u.Stok }).ToList(),
            $"{satirlar.Count} ürün kritik seviyenin altında, {satirlar.Count(u => u.Stok == 0)} ürün tükendi");
    }
}
