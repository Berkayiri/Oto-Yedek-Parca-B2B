using Microsoft.EntityFrameworkCore;
using System.Data;

namespace OtoParcaB2B;

/// <summary>Sipariş kaydetme, durum değiştirme, iptal ve iade işlemleri.</summary>
public class SiparisServisi(AppDbContext db)
{
    private const decimal EnYuksekTutar = 9999999999999999.99m;

    /// <summary>
    /// KDV hariç satır tutarı. Önce indirimli birim fiyat kuruşa yuvarlanır, sonra adetle çarpılır.
    /// Sepet ekranı da bu metodu kullandığı için ekrandaki ve kaydedilen tutar her zaman aynıdır.
    /// </summary>
    public static decimal SatirTutari(decimal netBirimFiyat, int adet) => Yuvarla(Yuvarla(netBirimFiyat) * adet);

    public static decimal KdvHesapla(decimal netTutar, decimal kdvOrani) => Yuvarla(netTutar * kdvOrani / 100m);

    private static decimal Yuvarla(decimal tutar) => Math.Round(tutar, 2, MidpointRounding.AwayFromZero);

    public Siparis Kaydet(int bayiId, IReadOnlyDictionary<int, int> sepet, string? siparisNo = null,
        DateTime? siparisTarihi = null, string notlar = "")
    {
        if (!Oturum.SiparisGirebilir)
            throw new IslemUyarisi("Sipariş girme yetkiniz yok.");
        if (sepet.Count == 0 || sepet.Values.Any(adet => adet <= 0))
            throw new IslemUyarisi("Sepete adedi sıfırdan büyük en az bir ürün ekleyin.");
        if (notlar.Trim().Length > 300)
            throw new IslemUyarisi("Sipariş notu en fazla 300 karakter olabilir.");

        // Aynı bayiye aynı anda iki sipariş girilip limitin aşılmaması için kontrol ve kayıt tek işlemde yapılır.
        using var islem = db.Database.IsRelational() && db.Database.CurrentTransaction == null
            ? db.Database.BeginTransaction(IsolationLevel.Serializable)
            : null;

        var bayi = db.Bayiler.Include(b => b.IskontoGrubu)
            .SingleOrDefault(b => b.Id == bayiId && b.Aktif)
            ?? throw new IslemUyarisi("Sipariş için aktif bir bayi seçin.");

        var urunIdleri = sepet.Keys.ToArray();
        var urunler = db.Urunler.Where(u => urunIdleri.Contains(u.Id)).ToDictionary(u => u.Id);
        if (urunler.Count != sepet.Count)
            throw new IslemUyarisi("Sepetteki bir ürün artık bulunamıyor. Sepeti güncelleyin.");

        var tarih = siparisTarihi ?? DateTime.Now;
        var aktifKampanyalar = new FiyatHesaplamaServisi(db).AktifKampanyalariGetir(tarih);

        var siparis = new Siparis
        {
            BayiId = bayiId,
            Tarih = tarih,
            Durum = SiparisDurumu.Alindi,
            Notlar = notlar.Trim(),
            Kaydeden = Oturum.KullaniciAdi,
            SiparisNo = siparisNo ?? YeniSiparisNo(tarih)
        };

        foreach (var (urunId, adet) in sepet)
        {
            var urun = urunler[urunId];
            if (adet > urun.Stok)
                throw new IslemUyarisi($"{urun.UrunKodu} için stok yetersiz. Kullanılabilir adet {urun.Stok}.");

            // Bayi iskontosu + aktif kampanya indirimi
            var fiyat = FiyatHesaplamaServisi.Hesapla(bayi, urun, aktifKampanyalar);
            decimal netTutar = SatirTutari(fiyat.NetFiyat, adet);

            siparis.Kalemler.Add(new SiparisKalemi
            {
                Urun = urun,
                Adet = adet,
                BirimFiyat = urun.Fiyat,
                IskontoOrani = fiyat.ToplamIndirimOrani,
                NetTutar = netTutar,
                KdvOrani = urun.KdvOrani,
                KdvTutari = KdvHesapla(netTutar, urun.KdvOrani)
            });
        }

        siparis.AraToplam = siparis.Kalemler.Sum(k => k.NetTutar);
        siparis.KdvTutari = siparis.Kalemler.Sum(k => k.KdvTutari);
        siparis.ToplamTutar = siparis.AraToplam + siparis.KdvTutari;
        if (siparis.ToplamTutar > EnYuksekTutar)
            throw new IslemUyarisi("Sipariş toplamı kaydedilebilecek tutarı aşıyor.");

        // Otomatik risk limiti kontrolü. Limit aşılırsa sipariş kaydedilmez.
        new RiskServisi(db).SiparisiKontrolEt(bayi, siparis.ToplamTutar);

        db.Siparisler.Add(siparis);
        var stokServisi = new StokServisi(db);
        foreach (var kalem in siparis.Kalemler)
            stokServisi.HareketEkle(kalem.Urun, -kalem.Adet, "Sipariş çıkışı", siparis, tarih);

        new CariServisi(db).SiparisHareketiEkle(siparis, CariHareketTipi.Borc, tarih);
        IslemGecmisi.Ekle(db, "Sipariş", $"{siparis.SiparisNo} kaydedildi. {bayi.Unvan}, {siparis.ToplamTutar:N2} ₺");
        db.SaveChanges();
        islem?.Commit();
        return siparis;
    }

    /// <summary>Sıralı numara üretir. Örnek: SP-2026-000123</summary>
    private string YeniSiparisNo(DateTime tarih)
    {
        string onEk = $"SP-{tarih:yyyy}-";
        string? sonNo = db.Siparisler.Where(s => s.SiparisNo.StartsWith(onEk))
            .OrderByDescending(s => s.SiparisNo).Select(s => s.SiparisNo).FirstOrDefault();
        int sira = sonNo != null && int.TryParse(sonNo[onEk.Length..], out int son) ? son + 1 : 1;
        return $"{onEk}{sira:000000}";
    }

    /// <summary>Bir siparişin şu anki durumundan geçebileceği durumlar.</summary>
    public static SiparisDurumu[] SonrakiDurumlar(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => [SiparisDurumu.Hazirlaniyor, SiparisDurumu.Kargoda, SiparisDurumu.TeslimEdildi, SiparisDurumu.Iptal],
        SiparisDurumu.Hazirlaniyor => [SiparisDurumu.Kargoda, SiparisDurumu.TeslimEdildi, SiparisDurumu.Iptal],
        SiparisDurumu.Kargoda => [SiparisDurumu.TeslimEdildi, SiparisDurumu.Iptal],
        _ => []
    };

    public void DurumDegistir(int siparisId, SiparisDurumu yeniDurum)
    {
        if (!Enum.IsDefined(yeniDurum))
            throw new IslemUyarisi("Geçerli bir sipariş durumu seçin.");

        var siparis = db.Siparisler.Include(s => s.Kalemler).ThenInclude(k => k.Urun)
            .SingleOrDefault(s => s.Id == siparisId) ?? throw new IslemUyarisi("Sipariş bulunamadı.");
        if (siparis.Durum == yeniDurum)
            return;
        if (siparis.Durum == SiparisDurumu.Iptal)
            throw new IslemUyarisi("İptal edilen sipariş yeniden açılamaz.");
        if (siparis.Durum == SiparisDurumu.TeslimEdildi)
            throw new IslemUyarisi("Teslim edilen siparişin durumu değiştirilemez. Geri gelen ürünler için iade girin.");
        if (!SonrakiDurumlar(siparis.Durum).Contains(yeniDurum))
            throw new IslemUyarisi("Sipariş önceki bir duruma alınamaz.");

        if (yeniDurum == SiparisDurumu.Iptal)
        {
            if (siparis.Kalemler.Any(k => k.Urun.Stok > int.MaxValue - k.Adet))
                throw new IslemUyarisi("Stok sınırı aşıldığı için sipariş iptal edilemedi.");
            var stokServisi = new StokServisi(db);
            var tarih = DateTime.Now;
            foreach (var kalem in siparis.Kalemler)
                stokServisi.HareketEkle(kalem.Urun, kalem.Adet, "Sipariş iptal iadesi", siparis, tarih);
            new CariServisi(db).SiparisHareketiEkle(siparis, CariHareketTipi.Alacak, tarih);
        }

        siparis.Durum = yeniDurum;
        IslemGecmisi.Ekle(db, "Sipariş", $"{siparis.SiparisNo} durumu: {DurumAdi(yeniDurum)}");
        db.SaveChanges();
    }

    public void KargoKaydet(int siparisId, string firma, string takipNo)
    {
        var siparis = db.Siparisler.Find(siparisId) ?? throw new IslemUyarisi("Sipariş bulunamadı.");
        if (firma.Trim().Length > 50 || takipNo.Trim().Length > 50)
            throw new IslemUyarisi("Kargo firması ve takip numarası en fazla 50 karakter olabilir.");
        siparis.KargoFirmasi = firma.Trim();
        siparis.KargoTakipNo = takipNo.Trim();
        db.SaveChanges();
    }

    /// <summary>
    /// Teslim edilmiş siparişten geri gelen ürünleri işler: stoğa ekler ve bayinin borcundan düşer.
    /// </summary>
    public decimal IadeAl(int siparisId, IReadOnlyDictionary<int, int> kalemAdetleri)
    {
        var iadeler = kalemAdetleri.Where(x => x.Value != 0).ToList();
        if (iadeler.Count == 0 || iadeler.Any(x => x.Value < 0))
            throw new IslemUyarisi("İade edilecek en az bir ürün adedi girin.");

        var siparis = db.Siparisler.Include(s => s.Kalemler).ThenInclude(k => k.Urun)
            .SingleOrDefault(s => s.Id == siparisId) ?? throw new IslemUyarisi("Sipariş bulunamadı.");
        if (siparis.Durum != SiparisDurumu.TeslimEdildi)
            throw new IslemUyarisi("İade yalnızca teslim edilmiş siparişten alınır.");

        decimal toplam = 0;
        var stokServisi = new StokServisi(db);
        foreach (var (kalemId, adet) in iadeler)
        {
            var kalem = siparis.Kalemler.SingleOrDefault(k => k.Id == kalemId)
                ?? throw new IslemUyarisi("İade edilen ürün bu siparişte yok.");
            if (adet > kalem.Adet - kalem.IadeAdedi)
                throw new IslemUyarisi($"{kalem.Urun.UrunKodu} için en fazla {kalem.Adet - kalem.IadeAdedi} adet iade alınabilir.");

            // Önceki iadelerle birlikte hesaplanır, böylece parça parça iadede kuruş farkı kalmaz.
            decimal once = IadeTutari(kalem, kalem.IadeAdedi);
            kalem.IadeAdedi += adet;
            toplam += IadeTutari(kalem, kalem.IadeAdedi) - once;
            stokServisi.HareketEkle(kalem.Urun, adet, $"İade: {siparis.SiparisNo}", siparis);
        }

        new CariServisi(db).IadeHareketiEkle(siparis, toplam);
        IslemGecmisi.Ekle(db, "İade", $"{siparis.SiparisNo} için {toplam:N2} ₺ tutarında iade alındı.");
        db.SaveChanges();
        return toplam;
    }

    /// <summary>Kalemden toplam kaç liralık (KDV dahil) ürün iade edildiğini hesaplar.</summary>
    public static decimal IadeTutari(SiparisKalemi kalem, int iadeAdedi) =>
        Yuvarla((kalem.NetTutar + kalem.KdvTutari) * iadeAdedi / kalem.Adet);

    public static string DurumAdi(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => "Alındı",
        SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
        SiparisDurumu.Kargoda => "Kargoda",
        SiparisDurumu.TeslimEdildi => "Teslim Edildi",
        SiparisDurumu.Iptal => "İptal",
        _ => durum.ToString()
    };
}
