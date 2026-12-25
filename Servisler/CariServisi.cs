using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class CariServisi(AppDbContext db)
{
    public decimal BakiyeHesapla(int bayiId) => db.CariHareketler.AsNoTracking()
        .Where(h => h.BayiId == bayiId)
        .Sum(h => h.Tip == CariHareketTipi.Borc ? h.Tutar : -h.Tutar);

    /// <summary>Bütün bayilerin bakiyesini tek sorguyla getirir (bayi Id -> bakiye).</summary>
    public Dictionary<int, decimal> TumBakiyeler() => db.CariHareketler.AsNoTracking().GroupBy(h => h.BayiId)
        .Select(g => new { g.Key, Bakiye = g.Sum(h => h.Tip == CariHareketTipi.Borc ? h.Tutar : -h.Tutar) })
        .ToDictionary(x => x.Key, x => x.Bakiye);

    /// <summary>İki tarih arasındaki hareketleri her satırda yürüyen bakiyeyle birlikte getirir.</summary>
    public CariEkstre EkstreGetir(int bayiId, DateTime baslangic, DateTime bitis)
    {
        if (bitis.Date < baslangic.Date)
            throw new IslemUyarisi("Bitiş tarihi başlangıçtan önce olamaz.");
        DateTime ilk = baslangic.Date, son = bitis.Date.AddDays(1);

        decimal devir = db.CariHareketler.AsNoTracking()
            .Where(h => h.BayiId == bayiId && h.Tarih < ilk)
            .Sum(h => h.Tip == CariHareketTipi.Borc ? h.Tutar : -h.Tutar);
        var hareketler = db.CariHareketler.AsNoTracking().Include(h => h.Siparis)
            .Where(h => h.BayiId == bayiId && h.Tarih >= ilk && h.Tarih < son)
            .OrderBy(h => h.Tarih).ThenBy(h => h.Id).ToList();

        decimal bakiye = devir;
        var satirlar = new List<EkstreSatiri>();
        foreach (var h in hareketler)
        {
            decimal borc = h.Tip == CariHareketTipi.Borc ? h.Tutar : 0;
            decimal alacak = h.Tip == CariHareketTipi.Alacak ? h.Tutar : 0;
            bakiye += borc - alacak;
            string aciklama = h.Siparis == null ? h.Aciklama : $"{h.Aciklama} ({h.Siparis.SiparisNo})";
            satirlar.Add(new EkstreSatiri(h.Tarih, aciklama, OdemeAdi(h.OdemeTuru), borc, alacak, bakiye));
        }
        return new CariEkstre(devir, satirlar, bakiye);
    }

    public void OdemeKaydet(int bayiId, decimal tutar, OdemeTuru odemeTuru, string aciklama, DateTime? tarih = null)
    {
        aciklama = aciklama.Trim();
        if (tutar is <= 0 or > 9999999999999999.99m || decimal.Round(tutar, 2) != tutar)
            throw new IslemUyarisi("İki ondalık basamağa kadar geçerli bir ödeme tutarı girin.");
        if (!Enum.IsDefined(odemeTuru))
            throw new IslemUyarisi("Geçerli bir ödeme türü seçin.");
        if (aciklama.Length is 0 or > 200)
            throw new IslemUyarisi("En fazla 200 karakterlik bir ödeme açıklaması girin.");
        if (!Oturum.TahsilatGirebilir)
            throw new IslemUyarisi("Tahsilat girme yetkiniz yok.");
        var bayi = db.Bayiler.Find(bayiId) ?? throw new IslemUyarisi("Bayi bulunamadı.");

        db.CariHareketler.Add(new CariHareket
        {
            BayiId = bayiId, Tutar = tutar, Tip = CariHareketTipi.Alacak, Tarih = tarih ?? DateTime.Now,
            OdemeTuru = odemeTuru, Aciklama = aciklama
        });
        IslemGecmisi.Ekle(db, "Tahsilat", $"{bayi.Unvan}: {tutar:N2} ₺ ({OdemeAdi(odemeTuru)})");
        db.SaveChanges();
    }

    public static string OdemeAdi(OdemeTuru? tur) => tur switch
    {
        OdemeTuru.Nakit => "Nakit",
        OdemeTuru.Havale => "Havale",
        OdemeTuru.KrediKarti => "Kredi kartı",
        OdemeTuru.Cek => "Çek",
        _ => ""
    };

    // Bir siparişten birden fazla iade alınabildiği için sipariş numarası açıklamaya yazılır.
    internal void IadeHareketiEkle(Siparis siparis, decimal tutar) => db.CariHareketler.Add(new CariHareket
    {
        BayiId = siparis.BayiId, Tarih = DateTime.Now, Tip = CariHareketTipi.Alacak,
        Tutar = tutar, Aciklama = $"Ürün iadesi: {siparis.SiparisNo}"
    });

    internal void SiparisHareketiEkle(Siparis siparis, CariHareketTipi tip, DateTime tarih)
    {
        db.CariHareketler.Add(new CariHareket
        {
            Siparis = siparis, BayiId = siparis.BayiId, Tarih = tarih, Tip = tip,
            Tutar = siparis.ToplamTutar,
            Aciklama = tip == CariHareketTipi.Borc ? "Sipariş borcu" : "Sipariş iptal iadesi"
        });
    }
}

public sealed record EkstreSatiri(DateTime Tarih, string Aciklama, string OdemeTuru, decimal Borc, decimal Alacak, decimal Bakiye);
public sealed record CariEkstre(decimal Devir, List<EkstreSatiri> Satirlar, decimal SonBakiye);
