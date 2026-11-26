using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class CariServisi(AppDbContext db)
{
    public decimal BakiyeHesapla(int bayiId) => db.CariHareketler.AsNoTracking()
        .Where(h => h.BayiId == bayiId)
        .Sum(h => h.Tip == CariHareketTipi.Borc ? h.Tutar : -h.Tutar);

    public void OdemeKaydet(int bayiId, decimal tutar, OdemeTuru odemeTuru, string aciklama)
    {
        aciklama = aciklama.Trim();
        if (tutar is <= 0 or > 9999999999999999.99m || decimal.Round(tutar, 2) != tutar)
            throw new IslemUyarisi("İki ondalık basamağa kadar geçerli bir ödeme tutarı girin.");
        if (!Enum.IsDefined(odemeTuru))
            throw new IslemUyarisi("Geçerli bir ödeme türü seçin.");
        if (aciklama.Length is 0 or > 200)
            throw new IslemUyarisi("En fazla 200 karakterlik bir ödeme açıklaması girin.");
        if (!db.Bayiler.Any(b => b.Id == bayiId))
            throw new IslemUyarisi("Bayi bulunamadı.");

        db.CariHareketler.Add(new CariHareket
        {
            BayiId = bayiId, Tutar = tutar, Tip = CariHareketTipi.Alacak, Tarih = DateTime.Now,
            OdemeTuru = odemeTuru, Aciklama = aciklama
        });
        db.SaveChanges();
    }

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
