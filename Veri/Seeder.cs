using System.Data;
using System.Reflection;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// İlk kurulumda "örnek verileri yükle" seçilirse veritabanını doldurur.
/// Parçalar ornek-katalog.json dosyasından gelir. Bayiler, stoklar ve siparişler uydurmadır.
/// Tekrar çalıştırılırsa kayıtları çoğaltmaz.
/// </summary>
public static class Seeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Urunler.Any() || db.Bayiler.Any())
            return; // Dolu veritabanına örnek veri eklenmez

        using var islem = db.Database.IsRelational() && db.Database.CurrentTransaction == null
            ? db.Database.BeginTransaction()
            : null;

        KataloguEkle(db, KataloguOku());
        BayileriEkle(db);
        KampanyalariEkle(db);
        SiparisleriEkle(db);

        islem?.Commit();
    }

    /// <summary>Programın içine gömülü katalog dosyasını okur.</summary>
    public static List<KatalogParcasi> KataloguOku()
    {
        using var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream("ornek-katalog.json")
            ?? throw new InvalidOperationException("ornek-katalog.json programın içinde bulunamadı.");
        return JsonSerializer.Deserialize<List<KatalogParcasi>>(akis, JsonSerializerOptions.Web) ?? [];
    }

    private static void KataloguEkle(AppDbContext db, List<KatalogParcasi> parcalar)
    {
        var markalar = parcalar.Select(p => p.Marka).Distinct().ToDictionary(ad => ad, ad => new Marka { Ad = ad });
        var kategoriler = parcalar.Select(p => p.Kategori).Distinct().ToDictionary(ad => ad, ad => new Kategori { Ad = ad });
        var aracMarkalari = parcalar.SelectMany(p => p.Araclar).Select(a => a.Marka).Distinct()
            .ToDictionary(ad => ad, ad => new AracMarka { Ad = ad });
        var modeller = parcalar.SelectMany(p => p.Araclar).Select(a => (a.Marka, a.Model)).Distinct()
            .ToDictionary(x => x, x => new AracModel { Ad = x.Model, AracMarka = aracMarkalari[x.Marka] });

        var stokServisi = new StokServisi(db);
        var rastgele = new Random(2026); // Sabit başlangıç sayısı: her kurulumda aynı stoklar oluşur
        DateTime acilis = DateTime.Today.AddDays(-45);
        for (int i = 0; i < parcalar.Count; i++)
        {
            var p = parcalar[i];
            var urun = new Urun
            {
                UrunKodu = p.Kod, Ad = p.Ad, Marka = markalar[p.Marka], Kategori = kategoriler[p.Kategori],
                OemNo = p.Oem.FirstOrDefault() ?? "", DigerOemNolar = string.Join(", ", p.Oem.Skip(1)),
                MuadilGrupKodu = p.MuadilGrubu, Fiyat = p.Fiyat, RafNo = $"{(char)('A' + i / 40)}-{i / 8 % 5 + 1:00}-{i % 8 + 1:00}",
                UrunAraclar = p.Araclar.Distinct().Select(a => new UrunArac
                {
                    AracModel = modeller[(a.Marka, a.Model)], BaslangicYili = a.BasYil, BitisYili = a.BitYil, MotorBilgisi = a.Motor
                }).ToList()
            };
            db.Urunler.Add(urun);
            // Her 9 üründen biri kritik, her 40 üründen biri tükenmiş olsun
            int stok = i % 40 == 17 ? 0 : i % 9 == 4 ? rastgele.Next(1, 9) : rastgele.Next(40, 160);
            stokServisi.HareketEkle(urun, stok, "Açılış stoku", tarih: acilis);
        }
        db.SaveChanges();
    }

    private static void BayileriEkle(AppDbContext db)
    {
        IskontoGrubu a = new() { Ad = "A Grubu", IskontoOrani = 20m, Aciklama = "Yüksek hacimli bayiler" },
            b = new() { Ad = "B Grubu", IskontoOrani = 12m, Aciklama = "Düzenli sipariş veren bayiler" },
            c = new() { Ad = "C Grubu", IskontoOrani = 5m, Aciklama = "Yeni bayiler" };
        db.IskontoGruplari.AddRange(a, b, c);

        (string Unvan, string Yetkili, string Sehir, string Telefon, IskontoGrubu Grup, decimal Risk)[] ornekler =
        [
            ("Ege Filtre", "Deniz Kaya", "İzmir", "0232 555 01 01", c, 40_000m),
            ("Marmara Yedek Parça", "Elif Akın", "Bursa", "0224 555 01 02", b, 90_000m),
            ("Başkent Oto", "Cem Yıldız", "Ankara", "0312 555 01 03", b, 80_000m),
            ("Poyraz Otomotiv", "Selin Koç", "İstanbul", "0212 555 01 04", b, 120_000m),
            ("Toros Parça", "Mert Arslan", "Antalya", "0242 555 01 05", c, 35_000m),
            ("Karadeniz Oto", "Ece Çelik", "Samsun", "0362 555 01 06", a, 200_000m),
            ("Güney Motor", "Can Aydın", "Adana", "0322 555 01 07", a, 180_000m),
            ("Anadolu Otomotiv", "Derya Şahin", "Konya", "0332 555 01 08", a, 250_000m)
        ];
        for (int i = 0; i < ornekler.Length; i++)
        {
            var (unvan, yetkili, sehir, telefon, grup, risk) = ornekler[i];
            db.Bayiler.Add(new Bayi
            {
                BayiKodu = $"DEMO-{i + 1:00}", Unvan = unvan, YetkiliKisi = yetkili, Sehir = sehir, Telefon = telefon,
                Eposta = $"bayi{i + 1:00}@example.com", IskontoGrubu = grup, IskontoOrani = grup.IskontoOrani, RiskLimiti = risk
            });
        }
        db.SaveChanges();
    }

    private static void KampanyalariEkle(AppDbContext db)
    {
        DateTime bugun = DateTime.Today;
        Ekle("Kış Bakım Filtre Fırsatı", -10, 20, 15m, "Filtre");
        Ekle("Fren Güvenlik Haftası", -5, 15, 12m, "Fren");
        Ekle("Amortisör Kampanyası", -45, -15, 18m, "Amortisör");
        Ekle("Triger Bakım İndirimi", 7, 30, 20m, "Triger");
        db.SaveChanges();

        void Ekle(string ad, int basGun, int bitGun, decimal oran, string kategori)
        {
            var urunler = db.Urunler.Where(u => u.Kategori!.Ad.Contains(kategori)).ToList();
            if (urunler.Count > 0)
                db.Kampanyalar.Add(new Kampanya
                {
                    Ad = ad, BaslangicTarihi = bugun.AddDays(basGun), BitisTarihi = bugun.AddDays(bitGun), IndirimOrani = oran,
                    KampanyaUrunler = urunler.Select(u => new KampanyaUrun { Urun = u }).ToList()
                });
        }
    }

    /// <summary>Son 30 güne yayılmış örnek siparişler ve tahsilatlar. Gerçek siparişlerle aynı servisten geçer.</summary>
    private static void SiparisleriEkle(AppDbContext db)
    {
        var bayiler = db.Bayiler.OrderBy(b => b.BayiKodu).ToList();
        var urunler = db.Urunler.Where(u => u.Stok >= 40).OrderBy(u => u.Id).ToList();
        if (urunler.Count == 0)
            return;

        var servis = new SiparisServisi(db);
        var risk = new RiskServisi(db);
        var cari = new CariServisi(db);
        var rastgele = new Random(20261204);
        for (int i = 0; i < 45; i++)
        {
            // Eskiden yeniye doğru: ilk siparişler 29 gün önce, son dördü bugün
            int gunOnce = i >= 41 ? 0 : 29 - i * 29 / 41;
            DateTime tarih = DateTime.Today.AddDays(-gunOnce).AddHours(8).AddMinutes(i * 37 % 60);
            if (tarih > DateTime.Now)
                tarih = DateTime.Now;
            var bayi = bayiler[i % bayiler.Count];

            var sepet = new Dictionary<int, int>();
            for (int k = 0; k < 2 + i % 3; k++)
            {
                // Siparişlerin yarısı ilk 12 üründen seçilir ki "en çok satanlar" belli olsun
                var urun = urunler[rastgele.Next(0, k == 0 ? Math.Min(12, urunler.Count) : urunler.Count)];
                sepet[urun.Id] = Math.Min(urun.Stok, rastgele.Next(1, 5));
            }

            try
            {
                var siparis = servis.Kaydet(bayi.Id, sepet, $"DEMO-SP-{i + 1:000}", tarih);
                var durum = i % 15 == 14 ? SiparisDurumu.Iptal
                    : gunOnce > 3 ? SiparisDurumu.TeslimEdildi
                    : gunOnce > 1 ? SiparisDurumu.Kargoda
                    : i % 2 == 0 ? SiparisDurumu.Hazirlaniyor : SiparisDurumu.Alindi;
                servis.DurumDegistir(siparis.Id, durum);
            }
            catch (IslemUyarisi)
            {
                // Bayinin limiti dolduysa borcunun bir kısmını ödesin ve sıradaki siparişe geçilsin
                decimal borc = risk.DurumGetir(bayi).Bakiye;
                if (borc > 0)
                    cari.OdemeKaydet(bayi.Id, Math.Round(borc * 0.6m, 2), OdemeTuru.Havale, "Örnek havale", tarih);
            }
        }

        // Birkaç bayi düzenli ödeme yapmış olsun
        for (int i = 1; i < bayiler.Count; i += 2)
        {
            decimal borc = cari.BakiyeHesapla(bayiler[i].Id);
            if (borc > 0)
                cari.OdemeKaydet(bayiler[i].Id, Math.Round(borc * 0.5m, 2), i % 4 == 1 ? OdemeTuru.Havale : OdemeTuru.KrediKarti,
                    "Örnek tahsilat", DateTime.Today.AddDays(-1).AddHours(15));
        }
    }
}

public sealed record KatalogParcasi(string Kod, string Ad, string Marka, string Kategori, List<string> Oem, decimal Fiyat,
    string? MuadilGrubu, string Kaynak, List<KatalogAraci> Araclar);

public sealed record KatalogAraci(string Marka, string Model, int BasYil, int BitYil, string Motor);
