using System.Data;
using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public static class Seeder
{
    public static void Seed(AppDbContext db)
    {
        using var transaction = db.Database.IsRelational()
            ? db.Database.BeginTransaction(IsolationLevel.Serializable)
            : null;

        KataloguHazirla(db);
        BayileriHazirla(db);
        OrnekIslemleriHazirla(db);

        transaction?.Commit();
    }

    private static void KataloguHazirla(AppDbContext db)
    {
        if (db.Markalar.Any())
            return;

        var bosch = new Marka { Ad = "Bosch" };
        var mann = new Marka { Ad = "Mann Filter" };
        var valeo = new Marka { Ad = "Valeo" };
        db.Markalar.AddRange(bosch, mann, valeo);
        db.Urunler.AddRange(
            new Urun { UrunKodu = "BSH-1457", Ad = "Hava Filtresi", Fiyat = 320m, Stok = 40, Marka = bosch },
            new Urun { UrunKodu = "BSH-0451", Ad = "Yağ Filtresi", Fiyat = 180m, Stok = 8, Marka = bosch },
            new Urun { UrunKodu = "BSH-0242", Ad = "Buji", Fiyat = 145m, Stok = 120, Marka = bosch },
            new Urun { UrunKodu = "MN-0712", Ad = "Yağ Filtresi", Fiyat = 210m, Stok = 6, Marka = mann },
            new Urun { UrunKodu = "VL-0826", Ad = "Debriyaj Seti", Fiyat = 4250m, Stok = 12, Marka = valeo });
        db.SaveChanges();
    }

    private static void BayileriHazirla(AppDbContext db)
    {
        var ornekler = new (string Unvan, string Yetkili, string Sehir, string Telefon, decimal Iskonto)[]
        {
            ("Ege Filtre", "Deniz Kaya", "İzmir", "0232 555 01 01", 5m),
            ("Marmara Yedek Parça", "Elif Akın", "Bursa", "0224 555 01 02", 8.5m),
            ("Başkent Oto", "Cem Yıldız", "Ankara", "0312 555 01 03", 10m),
            ("Poyraz Otomotiv", "Selin Koç", "İstanbul", "0212 555 01 04", 12m),
            ("Toros Parça", "Mert Arslan", "Antalya", "0242 555 01 05", 15m),
            ("Karadeniz Oto", "Ece Çelik", "Samsun", "0362 555 01 06", 18m),
            ("Güney Motor", "Can Aydın", "Adana", "0322 555 01 07", 20m),
            ("Anadolu Otomotiv", "Derya Şahin", "Konya", "0332 555 01 08", 25m)
        };
        for (int i = 0; i < ornekler.Length; i++)
        {
            string kod = $"DEMO-{i + 1:00}";
            if (db.Bayiler.Any(b => b.BayiKodu == kod))
                continue;
            var (unvan, yetkili, sehir, telefon, iskonto) = ornekler[i];
            db.Bayiler.Add(new Bayi
            {
                BayiKodu = kod, Unvan = unvan, YetkiliKisi = yetkili, Telefon = telefon,
                Eposta = $"bayi{i + 1:00}@example.com", Sehir = sehir, IskontoOrani = iskonto
            });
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

        var ornekler = new (string No, string Bayi, string Urun, int Adet, SiparisDurumu Durum)[]
        {
            ("DEMO-SP-001", "DEMO-01", "BSH-1457", 2, SiparisDurumu.Alindi),
            ("DEMO-SP-002", "DEMO-02", "VL-0826", 1, SiparisDurumu.Hazirlaniyor),
            ("DEMO-SP-003", "DEMO-03", "BSH-0242", 3, SiparisDurumu.Iptal)
        };
        var siparisServisi = new SiparisServisi(db);
        foreach (var (no, bayiKodu, urunKodu, adet, durum) in ornekler)
        {
            if (db.Siparisler.Any(s => s.SiparisNo == no))
                continue;
            var bayi = db.Bayiler.Single(b => b.BayiKodu == bayiKodu);
            var urun = db.Urunler.FirstOrDefault(u => u.UrunKodu == urunKodu);
            if (!bayi.Aktif || urun == null || urun.Stok < adet || urun.Fiyat > 9999999999999999.99m / adet)
                continue;

            var siparis = siparisServisi.Kaydet(bayi.Id, new Dictionary<int, int> { [urun.Id] = adet }, no);
            if (durum != SiparisDurumu.Alindi)
                siparisServisi.DurumDegistir(siparis.Id, durum);
        }

        const string odeme = "Örnek havale DEMO-001";
        var ilkSiparis = db.Siparisler.SingleOrDefault(s => s.SiparisNo == "DEMO-SP-001");
        if (ilkSiparis is { Durum: not SiparisDurumu.Iptal } &&
            !db.CariHareketler.Any(h => h.BayiId == ilkSiparis.BayiId && h.Aciklama == odeme))
            new CariServisi(db).OdemeKaydet(ilkSiparis.BayiId, 100m, OdemeTuru.Havale, odeme);
    }
}
