namespace OtoParcaB2B.Tests;

public class UrunVeRaporTestleri
{
    [Theory]
    [InlineData("03N115562")]
    [InlineData("03n-115.562")]
    [InlineData("115 562")]
    public void OemAramasiBoslukVeTireyeTakilmaz(string aranan)
    {
        using var db = TestVeritabani.Olustur();
        Assert.Equal("U-1", Assert.Single(UrunServisi.Ara(db.Urunler, aranan)).UrunKodu);
    }

    [Fact]
    public void ExcelSablonuOkunurYeniUrunEklenirMevcutGuncellenir()
    {
        string yol = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xlsx");
        try
        {
            ExcelServisi.UrunSablonuYaz(yol);
            var satirlar = ExcelServisi.UrunleriOku(yol);
            Assert.Equal(250.50m, Assert.Single(satirlar).Fiyat);

            using var db = TestVeritabani.Olustur();
            satirlar.Add(satirlar[0] with { Kod = "u-1", Fiyat = 120m, Stok = 25, Oem = "" });
            Assert.Equal((1, 1), new UrunServisi(db).TopluKaydet(satirlar));
            db.ChangeTracker.Clear();
            var guncel = db.Urunler.Find(1)!;
            Assert.Equal((120m, 25, "03N 115-562"), (guncel.Fiyat, guncel.Stok, guncel.OemNo));
            Assert.Equal(40, db.Urunler.Single(u => u.UrunKodu == "ORNEK-001").Stok);
        }
        finally { File.Delete(yol); }
    }

    [Fact]
    public void HataliExcelSatiriHicbirSeyKaydetmez()
    {
        using var db = TestVeritabani.Olustur();
        var iyi = new UrunSatiri(2, "YENI-1", "Yeni ürün", "Yeni marka", "", "", 10m, null, null, null, "");
        var uyari = Assert.Throws<IslemUyarisi>(() => new UrunServisi(db).TopluKaydet([iyi, iyi with { SatirNo = 3, Kod = "YENI-2", Fiyat = -1 }]));
        Assert.Contains("satır 3", uyari.Message);
        db.ChangeTracker.Clear();
        Assert.Equal(2, db.Urunler.Count());
    }

    [Fact]
    public void SatisRaporuIptaliSaymazIadeyiDuser()
    {
        using var db = TestVeritabani.Olustur();
        var servis = new SiparisServisi(db);
        var ilk = servis.Kaydet(1, new Dictionary<int, int> { [1] = 4 });
        servis.DurumDegistir(ilk.Id, SiparisDurumu.TeslimEdildi);
        servis.IadeAl(ilk.Id, new Dictionary<int, int> { [ilk.Kalemler[0].Id] = 1 });
        servis.DurumDegistir(servis.Kaydet(1, new Dictionary<int, int> { [2] = 1 }).Id, SiparisDurumu.Iptal);

        var satir = Assert.Single(new RaporServisi(db).Hazirla(RaporTuru.UrunSatis, DateTime.Today, DateTime.Today).Satirlar);
        Assert.Equal(["U-1", "Filtre", "Test marka", 3, 270m], satir);
    }

    [Fact]
    public void OrnekVeriIkinciKezYuklenmezVeStoklarTutarli()
    {
        using var db = TestVeritabani.Bos();
        Seeder.Seed(db);
        db.ChangeTracker.Clear();
        int urun = db.Urunler.Count(), siparis = db.Siparisler.Count(), hareket = db.StokHareketleri.Count();
        Assert.Equal(Seeder.KataloguOku().Count, urun);
        Assert.True(siparis >= 25, $"{siparis} sipariş oluştu");

        // Her ürünün stoku, giriş ve çıkış hareketlerinin farkına eşit olmalı
        var hareketler = db.StokHareketleri.ToList().ToLookup(h => h.UrunId);
        foreach (var u in db.Urunler)
            Assert.Equal(u.Stok, hareketler[u.Id].Sum(h => h.HareketTipi == StokHareketTipi.Giris ? h.Miktar : -h.Miktar));
        // Hiçbir bayi risk limitini aşmamalı
        var risk = new RiskServisi(db);
        Assert.All(db.Bayiler.ToList(), b => Assert.True(risk.DurumGetir(b).KullanilabilirTutar >= 0));

        Seeder.Seed(db);
        Assert.Equal((urun, siparis, hareket), (db.Urunler.Count(), db.Siparisler.Count(), db.StokHareketleri.Count()));
    }
}
