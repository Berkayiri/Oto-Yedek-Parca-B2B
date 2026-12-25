using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Ürün kaydetme, silme, arama ve Excel'den toplu yükleme işlemleri.</summary>
public class UrunServisi(AppDbContext db)
{
    /// <summary>
    /// Aranan metni parça kodu, ad, OEM no ve markada arar. Kod ve OEM aramasında boşluk, tire ve
    /// nokta dikkate alınmaz: "03N 115 562" yazan da "03N115562" yazan da aynı parçayı bulur.
    /// </summary>
    public static IQueryable<Urun> Ara(IQueryable<Urun> sorgu, string aranan)
    {
        aranan = aranan.Trim();
        if (aranan.Length == 0)
            return sorgu;
        string sade = Sadelestir(aranan);
        return sorgu.Where(u =>
            u.Ad.Contains(aranan) ||
            u.Marka!.Ad.Contains(aranan) ||
            (sade.Length > 0 && (
                u.UrunKodu.Replace(" ", "").Replace("-", "").Replace(".", "").Contains(sade) ||
                u.OemNo.Replace(" ", "").Replace("-", "").Replace(".", "").Contains(sade) ||
                u.DigerOemNolar.Replace(" ", "").Replace("-", "").Replace(".", "").Contains(sade))));
    }

    public static string Sadelestir(string metin) =>
        string.Concat(metin.Where(c => c is not (' ' or '-' or '.'))).ToUpperInvariant();

    /// <summary>
    /// Ürünü ve uyumlu araçlarını kaydeder. Yazılan marka veya kategori kayıtlı değilse kendisi oluşturur.
    /// </summary>
    public void Kaydet(Urun bilgiler, int ilkStok, string markaAdi, string kategoriAdi)
    {
        if (!Oturum.UrunDuzenleyebilir)
            throw new IslemUyarisi("Ürün düzenleme yetkiniz yok.");

        string kod = bilgiler.UrunKodu.Trim();
        string ad = bilgiler.Ad.Trim();
        if (kod.Length is 0 or > 30)
            throw new IslemUyarisi("Parça kodunu girin (en fazla 30 karakter).");
        if (ad.Length is 0 or > 150)
            throw new IslemUyarisi("Ürün adını girin (en fazla 150 karakter).");
        if (bilgiler.Fiyat < 0 || bilgiler.Stok < 0 || bilgiler.KritikStok < 0)
            throw new IslemUyarisi("Fiyat ve stok negatif olamaz.");
        if (bilgiler.KdvOrani is < 0 or > 100)
            throw new IslemUyarisi("KDV oranı %0 ile %100 arasında olmalıdır.");
        markaAdi = markaAdi.Trim();
        kategoriAdi = kategoriAdi.Trim();
        if (markaAdi.Length is 0 or > 50)
            throw new IslemUyarisi("Bir marka seçin veya yazın.");
        if (db.Urunler.Any(u => u.UrunKodu == kod && u.Id != bilgiler.Id))
            throw new IslemUyarisi("Bu parça kodu zaten kullanılıyor.");

        bool yeni = bilgiler.Id == 0;
        var urun = yeni ? new Urun() : db.Urunler.Include(u => u.UrunAraclar).SingleOrDefault(u => u.Id == bilgiler.Id)
            ?? throw new IslemUyarisi("Ürün bulunamadı. Daha önce silinmiş olabilir.");
        if (!yeni && urun.Stok != ilkStok && bilgiler.Stok != ilkStok)
            throw new IslemUyarisi("Stok başka bir işlemde değişti. Formu yeniden açıp güncel stoku kontrol edin.");
        if (!yeni && urun.Fiyat != bilgiler.Fiyat)
            IslemGecmisi.Ekle(db, "Fiyat", $"{kod} fiyatı {urun.Fiyat:N2} ₺ → {bilgiler.Fiyat:N2} ₺");

        urun.UrunKodu = kod;
        urun.Ad = ad;
        urun.OemNo = bilgiler.OemNo.Trim();
        urun.DigerOemNolar = bilgiler.DigerOemNolar.Trim();
        urun.MuadilGrupKodu = string.IsNullOrWhiteSpace(bilgiler.MuadilGrupKodu) ? null : bilgiler.MuadilGrupKodu.Trim();
        urun.GorselYolu = bilgiler.GorselYolu;
        urun.Fiyat = bilgiler.Fiyat;
        urun.KdvOrani = bilgiler.KdvOrani;
        urun.KritikStok = bilgiler.KritikStok;
        urun.RafNo = bilgiler.RafNo.Trim();
        urun.Marka = db.Markalar.FirstOrDefault(m => m.Ad == markaAdi) ?? new Marka { Ad = markaAdi };
        urun.KategoriId = null;
        urun.Kategori = kategoriAdi.Length == 0 ? null
            : db.Kategoriler.FirstOrDefault(k => k.Ad == kategoriAdi) ?? new Kategori { Ad = kategoriAdi };

        // Uyumlu araç listesini yenisiyle değiştir
        db.UrunAraclar.RemoveRange(urun.UrunAraclar);
        urun.UrunAraclar = [.. bilgiler.UrunAraclar];
        if (yeni)
        {
            db.Urunler.Add(urun);
            IslemGecmisi.Ekle(db, "Ürün", $"{kod} · {ad} eklendi.");
        }
        if (bilgiler.Stok != ilkStok)
            new StokServisi(db).HareketEkle(urun, bilgiler.Stok - ilkStok, yeni ? "Ürün açılış stoku" : "Katalog stok düzeltmesi");
        db.SaveChanges();
    }

    public void Sil(int urunId)
    {
        if (!Oturum.UrunDuzenleyebilir)
            throw new IslemUyarisi("Ürün silme yetkiniz yok.");
        var urun = db.Urunler.Find(urunId) ?? throw new IslemUyarisi("Ürün bulunamadı. Daha önce silinmiş olabilir.");
        if (db.StokHareketleri.Any(h => h.UrunId == urunId) || db.SiparisKalemleri.Any(k => k.UrunId == urunId))
            throw new IslemUyarisi("Bu ürünün sipariş veya stok geçmişi var, silinemez.");
        db.Urunler.Remove(urun);
        IslemGecmisi.Ekle(db, "Ürün", $"{urun.UrunKodu} · {urun.Ad} silindi.");
        db.SaveChanges();
    }

    /// <summary>
    /// Excel'den okunan satırları kaydeder. Parça kodu varsa ürünü günceller, yoksa ekler.
    /// Eksik marka ve kategorileri kendisi oluşturur. Bir satır bile hatalıysa hiçbir şey kaydedilmez.
    /// </summary>
    public (int Eklenen, int Guncellenen) TopluKaydet(IReadOnlyList<UrunSatiri> satirlar)
    {
        if (!Oturum.UrunDuzenleyebilir)
            throw new IslemUyarisi("Ürün yükleme yetkiniz yok.");
        if (satirlar.Count == 0)
            throw new IslemUyarisi("Dosyada ürün satırı bulunamadı.");
        var tekrar = satirlar.GroupBy(s => s.Kod, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (tekrar != null)
            throw new IslemUyarisi($"{tekrar.Key} kodu dosyada birden fazla kez geçiyor.");

        var markalar = db.Markalar.ToList().ToDictionary(m => m.Ad, StringComparer.CurrentCultureIgnoreCase);
        var kategoriler = db.Kategoriler.ToList().ToDictionary(k => k.Ad, StringComparer.CurrentCultureIgnoreCase);
        var urunler = db.Urunler.ToList().ToDictionary(u => u.UrunKodu, StringComparer.OrdinalIgnoreCase);
        var stokServisi = new StokServisi(db);
        int eklenen = 0;

        foreach (var s in satirlar)
        {
            void Hata(string mesaj) => throw new IslemUyarisi($"Excel satır {s.SatirNo}: {mesaj}");
            if (s.Kod.Length > 30) Hata("Parça kodu 30 karakterden uzun.");
            if (s.Ad.Length is 0 or > 150) Hata("Ürün adı boş veya çok uzun.");
            if (s.Marka.Length is 0 or > 50) Hata("Marka boş veya çok uzun.");
            if (s.Kategori.Length > 80 || s.Oem.Length > 40 || s.RafNo.Length > 20) Hata("Kategori, OEM no veya raf no çok uzun.");
            if (s.Fiyat < 0) Hata("Liste fiyatı boş veya negatif.");
            if (s.Kdv is < 0 or > 100) Hata("KDV oranı geçersiz.");
            if (s.Stok is < 0 or > 10_000_000 || s.KritikStok is < 0 or > 10_000_000) Hata("Stok geçersiz.");
            if ((s.Stok ?? 0) % 1 != 0 || (s.KritikStok ?? 0) % 1 != 0) Hata("Stok tam sayı olmalıdır.");

            if (!markalar.TryGetValue(s.Marka, out var marka))
                db.Markalar.Add(markalar[s.Marka] = marka = new Marka { Ad = s.Marka });
            Kategori? kategori = null;
            if (s.Kategori.Length > 0 && !kategoriler.TryGetValue(s.Kategori, out kategori))
                db.Kategoriler.Add(kategoriler[s.Kategori] = kategori = new Kategori { Ad = s.Kategori });

            if (!urunler.TryGetValue(s.Kod, out var urun))
            {
                urun = new Urun { UrunKodu = s.Kod };
                db.Urunler.Add(urun);
                eklenen++;
            }
            urun.Ad = s.Ad;
            urun.Marka = marka;
            urun.Fiyat = Math.Round(s.Fiyat, 2, MidpointRounding.AwayFromZero);
            // Excel'de boş bırakılan alanlar mevcut bilgiyi silmez
            if (kategori != null) urun.Kategori = kategori;
            if (s.Oem.Length > 0) urun.OemNo = s.Oem;
            if (s.RafNo.Length > 0) urun.RafNo = s.RafNo;
            if (s.Kdv.HasValue) urun.KdvOrani = s.Kdv.Value;
            if (s.KritikStok.HasValue) urun.KritikStok = (int)s.KritikStok.Value;
            if (s.Stok.HasValue) stokServisi.HareketEkle(urun, (int)s.Stok.Value - urun.Stok, "Excel ile stok güncelleme");
        }

        IslemGecmisi.Ekle(db, "Ürün", $"Excel'den {eklenen} ürün eklendi, {satirlar.Count - eklenen} ürün güncellendi.");
        db.SaveChanges();
        return (eklenen, satirlar.Count - eklenen);
    }
}
