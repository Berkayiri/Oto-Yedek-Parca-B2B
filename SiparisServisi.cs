using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public class SiparisServisi(AppDbContext db)
{
    private const decimal EnYuksekTutar = 9999999999999999.99m;

    public static decimal NetTutarHesapla(decimal birimFiyat, int adet, decimal iskontoOrani) =>
        Math.Round(birimFiyat * (1m - iskontoOrani / 100m) * adet, 2, MidpointRounding.AwayFromZero);

    public Siparis Kaydet(int bayiId, IReadOnlyDictionary<int, int> sepet, string? siparisNo = null, DateTime? siparisTarihi = null)
    {
        if (sepet.Count == 0 || sepet.Values.Any(adet => adet <= 0))
            throw new IslemUyarisi("Sepete adedi sıfırdan büyük en az bir ürün ekleyin.");

        // Bayi iskonto grubunu da dahil ederek yüklüyoruz.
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
            SiparisNo = siparisNo ?? $"SP-{tarih:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}"
        };

        foreach (var (urunId, adet) in sepet)
        {
            var urun = urunler[urunId];
            if (adet > urun.Stok)
                throw new IslemUyarisi($"{urun.UrunKodu} için stok yetersiz. Kullanılabilir adet {urun.Stok}.");

            // FiyatHesaplamaServisi ile o anki bayi iskonto grubu + aktif kampanya indirimini hesaplıyoruz.
            var fiyat = FiyatHesaplamaServisi.Hesapla(bayi, urun, aktifKampanyalar);
            decimal netTutar = fiyat.KampanyaVar
                ? Math.Round(fiyat.NetFiyat * adet, 2, MidpointRounding.AwayFromZero)
                : NetTutarHesapla(urun.Fiyat, adet, fiyat.BayiIskontoOrani);

            siparis.Kalemler.Add(new SiparisKalemi
            {
                Urun = urun,
                Adet = adet,
                BirimFiyat = urun.Fiyat,
                IskontoOrani = fiyat.ToplamIndirimOrani,
                NetTutar = netTutar
            });
        }

        siparis.ToplamTutar = siparis.Kalemler.Sum(k => k.NetTutar);
        if (siparis.ToplamTutar > EnYuksekTutar)
            throw new IslemUyarisi("Sipariş toplamı kaydedilebilecek tutarı aşıyor.");

        db.Siparisler.Add(siparis);
        var stokServisi = new StokServisi(db);
        foreach (var kalem in siparis.Kalemler)
            stokServisi.HareketEkle(kalem.Urun, -kalem.Adet, "Sipariş çıkışı", siparis, tarih);

        new CariServisi(db).SiparisHareketiEkle(siparis, CariHareketTipi.Borc, tarih);
        db.SaveChanges();
        return siparis;
    }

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
        db.SaveChanges();
    }
}
