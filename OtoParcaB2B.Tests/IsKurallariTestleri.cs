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

        int ilkBayi = db.Bayiler.Count();
        int ilkUrun = db.Urunler.Count();
        int ilkSiparis = db.Siparisler.Count();
        int ilkStokHareket = db.StokHareketleri.Count();
        int ilkCariHareket = db.CariHareketler.Count();
        int ilkFiltreStok = db.Urunler.Single(u => u.UrunKodu == "BSH-1457").Stok;

        Seeder.Seed(db);
        db.ChangeTracker.Clear();

        Assert.Equal(8, ilkBayi);
        Assert.True(ilkUrun >= 25);
        Assert.True(ilkSiparis >= 40);
        Assert.Equal(3, db.IskontoGruplari.Count());
        Assert.Equal(4, db.Kampanyalar.Count());
        Assert.True(db.AracMarkalari.Count() >= 5);
        Assert.Equal(ilkBayi, db.Bayiler.Count());
        Assert.Equal(ilkUrun, db.Urunler.Count());
        Assert.Equal(ilkSiparis, db.Siparisler.Count());
        Assert.Equal(ilkStokHareket, db.StokHareketleri.Count());
        Assert.Equal(ilkCariHareket, db.CariHareketler.Count());
        Assert.Equal(ilkFiltreStok, db.Urunler.Single(u => u.UrunKodu == "BSH-1457").Stok);
    }

    [Fact]
    public void FiyatHesaplamaOnceGrupSonraAktifKampanyaUygular()
    {
        using var db = VeritabaniOlustur();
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
        using var db = VeritabaniOlustur();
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

    [Fact]
    public void GelismisAramaSplitContainerBoyutlandirmadaHataVermez()
    {
        Exception? hata = null;
        int panel1Min = 0;
        int panel2Min = 0;
        int splitterDistance = 0;

        var thread = new Thread(() =>
        {
            try
            {
                using var form = new Form { ClientSize = new Size(1075, 760) };
                using var uc = new UcGelismisArama { Dock = DockStyle.Fill };
                form.Controls.Add(uc);
                form.PerformLayout();

                var bolucu = Assert.IsType<SplitContainer>(
                    typeof(UcGelismisArama)
                        .GetField("bolucu", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                        .GetValue(uc));

                panel1Min = bolucu.Panel1MinSize;
                panel2Min = bolucu.Panel2MinSize;
                splitterDistance = bolucu.SplitterDistance;

                // Sınır genişliğe yakın küçültmede de hata vermemeli
                form.ClientSize = new Size(750, 600);
                form.PerformLayout();
                Assert.InRange(bolucu.SplitterDistance, bolucu.Panel1MinSize, bolucu.Width - bolucu.Panel2MinSize - bolucu.SplitterWidth);
            }
            catch (Exception ex)
            {
                hata = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        Assert.Null(hata);
        Assert.Equal(360, panel1Min);
        Assert.Equal(260, panel2Min);
        Assert.True(splitterDistance >= 360);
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
