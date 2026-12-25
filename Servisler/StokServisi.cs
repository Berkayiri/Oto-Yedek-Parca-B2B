namespace OtoParcaB2B;

public class StokServisi(AppDbContext db)
{
    public void MalKabul(int urunId, int miktar, string aciklama)
    {
        aciklama = aciklama.Trim();
        if (miktar <= 0 || aciklama.Length is 0 or > 200)
            throw new IslemUyarisi("Pozitif bir miktar ve en fazla 200 karakterlik bir açıklama girin.");

        var urun = db.Urunler.Find(urunId) ?? throw new IslemUyarisi("Ürün bulunamadı.");
        if (urun.Stok > int.MaxValue - miktar)
            throw new IslemUyarisi("Yeni stok miktarı izin verilen sınırı aşıyor.");

        HareketEkle(urun, miktar, aciklama);
        IslemGecmisi.Ekle(db, "Stok", $"{urun.UrunKodu} için {miktar} adet mal kabulü yapıldı.");
        db.SaveChanges();
    }

    internal void HareketEkle(Urun urun, int fark, string aciklama, Siparis? siparis = null, DateTime? tarih = null)
    {
        if (fark == 0)
            return;

        urun.Stok += fark;
        db.StokHareketleri.Add(new StokHareketi
        {
            Urun = urun, Tarih = tarih ?? DateTime.Now,
            HareketTipi = fark > 0 ? StokHareketTipi.Giris : StokHareketTipi.Cikis,
            Miktar = Math.Abs(fark), Aciklama = aciklama, Siparis = siparis
        });
    }
}
