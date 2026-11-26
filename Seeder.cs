namespace OtoParcaB2B
{
    public static class Seeder
    {
        public static void Seed(AppDbContext db)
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
                new Urun { UrunKodu = "VL-0826", Ad = "Debriyaj Seti", Fiyat = 4250m, Stok = 12, Marka = valeo }
            );

            db.Bayiler.AddRange(
                new Bayi { BayiKodu = "DEMO-01", Unvan = "Yılmaz Oto Parça", Sehir = "Aydın", Telefon = "0256 000 00 00" },
                new Bayi { BayiKodu = "DEMO-02", Unvan = "Demir Otomativ", Sehir = "Manisa", Telefon = "0236 000 00 00" }
            );

            db.SaveChanges(); 
        }
    }
}
