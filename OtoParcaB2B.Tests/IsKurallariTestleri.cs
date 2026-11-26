using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B.Tests;

public class IsKurallariTestleri
{
    [Fact]
    public void IskontoluSatirTutariKurusHassasiyetindeYuvarlanir()
    {
        Assert.Equal(255m, SiparisServisi.NetTutarHesapla(100m, 3, 15m));
        Assert.Equal(0.01m, SiparisServisi.NetTutarHesapla(0.01m, 1, 50m));
    }

    [Fact]
    public void SiparisStoguDusururVeStokCikisiIleBorcYazar()
    {
        using var db = VeritabaniOlustur();
        var siparis = new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 3 });
        db.ChangeTracker.Clear();

        Assert.Equal(7, db.Urunler.Find(1)!.Stok);
        Assert.Equal(270m, db.Siparisler.Single().ToplamTutar);
        var cikis = Assert.Single(db.StokHareketleri);
        Assert.Equal(siparis.Id, cikis.SiparisId);
        Assert.Equal(StokHareketTipi.Cikis, cikis.HareketTipi);
        Assert.Equal(3, cikis.Miktar);
        var borc = Assert.Single(db.CariHareketler);
        Assert.Equal(siparis.Id, borc.SiparisId);
        Assert.Equal(CariHareketTipi.Borc, borc.Tip);
        Assert.Equal(270m, borc.Tutar);
        Assert.Null(borc.OdemeTuru);
    }

    [Fact]
    public void YetersizStokSepetinTamaminiEngeller()
    {
        using var db = VeritabaniOlustur();
        var servis = new SiparisServisi(db);
        Assert.Throws<IslemUyarisi>(() => servis.Kaydet(1, new Dictionary<int, int> { [1] = 2, [2] = 6 }));
        db.ChangeTracker.Clear();

        Assert.Equal(10, db.Urunler.Find(1)!.Stok);
        Assert.Equal(5, db.Urunler.Find(2)!.Stok);
        Assert.Empty(db.Siparisler);
        Assert.Empty(db.SiparisKalemleri);
        Assert.Empty(db.StokHareketleri);
        Assert.Empty(db.CariHareketler);
    }

    [Fact]
    public void SiparisKalemiSonradanDegisenFiyatVeIskontodanEtkilenmez()
    {
        using var db = VeritabaniOlustur();
        new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 2 });
        db.Urunler.Find(1)!.Fiyat = 200m;
        db.Bayiler.Find(1)!.IskontoOrani = 40m;
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var kalem = Assert.Single(db.SiparisKalemleri);
        Assert.Equal(100m, kalem.BirimFiyat);
        Assert.Equal(10m, kalem.IskontoOrani);
        Assert.Equal(180m, kalem.NetTutar);
    }

    [Fact]
    public void IptalStoguVeCariyiBirKezGeriAlir()
    {
        using var db = VeritabaniOlustur();
        var servis = new SiparisServisi(db);
        var siparis = servis.Kaydet(1, new Dictionary<int, int> { [1] = 3 });

        db.ChangeTracker.Clear();
        servis.DurumDegistir(siparis.Id, SiparisDurumu.Iptal);
        servis.DurumDegistir(siparis.Id, SiparisDurumu.Iptal);
        Assert.Throws<IslemUyarisi>(() => servis.DurumDegistir(siparis.Id, SiparisDurumu.Alindi));
        db.ChangeTracker.Clear();

        Assert.Equal(SiparisDurumu.Iptal, db.Siparisler.Single().Durum);
        Assert.Equal(10, db.Urunler.Find(1)!.Stok);
        var iade = Assert.Single(db.StokHareketleri, h => h.HareketTipi == StokHareketTipi.Giris);
        Assert.Equal(3, iade.Miktar);
        Assert.Equal(siparis.Id, iade.SiparisId);
        var alacak = Assert.Single(db.CariHareketler, h => h.Tip == CariHareketTipi.Alacak);
        Assert.Equal(270m, alacak.Tutar);
        Assert.Equal(siparis.Id, alacak.SiparisId);
        Assert.Equal(0m, new CariServisi(db).BakiyeHesapla(1));
    }

    [Fact]
    public void CariBakiyeBorclardanAlacaklariCikarir()
    {
        using var db = VeritabaniOlustur();
        Assert.Equal(0m, new CariServisi(db).BakiyeHesapla(1));
        new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 3 });

        var cari = new CariServisi(db);
        cari.OdemeKaydet(1, 50m, OdemeTuru.Havale, "İlk ödeme");
        cari.OdemeKaydet(1, 19.50m, OdemeTuru.Nakit, "İkinci ödeme");
        db.ChangeTracker.Clear();

        Assert.Equal(200.50m, cari.BakiyeHesapla(1));
        var odeme = Assert.Single(db.CariHareketler, h => h.OdemeTuru == OdemeTuru.Havale);
        Assert.Null(odeme.SiparisId);
        Assert.Equal(CariHareketTipi.Alacak, odeme.Tip);
    }

    [Fact]
    public void BayiKoduBoslukVeHarfBuyukluguDegisseDeTekrarlanamaz()
    {
        using var db = VeritabaniOlustur();
        var servis = new BayiServisi(db);
        Assert.True(servis.KodKullaniliyor("  bayi-1  "));
        Assert.False(servis.KodKullaniliyor(" bayi-1 ", bayiId: 1));
        Assert.Throws<IslemUyarisi>(() => servis.Kaydet(new Bayi { BayiKodu = "bayi-1", Unvan = "İkinci bayi" }));
        Assert.Single(db.Bayiler);
    }

    [Fact]
    public void PasifBayiyeSiparisAcilamaz()
    {
        using var db = VeritabaniOlustur();
        new BayiServisi(db).PasifeAl(1);
        Assert.Throws<IslemUyarisi>(() => new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 1 }));
        Assert.Empty(db.Siparisler);
    }

    [Fact]
    public void MalKabulStoguArtirirVeSiparissizGirisYazar()
    {
        using var db = VeritabaniOlustur();
        var stok = new StokServisi(db);
        Assert.Throws<IslemUyarisi>(() => stok.MalKabul(1, 0, "Geçersiz"));
        stok.MalKabul(1, 12, "Tedarikçi teslimatı");
        db.ChangeTracker.Clear();

        Assert.Equal(22, db.Urunler.Find(1)!.Stok);
        var giris = Assert.Single(db.StokHareketleri);
        Assert.Equal(StokHareketTipi.Giris, giris.HareketTipi);
        Assert.Equal(12, giris.Miktar);
        Assert.Null(giris.SiparisId);
    }

    [Fact]
    public void SeederIkinciCalistirmadaVeriVeStokCogaltmaz()
    {
        using var db = BosVeritabaniOlustur();
        Seeder.Seed(db);
        db.ChangeTracker.Clear();
        Seeder.Seed(db);
        db.ChangeTracker.Clear();

        Assert.Equal(8, db.Bayiler.Count());
        Assert.Equal(3, db.Siparisler.Count());
        Assert.Equal(5, db.StokHareketleri.Count());
        Assert.Equal(5, db.CariHareketler.Count());
        Assert.Equal(50, db.Urunler.Single(u => u.UrunKodu == "BSH-1457").Stok);
    }

    private static AppDbContext VeritabaniOlustur()
    {
        var db = BosVeritabaniOlustur();
        var marka = new Marka { Id = 1, Ad = "Test marka" };
        db.Bayiler.Add(new Bayi { Id = 1, BayiKodu = "BAYI-1", Unvan = "Test bayi", IskontoOrani = 10m });
        db.Urunler.AddRange(
            new Urun { Id = 1, UrunKodu = "U-1", Ad = "Filtre", Fiyat = 100m, Stok = 10, Marka = marka },
            new Urun { Id = 2, UrunKodu = "U-2", Ad = "Buji", Fiyat = 50m, Stok = 5, Marka = marka });
        db.SaveChanges();
        db.ChangeTracker.Clear();
        return db;
    }

    private static AppDbContext BosVeritabaniOlustur()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new AppDbContext(options);
    }
}
