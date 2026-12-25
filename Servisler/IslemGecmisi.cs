namespace OtoParcaB2B;

/// <summary>Önemli işlemleri "kim, ne zaman, ne yaptı" şeklinde kaydeder.</summary>
public static class IslemGecmisi
{
    // Kayıt, asıl işlemle aynı SaveChanges içinde yazılır. İşlem başarısızsa geçmişe de yazılmaz.
    public static void Ekle(AppDbContext db, string konu, string aciklama) =>
        db.IslemKayitlari.Add(new IslemKaydi
        {
            Tarih = DateTime.Now,
            KullaniciAdi = Oturum.KullaniciAdi,
            Konu = konu,
            Aciklama = aciklama.Length > 300 ? aciklama[..300] : aciklama
        });
}
