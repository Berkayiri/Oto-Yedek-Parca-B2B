using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Veritabanındaki kayıtlardan yazdırılacak belgeleri hazırlar.</summary>
public static class BelgeHazirlayici
{
    public static Belge SiparisFisi(AppDbContext db, int siparisId)
    {
        var s = db.Siparisler.AsNoTracking().Include(x => x.Bayi)
            .Include(x => x.Kalemler).ThenInclude(k => k.Urun)
            .SingleOrDefault(x => x.Id == siparisId) ?? throw new IslemUyarisi("Sipariş bulunamadı.");

        var belge = new Belge
        {
            Baslik = "Sipariş Fişi", Firma = new FirmaServisi(db).Getir(),
            Dipnot = (s.Notlar.Length > 0 ? $"Not: {s.Notlar}\n" : "") + "Bu belge bilgi amaçlıdır, fatura yerine geçmez."
        };
        BayiBilgisiEkle(belge, s.Bayi);
        belge.SagBilgi.AddRange([s.SiparisNo, $"Tarih: {s.Tarih:dd.MM.yyyy HH:mm}", $"Durum: {SiparisServisi.DurumAdi(s.Durum)}",
            s.KargoTakipNo.Length > 0 ? $"Kargo: {s.KargoFirmasi} {s.KargoTakipNo}" : ""]);
        belge.Sutunlar.AddRange([new("Parça kodu", 15), new("Ürün", 33), new("Adet", 7, true), new("Liste fiyatı", 13, true),
            new("İsk. %", 8, true), new("KDV %", 8, true), new("Net tutar", 14, true)]);
        foreach (var k in s.Kalemler)
            belge.Satirlar.Add([k.Urun.UrunKodu, k.Urun.Ad, k.Adet.ToString("N0"), k.BirimFiyat.ToString("N2"),
                k.IskontoOrani.ToString("0.##"), k.KdvOrani.ToString("0.##"), k.NetTutar.ToString("N2")]);
        belge.Toplamlar.AddRange([("Ara toplam", Arayuz.ParaYaz(s.AraToplam), false), ("KDV", Arayuz.ParaYaz(s.KdvTutari), false),
            ("Genel toplam", Arayuz.ParaYaz(s.ToplamTutar), true)]);
        return belge;
    }

    /// <summary>İki tarih arasındaki cari hareketleri, önceki dönemden devreden bakiyeyle birlikte listeler.</summary>
    public static Belge CariEkstre(AppDbContext db, int bayiId, DateTime baslangic, DateTime bitis)
    {
        var bayi = db.Bayiler.AsNoTracking().SingleOrDefault(b => b.Id == bayiId) ?? throw new IslemUyarisi("Bayi bulunamadı.");
        var ekstre = new CariServisi(db).EkstreGetir(bayiId, baslangic, bitis);

        var belge = new Belge
        {
            Baslik = "Cari Hesap Ekstresi", Firma = new FirmaServisi(db).Getir(),
            Dipnot = "Bakiye artı ise bayinin borcunu, eksi ise alacağını gösterir."
        };
        BayiBilgisiEkle(belge, bayi);
        belge.SagBilgi.AddRange([$"Dönem: {baslangic:dd.MM.yyyy} - {bitis:dd.MM.yyyy}", $"Risk limiti: {Arayuz.ParaYaz(bayi.RiskLimiti)}"]);
        belge.Sutunlar.AddRange([new("Tarih", 13), new("Açıklama", 41), new("Borç", 15, true), new("Alacak", 15, true), new("Bakiye", 16, true)]);
        belge.Satirlar.Add(["", "Devreden bakiye", "", "", ekstre.Devir.ToString("N2")]);
        foreach (var h in ekstre.Satirlar)
            belge.Satirlar.Add([h.Tarih.ToString("dd.MM.yyyy"), h.Aciklama, h.Borc == 0 ? "" : h.Borc.ToString("N2"),
                h.Alacak == 0 ? "" : h.Alacak.ToString("N2"), h.Bakiye.ToString("N2")]);
        belge.Toplamlar.AddRange([("Toplam borç", Arayuz.ParaYaz(ekstre.Satirlar.Sum(h => h.Borc)), false),
            ("Toplam alacak", Arayuz.ParaYaz(ekstre.Satirlar.Sum(h => h.Alacak)), false),
            ("Dönem sonu bakiye", Arayuz.ParaYaz(ekstre.SonBakiye), true)]);
        return belge;
    }

    private static void BayiBilgisiEkle(Belge belge, Bayi bayi) => belge.SolBilgi.AddRange([
        $"{bayi.BayiKodu} · {bayi.Unvan}", bayi.YetkiliKisi, bayi.Adres, string.Join("  ·  ",
            new[] { bayi.Sehir, bayi.Telefon }.Where(m => m.Length > 0)),
        bayi.VergiNo.Length > 0 ? $"{bayi.VergiDairesi} V.D. {bayi.VergiNo}" : ""]);
}
