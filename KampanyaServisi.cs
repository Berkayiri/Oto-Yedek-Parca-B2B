using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public enum KampanyaDurumu { Aktif, Yakinda, SuresiDoldu, Pasif }

/// <summary>
/// Kampanya tanımları ve kampanya-ürün eşleştirmelerini yöneten servis.
/// </summary>
public class KampanyaServisi(AppDbContext db)
{
    /// <summary>
    /// Kampanyanın aktiflik bayrağı ve tarih aralığına göre güncel durumunu belirler.
    /// </summary>
    public static KampanyaDurumu DurumHesapla(Kampanya k, DateTime? tarih = null)
    {
        if (!k.Aktif)
            return KampanyaDurumu.Pasif;
        DateTime gun = (tarih ?? DateTime.Today).Date;
        if (gun < k.BaslangicTarihi.Date)
            return KampanyaDurumu.Yakinda;
        if (gun > k.BitisTarihi.Date)
            return KampanyaDurumu.SuresiDoldu;
        return KampanyaDurumu.Aktif;
    }

    public static string DurumAdi(KampanyaDurumu durum) => durum switch
    {
        KampanyaDurumu.Aktif => "Aktif",
        KampanyaDurumu.Yakinda => "Yakında",
        KampanyaDurumu.SuresiDoldu => "Süresi Doldu",
        KampanyaDurumu.Pasif => "Pasif",
        _ => durum.ToString()
    };

    public void Kaydet(Kampanya bilgiler, IEnumerable<int> urunIdleri)
    {
        // Doğrulama: Kampanya adı boş olamaz.
        string ad = bilgiler.Ad.Trim();
        if (ad.Length is 0 or > 100)
            throw new IslemUyarisi("Kampanya adı boş olamaz ve en fazla 100 karakter olabilir.");

        // Doğrulama: Bitiş tarihi başlangıç tarihinden önce olamaz.
        if (bilgiler.BitisTarihi.Date < bilgiler.BaslangicTarihi.Date)
            throw new IslemUyarisi("Bitiş tarihi başlangıç tarihinden önce olamaz.");

        // Doğrulama: İndirim oranı pozitif ve en fazla %90 olmalıdır.
        if (bilgiler.IndirimOrani is <= 0 or > 90)
            throw new IslemUyarisi("Kampanya indirim oranı %0'dan büyük ve en fazla %90 olmalıdır.");

        var seciliIdler = urunIdleri.Distinct().ToList();
        if (seciliIdler.Count == 0)
            throw new IslemUyarisi("Kampanya için en az bir ürün seçin.");

        Kampanya kampanya;
        if (bilgiler.Id == 0)
        {
            kampanya = new Kampanya();
            db.Kampanyalar.Add(kampanya);
        }
        else
        {
            kampanya = db.Kampanyalar.Include(k => k.KampanyaUrunler)
                .SingleOrDefault(k => k.Id == bilgiler.Id)
                ?? throw new IslemUyarisi("Kampanya bulunamadı.");
            // Önceki ürün bağlantılarını temizleyip yenilerini ekliyoruz.
            db.KampanyaUrunler.RemoveRange(kampanya.KampanyaUrunler);
            kampanya.KampanyaUrunler.Clear();
        }

        kampanya.Ad = ad;
        kampanya.BaslangicTarihi = bilgiler.BaslangicTarihi.Date;
        kampanya.BitisTarihi = bilgiler.BitisTarihi.Date;
        kampanya.IndirimOrani = bilgiler.IndirimOrani;
        kampanya.Aktif = bilgiler.Aktif;

        foreach (int urunId in seciliIdler)
            kampanya.KampanyaUrunler.Add(new KampanyaUrun { Kampanya = kampanya, UrunId = urunId });

        db.SaveChanges();
    }

    public void Sil(int kampanyaId)
    {
        var kampanya = db.Kampanyalar.Find(kampanyaId)
            ?? throw new IslemUyarisi("Silinecek kampanya bulunamadı.");
        db.Kampanyalar.Remove(kampanya);
        db.SaveChanges();
    }
}
