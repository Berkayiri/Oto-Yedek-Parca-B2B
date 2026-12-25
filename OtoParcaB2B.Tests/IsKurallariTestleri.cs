using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B.Tests;

public class IsKurallariTestleri
{
    [Fact]
    public void IskontoluSatirTutariKurusHassasiyetindeYuvarlanir()
    {
        Assert.Equal(255m, SiparisServisi.SatirTutari(85m, 3));
        // 10,05 TL ürün, %5 iskonto: birim 9,55 TL'ye yuvarlanır, 100 adet 955,00 TL eder
        Assert.Equal(955m, SiparisServisi.SatirTutari(10.05m * 0.95m, 100));
        Assert.Equal(1.91m, SiparisServisi.KdvHesapla(9.55m, 20m));
    }

    [Fact]
    public void SiparisStoguDusururVeStokCikisiIleBorcYazar()
    {
        using var db = TestVeritabani.Olustur();
        var siparis = new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 3 });
        db.ChangeTracker.Clear();

        Assert.Equal(7, db.Urunler.Find(1)!.Stok);
        var kayit = db.Siparisler.Single();
        Assert.Equal(270m, kayit.AraToplam);
        Assert.Equal(54m, kayit.KdvTutari);
        Assert.Equal(324m, kayit.ToplamTutar);
        var cikis = Assert.Single(db.StokHareketleri);
        Assert.Equal(siparis.Id, cikis.SiparisId);
        Assert.Equal(StokHareketTipi.Cikis, cikis.HareketTipi);
        Assert.Equal(3, cikis.Miktar);
        var borc = Assert.Single(db.CariHareketler);
        Assert.Equal(siparis.Id, borc.SiparisId);
        Assert.Equal(CariHareketTipi.Borc, borc.Tip);
        Assert.Equal(324m, borc.Tutar);
        Assert.Null(borc.OdemeTuru);
    }

    [Fact]
    public void YetersizStokSepetinTamaminiEngeller()
    {
        using var db = TestVeritabani.Olustur();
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
        using var db = TestVeritabani.Olustur();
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
        using var db = TestVeritabani.Olustur();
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
        Assert.Equal(324m, alacak.Tutar);
        Assert.Equal(siparis.Id, alacak.SiparisId);
        Assert.Equal(0m, new CariServisi(db).BakiyeHesapla(1));
    }

    [Fact]
    public void CariBakiyeBorclardanAlacaklariCikarir()
    {
        using var db = TestVeritabani.Olustur();
        Assert.Equal(0m, new CariServisi(db).BakiyeHesapla(1));
        new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 3 });

        var cari = new CariServisi(db);
        cari.OdemeKaydet(1, 50m, OdemeTuru.Havale, "İlk ödeme");
        cari.OdemeKaydet(1, 19.50m, OdemeTuru.Nakit, "İkinci ödeme");
        db.ChangeTracker.Clear();

        Assert.Equal(254.50m, cari.BakiyeHesapla(1));
        var odeme = Assert.Single(db.CariHareketler, h => h.OdemeTuru == OdemeTuru.Havale);
        Assert.Null(odeme.SiparisId);
        Assert.Equal(CariHareketTipi.Alacak, odeme.Tip);
    }

    [Fact]
    public void BayiKoduBoslukVeHarfBuyukluguDegisseDeTekrarlanamaz()
    {
        using var db = TestVeritabani.Olustur();
        var servis = new BayiServisi(db);
        Assert.True(servis.KodKullaniliyor("  bayi-1  "));
        Assert.False(servis.KodKullaniliyor(" bayi-1 ", bayiId: 1));
        Assert.Throws<IslemUyarisi>(() => servis.Kaydet(new Bayi { BayiKodu = "bayi-1", Unvan = "İkinci bayi" }));
        Assert.Single(db.Bayiler);
    }

    [Fact]
    public void PasifBayiyeSiparisAcilamaz()
    {
        using var db = TestVeritabani.Olustur();
        new BayiServisi(db).PasifeAl(1);
        Assert.Throws<IslemUyarisi>(() => new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 1 }));
        Assert.Empty(db.Siparisler);
    }

    [Fact]
    public void MalKabulStoguArtirirVeSiparissizGirisYazar()
    {
        using var db = TestVeritabani.Olustur();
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
    public void FiyatHesaplamaOnceGrupSonraAktifKampanyaUygular()
    {
        using var db = TestVeritabani.Olustur();
        var grup = new IskontoGrubu { Ad = "A Grubu", IskontoOrani = 20m };
        db.IskontoGruplari.Add(grup);
        db.SaveChanges();

        var bayi = db.Bayiler.Find(1)!;
        bayi.IskontoGrubuId = grup.Id;
        var kampanya = new Kampanya
        {
            Ad = "Aktif Kampanya",
            BaslangicTarihi = DateTime.Today.AddDays(-1),
            BitisTarihi = DateTime.Today.AddDays(5),
            IndirimOrani = 10m,
            Aktif = true,
            KampanyaUrunler = [new KampanyaUrun { UrunId = 1 }]
        };
        db.Kampanyalar.Add(kampanya);
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var sonuc = new FiyatHesaplamaServisi(db).Hesapla(1, 1);
        Assert.Equal(100m, sonuc.ListeFiyati);
        Assert.Equal(20m, sonuc.BayiIskontoOrani);
        Assert.Equal(80m, sonuc.GrupSonrasiFiyat);
        Assert.Equal(10m, sonuc.KampanyaIndirimOrani);
        Assert.Equal(72m, sonuc.NetFiyat);
        Assert.Equal(28m, sonuc.ToplamIndirimOrani);
        Assert.True(sonuc.KampanyaVar);
    }

    [Fact]
    public void KampanyaVeIskontoGrubuDogrulamalariCalisir()
    {
        using var db = TestVeritabani.Olustur();
        var kampanyaServisi = new KampanyaServisi(db);
        Assert.Throws<IslemUyarisi>(() => kampanyaServisi.Kaydet(new Kampanya
        {
            Ad = "Hatalı Tarih",
            BaslangicTarihi = DateTime.Today.AddDays(5),
            BitisTarihi = DateTime.Today,
            IndirimOrani = 10m
        }, [1]));

        var grupServisi = new IskontoGrubuServisi(db);
        Assert.Throws<IslemUyarisi>(() => grupServisi.Kaydet(new IskontoGrubu
        {
            Ad = "Negatif Grup",
            IskontoOrani = -5m
        }));
    }
}
