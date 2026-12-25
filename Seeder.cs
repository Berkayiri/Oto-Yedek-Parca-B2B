using System.Data;
using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Uygulama ilk açıldığında veritabanını gerçekçi örnek verilerle dolduran idempotent Seeder.
/// Tekrar çalıştırıldığında mevcut kayıtları kontrol eder ve hiçbir veriyi çoğaltmaz.
/// </summary>
public static class Seeder
{
    public static void Seed(AppDbContext db)
    {
        using var transaction = db.Database.IsRelational()
            ? db.Database.BeginTransaction(IsolationLevel.Serializable)
            : null;

        IskontoGruplariniHazirla(db);
        KataloguHazirla(db);
        AraclariVeUyumluluklariHazirla(db);
        KampanyalariHazirla(db);
        BayileriHazirla(db);
        OrnekIslemleriHazirla(db);

        transaction?.Commit();
    }

    private static void IskontoGruplariniHazirla(AppDbContext db)
    {
        var gruplar = new (string Ad, decimal Oran, string Aciklama)[]
        {
            ("A Grubu", 20m, "Düşük riskli, yüksek hacimli VIP bayiler"),
            ("B Grubu", 12m, "Orta ölçekli, düzenli sipariş veren bayiler"),
            ("C Grubu", 5m, "Standart ve yeni başlayan bayiler")
        };

        foreach (var (ad, oran, aciklama) in gruplar)
        {
            if (db.IskontoGruplari.Any(g => g.Ad == ad))
                continue;
            db.IskontoGruplari.Add(new IskontoGrubu { Ad = ad, IskontoOrani = oran, Aciklama = aciklama });
        }
        db.SaveChanges();
    }

    private static void KataloguHazirla(AppDbContext db)
    {
        string[] markaAdlari = ["Bosch", "Mann Filter", "Valeo", "Sachs", "Brembo", "Gates", "NGK", "SKF", "Delphi"];
        foreach (string ad in markaAdlari)
        {
            if (!db.Markalar.Any(m => m.Ad == ad))
                db.Markalar.Add(new Marka { Ad = ad });
        }
        db.SaveChanges();

        var markalar = db.Markalar.ToDictionary(m => m.Ad);

        // 27 gerçekçi yedek parça (OEM numaraları, muadil grup kodları ve kritik stoklu ürünler dahil)
        var urunListesi = new (string Kod, string Ad, string Marka, decimal Fiyat, int Stok, string Oem, string? Muadil, bool GorselUret)[]
        {
            // Mevcut 5 ürün (kodları korunur)
            ("BSH-1457", "Hava Filtresi", "Bosch", 320m, 65, "1K0129620D", "MUA-HAVA-01", true),
            ("BSH-0451", "Yağ Filtresi", "Bosch", 180m, 8, "03N115562", "MUA-YAG-01", true),
            ("BSH-0242", "Ateşleme Bujisi", "Bosch", 145m, 140, "04E905612C", "MUA-BUJI-01", true),
            ("MN-0712", "Yağ Filtresi (Premium)", "Mann Filter", 210m, 6, "03N115562", "MUA-YAG-01", true),
            ("VL-0826", "Debriyaj Seti", "Valeo", 4250m, 28, "03L141015P", "MUA-DEBR-01", true),

            // Yeni 22 gerçekçi oto yedek parça
            ("MN-2998", "Hava Filtresi (Euro6)", "Mann Filter", 345m, 55, "1K0129620D", "MUA-HAVA-01", true),
            ("BSH-1987", "Karbonlu Polen Filtresi", "Bosch", 275m, 72, "5Q0819653", "MUA-POLEN-01", true),
            ("MN-26009", "Polen Filtresi", "Mann Filter", 295m, 48, "5Q0819653", "MUA-POLEN-01", true),
            ("BSH-0986", "Ön Fren Balatası", "Bosch", 1180m, 64, "5Q0698151B", "MUA-FREN-ON", true),
            ("BRM-8502", "Ön Fren Balatası (Seramik)", "Brembo", 1490m, 42, "5Q0698151B", "MUA-FREN-ON", true),
            ("DLP-2140", "Ön Fren Balatası (Ekonomik)", "Delphi", 960m, 7, "5Q0698151B", "MUA-FREN-ON", true),
            ("BRM-09A8", "Ön Fren Diski (Takım)", "Brembo", 2650m, 34, "1K0615301AA", "MUA-DISK-ON", true),
            ("BSH-0988", "Ön Fren Diski (Havalı)", "Bosch", 2390m, 40, "1K0615301AA", "MUA-DISK-ON", true),
            ("DLP-2285", "Arka Fren Balatası", "Delphi", 840m, 52, "5Q0698451A", "MUA-FREN-ARKA", true),
            ("SCH-3159", "Ön Amortisör (Gazlı)", "Sachs", 1950m, 36, "5Q0413031CF", "MUA-AMORT-ON", true),
            ("DLP-7721", "Ön Amortisör", "Delphi", 1680m, 5, "5Q0413031CF", "MUA-AMORT-ON", true),
            ("SCH-3162", "Arka Amortisör", "Sachs", 1540m, 32, "5Q0513029DQ", "MUA-AMORT-ARKA", true),
            ("GTS-5649", "Triger Kayış Seti", "Gates", 2890m, 30, "04L198119A", "MUA-TRIGER-01", true),
            ("SKF-0126", "Triger Seti (Devirdaimli)", "SKF", 3450m, 4, "04L198119A", "MUA-TRIGER-01", true),
            ("SKF-8114", "Su Pompası (Devirdaim)", "SKF", 1320m, 38, "04L121011E", "MUA-SUPOMP-01", true),
            ("GTS-6PK1", "V Kayışı (Alternatör)", "Gates", 410m, 85, "04L260849C", null, true),
            ("NGK-9496", "İridyum Ateşleme Bujisi", "NGK", 265m, 95, "04E905612C", "MUA-BUJI-01", true),
            ("SCH-3000", "Debriyaj Seti (Baskı-Balata)", "Sachs", 4680m, 22, "03L141015P", "MUA-DEBR-01", true),
            ("DLP-1844", "Ön Salıncak Kolu", "Delphi", 1420m, 3, "5Q0407151K", null, true),
            ("DLP-1922", "Rot Başı (Sağ/Sol)", "Delphi", 490m, 60, "1K0423811J", null, true),
            ("SKF-3643", "Ön Tekerlek Porya Bilyası", "SKF", 1760m, 0, "5WA407621", null, true),
            ("VL-5741", "Ön Silecek Takımı (Aero)", "Valeo", 520m, 50, "5G1998002A", null, false) // Görsel yok yer tutucusu testi için
        };

        foreach (var (kod, ad, markaAd, fiyat, stok, oem, muadil, gorselUret) in urunListesi)
        {
            string? gorselYolu = gorselUret ? GorselYardimcisi.YerTutucuGorselUret(kod, ad, markaAd) : null;
            var mevcut = db.Urunler.FirstOrDefault(u => u.UrunKodu == kod);
            if (mevcut == null)
            {
                db.Urunler.Add(new Urun
                {
                    UrunKodu = kod,
                    Ad = ad,
                    MarkaId = markalar[markaAd].Id,
                    Fiyat = fiyat,
                    Stok = stok,
                    OemNo = oem,
                    MuadilGrupKodu = muadil,
                    GorselYolu = gorselYolu
                });
            }
            else
            {
                // Mevcut eski ürünlerin eksik OEM/Muadil/Görsel alanlarını bir kez tamamla
                if (string.IsNullOrWhiteSpace(mevcut.OemNo)) mevcut.OemNo = oem;
                if (string.IsNullOrWhiteSpace(mevcut.MuadilGrupKodu)) mevcut.MuadilGrupKodu = muadil;
                if (gorselUret && string.IsNullOrWhiteSpace(mevcut.GorselYolu)) mevcut.GorselYolu = gorselYolu;
            }
        }
        db.SaveChanges();
    }

    private static void AraclariVeUyumluluklariHazirla(AppDbContext db)
    {
        var aracAgaci = new Dictionary<string, string[]>
        {
            ["Volkswagen"] = ["Golf", "Passat", "Polo", "Tiguan"],
            ["Ford"] = ["Focus", "Fiesta", "Mondeo", "Courier"],
            ["Renault"] = ["Clio", "Megane", "Fluence", "Kangoo"],
            ["Toyota"] = ["Corolla", "Yaris", "Auris", "C-HR"],
            ["Fiat"] = ["Egea", "Linea", "Doblo", "Punto"],
            ["Opel"] = ["Astra", "Corsa", "Insignia", "Mokka"]
        };

        foreach (var (markaAd, modeller) in aracAgaci)
        {
            var marka = db.AracMarkalari.FirstOrDefault(m => m.Ad == markaAd);
            if (marka == null)
            {
                marka = new AracMarka { Ad = markaAd };
                db.AracMarkalari.Add(marka);
                db.SaveChanges();
            }

            foreach (string modelAd in modeller)
            {
                if (!db.AracModelleri.Any(m => m.AracMarkaId == marka.Id && m.Ad == modelAd))
                    db.AracModelleri.Add(new AracModel { AracMarkaId = marka.Id, Ad = modelAd });
            }
        }
        db.SaveChanges();

        if (db.UrunAraclar.Any())
            return;

        var urunler = db.Urunler.ToDictionary(u => u.UrunKodu);
        var modelMap = db.AracModelleri.Include(m => m.AracMarka)
            .ToDictionary(m => $"{m.AracMarka.Ad}:{m.Ad}");

        void Bagla(string urunKodu, string markaModel, int basYil, int bitYil, string motor)
        {
            if (urunler.TryGetValue(urunKodu, out var urun) && modelMap.TryGetValue(markaModel, out var model))
            {
                db.UrunAraclar.Add(new UrunArac
                {
                    UrunId = urun.Id,
                    AracModelId = model.Id,
                    BaslangicYili = basYil,
                    BitisYili = bitYil,
                    MotorBilgisi = motor
                });
            }
        }

        // Gerçekçi çoktan-çoğa parça-araç eşleştirmeleri
        string[] vwModeller = ["Volkswagen:Golf", "Volkswagen:Passat", "Volkswagen:Polo", "Volkswagen:Tiguan"];
        string[] fordModeller = ["Ford:Focus", "Ford:Fiesta", "Ford:Mondeo", "Ford:Courier"];
        string[] renaultModeller = ["Renault:Clio", "Renault:Megane", "Renault:Fluence", "Renault:Kangoo"];
        string[] toyotaModeller = ["Toyota:Corolla", "Toyota:Yaris", "Toyota:Auris", "Toyota:C-HR"];
        string[] fiatModeller = ["Fiat:Egea", "Fiat:Linea", "Fiat:Doblo", "Fiat:Punto"];
        string[] opelModeller = ["Opel:Astra", "Opel:Corsa", "Opel:Insignia", "Opel:Mokka"];

        foreach (var m in vwModeller)
        {
            Bagla("BSH-1457", m, 2013, 2023, "1.6 TDI / 1.4 TSI");
            Bagla("MN-2998", m, 2013, 2023, "1.6 TDI / 1.5 TSI");
            Bagla("BSH-0451", m, 2014, 2024, "1.6 TDI");
            Bagla("MN-0712", m, 2014, 2024, "1.6 TDI / 2.0 TDI");
            Bagla("BSH-0986", m, 2013, 2024, "Tüm Motorlar");
            Bagla("BRM-8502", m, 2013, 2024, "Tüm Motorlar");
            Bagla("DLP-2140", m, 2013, 2022, "1.0 TSI / 1.6 TDI");
            Bagla("BRM-09A8", m, 2013, 2023, "1.4 TSI / 1.6 TDI");
            Bagla("BSH-0988", m, 2013, 2023, "1.4 TSI / 1.6 TDI");
            Bagla("GTS-5649", m, 2014, 2023, "1.6 TDI / 2.0 TDI");
            Bagla("SKF-0126", m, 2014, 2023, "1.6 TDI / 2.0 TDI");
            Bagla("SCH-3159", m, 2013, 2022, "Standart Şasi");
            Bagla("DLP-7721", m, 2013, 2022, "Standart Şasi");
        }

        foreach (var m in fordModeller)
        {
            Bagla("BSH-1457", m, 2012, 2022, "1.5 TDCi / 1.6 TDCi");
            Bagla("BSH-1987", m, 2015, 2024, "Tüm Motorlar");
            Bagla("MN-26009", m, 2015, 2024, "Tüm Motorlar");
            Bagla("BSH-0242", m, 2012, 2023, "1.0 EcoBoost / 1.6 Ti-VCT");
            Bagla("NGK-9496", m, 2012, 2023, "1.0 EcoBoost");
            Bagla("DLP-2285", m, 2014, 2023, "1.5 TDCi");
            Bagla("SCH-3162", m, 2014, 2022, "1.5 TDCi / 1.6 Ti-VCT");
            Bagla("DLP-1844", m, 2012, 2021, "Tüm Motorlar");
            Bagla("VL-5741", m, 2015, 2024, "Tüm Motorlar");
        }

        foreach (var m in renaultModeller)
        {
            Bagla("BSH-0451", m, 2013, 2024, "1.5 dCi");
            Bagla("MN-0712", m, 2013, 2024, "1.5 dCi / 1.5 Blue dCi");
            Bagla("VL-0826", m, 2012, 2022, "1.5 dCi");
            Bagla("SCH-3000", m, 2012, 2022, "1.5 dCi");
            Bagla("GTS-6PK1", m, 2013, 2024, "1.5 dCi / 0.9 TCe");
            Bagla("SKF-8114", m, 2013, 2023, "1.5 dCi");
            Bagla("DLP-1922", m, 2012, 2023, "Tüm Motorlar");
        }

        foreach (var m in toyotaModeller)
        {
            Bagla("BSH-0242", m, 2013, 2024, "1.6 Valvematic / 1.8 Hybrid");
            Bagla("NGK-9496", m, 2013, 2024, "1.6 Valvematic / 1.8 Hybrid");
            Bagla("BSH-1987", m, 2014, 2024, "Tüm Motorlar");
            Bagla("BRM-8502", m, 2014, 2024, "1.6 Valvematic");
            Bagla("SKF-3643", m, 2015, 2023, "1.6 / 1.8 Hybrid");
            Bagla("VL-5741", m, 2014, 2024, "Tüm Motorlar");
        }

        foreach (var m in fiatModeller)
        {
            Bagla("BSH-0451", m, 2015, 2024, "1.3 Multijet / 1.6 Multijet");
            Bagla("MN-0712", m, 2015, 2024, "1.3 Multijet / 1.6 Multijet");
            Bagla("VL-0826", m, 2015, 2024, "1.6 Multijet");
            Bagla("SCH-3000", m, 2015, 2024, "1.6 Multijet");
            Bagla("DLP-2140", m, 2015, 2024, "1.4 Fire / 1.3 Multijet");
            Bagla("DLP-7721", m, 2015, 2023, "1.4 Fire / 1.6 Multijet");
            Bagla("DLP-1922", m, 2015, 2024, "Tüm Motorlar");
        }

        foreach (var m in opelModeller)
        {
            Bagla("BSH-1457", m, 2014, 2023, "1.6 CDTI / 1.4 Turbo");
            Bagla("MN-2998", m, 2014, 2023, "1.6 CDTI");
            Bagla("BSH-0988", m, 2014, 2023, "1.4 Turbo / 1.6 CDTI");
            Bagla("SCH-3159", m, 2014, 2022, "Tüm Motorlar");
            Bagla("GTS-5649", m, 2014, 2022, "1.4 Turbo / 1.6 CDTI");
            Bagla("SKF-8114", m, 2014, 2023, "1.4 Turbo");
        }

        db.SaveChanges();
    }

    private static void KampanyalariHazirla(AppDbContext db)
    {
        DateTime bugun = DateTime.Today;
        var urunler = db.Urunler.ToDictionary(u => u.UrunKodu);

        var kampanyaVerisi = new (string Ad, DateTime Bas, DateTime Bit, decimal Oran, bool Aktif, string[] UrunKodlari)[]
        {
            // 2 Aktif kampanya
            ("Kış Bakım Filtre Fırsatı", bugun.AddDays(-10), bugun.AddDays(20), 15m, true,
                ["BSH-1457", "BSH-0451", "MN-0712", "MN-2998", "BSH-1987", "MN-26009"]),
            ("Fren & Güvenlik Haftası", bugun.AddDays(-5), bugun.AddDays(15), 12m, true,
                ["BSH-0986", "BRM-8502", "DLP-2140", "BRM-09A8", "BSH-0988", "DLP-2285"]),
            // 1 Süresi geçmiş kampanya
            ("Sonbahar Amortisör Kampanyası", bugun.AddDays(-45), bugun.AddDays(-15), 18m, true,
                ["SCH-3159", "DLP-7721", "SCH-3162"]),
            // 1 Yaklaşan kampanya
            ("Yeni Yıl Triger & Bakım İndirimi", bugun.AddDays(7), bugun.AddDays(30), 20m, true,
                ["GTS-5649", "SKF-0126", "SKF-8114", "VL-0826", "SCH-3000"])
        };

        foreach (var (ad, bas, bit, oran, aktif, kodlar) in kampanyaVerisi)
        {
            if (db.Kampanyalar.Any(k => k.Ad == ad))
                continue;

            var kampanya = new Kampanya
            {
                Ad = ad,
                BaslangicTarihi = bas,
                BitisTarihi = bit,
                IndirimOrani = oran,
                Aktif = aktif
            };
            foreach (string kod in kodlar)
            {
                if (urunler.TryGetValue(kod, out var u))
                    kampanya.KampanyaUrunler.Add(new KampanyaUrun { Kampanya = kampanya, UrunId = u.Id });
            }
            db.Kampanyalar.Add(kampanya);
        }
        db.SaveChanges();
    }

    private static void BayileriHazirla(AppDbContext db)
    {
        var gruplar = db.IskontoGruplari.ToDictionary(g => g.Ad);
        var ornekler = new (string Unvan, string Yetkili, string Sehir, string Telefon, string GrupAdi)[]
        {
            ("Ege Filtre", "Deniz Kaya", "İzmir", "0232 555 01 01", "C Grubu"),
            ("Marmara Yedek Parça", "Elif Akın", "Bursa", "0224 555 01 02", "B Grubu"),
            ("Başkent Oto", "Cem Yıldız", "Ankara", "0312 555 01 03", "B Grubu"),
            ("Poyraz Otomotiv", "Selin Koç", "İstanbul", "0212 555 01 04", "B Grubu"),
            ("Toros Parça", "Mert Arslan", "Antalya", "0242 555 01 05", "C Grubu"),
            ("Karadeniz Oto", "Ece Çelik", "Samsun", "0362 555 01 06", "A Grubu"),
            ("Güney Motor", "Can Aydın", "Adana", "0322 555 01 07", "A Grubu"),
            ("Anadolu Otomotiv", "Derya Şahin", "Konya", "0332 555 01 08", "A Grubu")
        };

        for (int i = 0; i < ornekler.Length; i++)
        {
            string kod = $"DEMO-{i + 1:00}";
            var (unvan, yetkili, sehir, telefon, grupAdi) = ornekler[i];
            var grup = gruplar[grupAdi];

            var mevcut = db.Bayiler.FirstOrDefault(b => b.BayiKodu == kod);
            if (mevcut == null)
            {
                db.Bayiler.Add(new Bayi
                {
                    BayiKodu = kod,
                    Unvan = unvan,
                    YetkiliKisi = yetkili,
                    Telefon = telefon,
                    Eposta = $"bayi{i + 1:00}@example.com",
                    Sehir = sehir,
                    IskontoGrubuId = grup.Id,
                    IskontoOrani = grup.IskontoOrani
                });
            }
            else if (mevcut.IskontoGrubuId == null)
            {
                mevcut.IskontoGrubuId = grup.Id;
                mevcut.IskontoOrani = grup.IskontoOrani;
            }
        }
        db.SaveChanges();
    }

    private static void OrnekIslemleriHazirla(AppDbContext db)
    {
        const string malKabul = "Örnek mal kabulü DEMO-001";
        var filtre = db.Urunler.FirstOrDefault(u => u.UrunKodu == "BSH-1457");
        if (filtre != null && !db.StokHareketleri.Any(h => h.UrunId == filtre.Id && h.Aciklama == malKabul)
            && filtre.Stok <= int.MaxValue - 12)
            new StokServisi(db).MalKabul(filtre.Id, 12, malKabul);

        // Son 30 güne yayılmış 43 gerçekçi örnek sipariş (grafiklerin dolu görünmesi için)
        var bayiKodlari = new[] { "DEMO-01", "DEMO-02", "DEMO-03", "DEMO-04", "DEMO-05", "DEMO-06", "DEMO-07", "DEMO-08" };
        var populerUrunler = new[]
        {
            "BSH-1457", "BSH-0242", "BSH-0986", "BSH-1987", "MN-2998",
            "BRM-8502", "GTS-6PK1", "NGK-9496", "VL-5741", "DLP-1922",
            "BSH-0988", "BRM-09A8", "DLP-2285", "SCH-3159", "GTS-5649", "VL-0826"
        };

        var siparisServisi = new SiparisServisi(db);
        var bayiler = db.Bayiler.ToDictionary(b => b.BayiKodu);
        var urunler = db.Urunler.ToDictionary(u => u.UrunKodu);

        // Sabit tohumlu (deterministik) dağılım: her çalıştırmada aynı düzenli veriyi üretir.
        var rnd = new Random(20261204);
        DateTime bugun = DateTime.Today;

        for (int i = 1; i <= 43; i++)
        {
            string siparisNo = $"DEMO-SP-{i:000}";
            if (db.Siparisler.Any(s => s.SiparisNo == siparisNo))
                continue;

            // İlk 4 sipariş bugün, sonraki 16 sipariş son 6 gün, kalanlar 7-29 gün öncesine dağıtılır
            int gunOnce = i <= 4 ? 0 : (i <= 20 ? ((i - 5) % 6) + 1 : 7 + ((i - 21) % 23));
            DateTime tarih = bugun.AddDays(-gunOnce).AddHours(9 + (i % 9)).AddMinutes((i * 7) % 60);

            var bayi = bayiler[bayiKodlari[(i - 1) % bayiKodlari.Length]];
            if (!bayi.Aktif)
                continue;

            // Her siparişte 1 ila 3 kalem ürün olsun
            int kalemSayisi = (i % 3) + 1;
            var sepet = new Dictionary<int, int>();
            for (int k = 0; k < kalemSayisi; k++)
            {
                // İlk 5 ürün daha sık seçilsin ki "En Çok Satan 5 Ürün" grafiği anlamlı olsun
                int idx = k == 0 ? rnd.Next(0, 6) : rnd.Next(0, populerUrunler.Length);
                var urun = urunler[populerUrunler[idx]];
                int adet = rnd.Next(1, 4);
                if (urun.Stok >= adet + 2 && !sepet.ContainsKey(urun.Id))
                    sepet[urun.Id] = adet;
            }

            if (sepet.Count == 0)
                continue;

            var siparis = siparisServisi.Kaydet(bayi.Id, sepet, siparisNo, tarih);

            // Gerçekçi durum dağılımı: eski siparişler ağırlıklı TeslimEdildi/Kargoda, yeniler Alindi/Hazirlaniyor
            SiparisDurumu hedefDurum = i % 15 == 0
                ? SiparisDurumu.Iptal
                : gunOnce == 0
                    ? (i % 2 == 0 ? SiparisDurumu.Alindi : SiparisDurumu.Hazirlaniyor)
                    : gunOnce <= 3
                        ? (i % 3 == 0 ? SiparisDurumu.Kargoda : SiparisDurumu.Hazirlaniyor)
                        : SiparisDurumu.TeslimEdildi;

            if (hedefDurum != SiparisDurumu.Alindi)
                siparisServisi.DurumDegistir(siparis.Id, hedefDurum);
        }

        // Örnek cari tahsilatlar (idempotent)
        var odemeler = new (string BayiKodu, decimal Tutar, OdemeTuru Tur, string Aciklama)[]
        {
            ("DEMO-01", 1000m, OdemeTuru.Havale, "Örnek havale DEMO-001"),
            ("DEMO-02", 2500m, OdemeTuru.KrediKarti, "Örnek tahsilat DEMO-002"),
            ("DEMO-06", 4000m, OdemeTuru.Havale, "Örnek havale DEMO-006"),
            ("DEMO-08", 3500m, OdemeTuru.Cek, "Örnek çek tahsilatı DEMO-008")
        };

        var cariServisi = new CariServisi(db);
        foreach (var (bayiKodu, tutar, tur, aciklama) in odemeler)
        {
            if (!bayiler.TryGetValue(bayiKodu, out var b))
                continue;
            if (!db.CariHareketler.Any(h => h.BayiId == b.Id && h.Aciklama == aciklama))
                cariServisi.OdemeKaydet(b.Id, tutar, tur, aciklama);
        }
    }
}
