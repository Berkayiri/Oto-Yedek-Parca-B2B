namespace OtoParcaB2B.Tests;

public class RiskVeIadeTestleri
{
    [Fact]
    public void RiskLimitiniAsanSiparisOtomatikReddedilir()
    {
        using var db = TestVeritabani.Olustur();
        db.Bayiler.Find(1)!.RiskLimiti = 200m;
        db.SaveChanges();
        var servis = new SiparisServisi(db);

        servis.Kaydet(1, new Dictionary<int, int> { [1] = 1 }); // 90 + KDV = 108
        var uyari = Assert.Throws<IslemUyarisi>(() => servis.Kaydet(1, new Dictionary<int, int> { [1] = 1 }));
        Assert.Contains("Risk limiti", uyari.Message);
        db.ChangeTracker.Clear();
        Assert.Single(db.Siparisler);
        Assert.Equal(9, db.Urunler.Find(1)!.Stok);

        // Tahsilat alınınca limit açılır
        new CariServisi(db).OdemeKaydet(1, 50m, OdemeTuru.Nakit, "Ödeme");
        servis.Kaydet(1, new Dictionary<int, int> { [1] = 1 });
        Assert.Equal(166m, new CariServisi(db).BakiyeHesapla(1));
    }

    [Fact]
    public void TamLimitKadarSiparisKabulEdilir()
    {
        using var db = TestVeritabani.Olustur();
        db.Bayiler.Find(1)!.RiskLimiti = 108m;
        db.SaveChanges();
        new SiparisServisi(db).Kaydet(1, new Dictionary<int, int> { [1] = 1 });
        Assert.Equal(new RiskDurumu(108m, 108m), new RiskServisi(db).DurumGetir(db.Bayiler.Find(1)!));
        Assert.Equal(100, new RiskDurumu(108m, 108m).DolulukYuzdesi);
        Assert.Equal(0, new RiskDurumu(0m, -10m).DolulukYuzdesi);
    }

    [Fact]
    public void ParcaliIadeStoguArtirirVeBorcuKurusuKurusunaKapatir()
    {
        using var db = TestVeritabani.Olustur();
        db.Urunler.Find(1)!.Fiyat = 10.01m;
        db.SaveChanges();
        var servis = new SiparisServisi(db);
        var siparis = servis.Kaydet(1, new Dictionary<int, int> { [1] = 3 });
        int kalemId = siparis.Kalemler[0].Id;

        Assert.Throws<IslemUyarisi>(() => servis.IadeAl(siparis.Id, new Dictionary<int, int> { [kalemId] = 1 }));
        servis.DurumDegistir(siparis.Id, SiparisDurumu.TeslimEdildi);
        for (int i = 0; i < 3; i++)
            servis.IadeAl(siparis.Id, new Dictionary<int, int> { [kalemId] = 1 });
        Assert.Throws<IslemUyarisi>(() => servis.IadeAl(siparis.Id, new Dictionary<int, int> { [kalemId] = 1 }));

        db.ChangeTracker.Clear();
        Assert.Equal(10, db.Urunler.Find(1)!.Stok);
        Assert.Equal(0m, new CariServisi(db).BakiyeHesapla(1));
    }

    [Fact]
    public void SiparisDurumuGeriyeAlinamaz()
    {
        using var db = TestVeritabani.Olustur();
        var servis = new SiparisServisi(db);
        int id = servis.Kaydet(1, new Dictionary<int, int> { [1] = 1 }).Id;
        servis.DurumDegistir(id, SiparisDurumu.Kargoda);
        Assert.Throws<IslemUyarisi>(() => servis.DurumDegistir(id, SiparisDurumu.Hazirlaniyor));
        servis.DurumDegistir(id, SiparisDurumu.TeslimEdildi);
        Assert.Throws<IslemUyarisi>(() => servis.DurumDegistir(id, SiparisDurumu.Iptal));
    }

    [Fact]
    public void SiparisNumarasiSiraylaArtar()
    {
        using var db = TestVeritabani.Olustur();
        var servis = new SiparisServisi(db);
        var tarih = new DateTime(2026, 12, 25, 10, 0, 0);
        Assert.Equal("SP-2026-000001", servis.Kaydet(1, new Dictionary<int, int> { [1] = 1 }, siparisTarihi: tarih).SiparisNo);
        Assert.Equal("SP-2026-000002", servis.Kaydet(1, new Dictionary<int, int> { [1] = 1 }, siparisTarihi: tarih).SiparisNo);
    }

    [Fact]
    public void EkstreDevirVeYuruyenBakiyeyiHesaplar()
    {
        using var db = TestVeritabani.Olustur();
        var cari = new CariServisi(db);
        DateTime bugun = DateTime.Today;
        db.CariHareketler.AddRange(
            new CariHareket { BayiId = 1, Tarih = bugun.AddDays(-40), Tip = CariHareketTipi.Borc, Tutar = 500m, Aciklama = "Eski" },
            new CariHareket { BayiId = 1, Tarih = bugun.AddDays(-5), Tip = CariHareketTipi.Borc, Tutar = 200m, Aciklama = "Yeni" });
        db.SaveChanges();
        cari.OdemeKaydet(1, 300m, OdemeTuru.Havale, "Ödeme");

        var ekstre = cari.EkstreGetir(1, bugun.AddDays(-10), bugun);
        Assert.Equal(500m, ekstre.Devir);
        Assert.Equal([700m, 400m], ekstre.Satirlar.Select(s => s.Bakiye));
        Assert.Equal(cari.BakiyeHesapla(1), ekstre.SonBakiye);
    }
}
