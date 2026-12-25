namespace OtoParcaB2B;

/// <summary>
/// İskonto grupları için ekleme, güncelleme, silme ve doğrulama işlemlerini yöneten servis.
/// </summary>
public class IskontoGrubuServisi(AppDbContext db)
{
    public void Kaydet(IskontoGrubu bilgiler)
    {
        // Doğrulama: Grup adı boş olamaz ve en fazla 50 karakter olabilir.
        string ad = bilgiler.Ad.Trim();
        if (ad.Length is 0 or > 50)
            throw new IslemUyarisi("İskonto grubu adı boş olamaz ve en fazla 50 karakter olabilir.");

        // Doğrulama: İskonto oranı negatif olamaz ve %50'yi geçemez.
        if (bilgiler.IskontoOrani is < 0 or > 50)
            throw new IslemUyarisi("İskonto oranı %0 ile %50 arasında olmalıdır.");

        string aciklama = bilgiler.Aciklama.Trim();
        if (aciklama.Length > 200)
            throw new IslemUyarisi("Açıklama en fazla 200 karakter olabilir.");

        // Doğrulama: Aynı isimde başka bir iskonto grubu olmamalı.
        if (db.IskontoGruplari.Any(g => g.Ad == ad && g.Id != bilgiler.Id))
            throw new IslemUyarisi("Bu isimde bir iskonto grubu zaten kayıtlı.");

        var grup = bilgiler.Id == 0
            ? new IskontoGrubu()
            : db.IskontoGruplari.Find(bilgiler.Id) ?? throw new IslemUyarisi("İskonto grubu bulunamadı.");

        grup.Ad = ad;
        grup.IskontoOrani = bilgiler.IskontoOrani;
        grup.Aciklama = aciklama;

        if (grup.Id == 0)
            db.IskontoGruplari.Add(grup);

        // Bu gruba bağlı bayilerin IskontoOrani alanını da güncel tutuyoruz.
        if (grup.Id != 0)
        {
            foreach (var bayi in db.Bayiler.Where(b => b.IskontoGrubuId == grup.Id))
                bayi.IskontoOrani = grup.IskontoOrani;
        }

        db.SaveChanges();
    }

    public void Sil(int grupId)
    {
        var grup = db.IskontoGruplari.Find(grupId)
            ?? throw new IslemUyarisi("Silinecek iskonto grubu bulunamadı.");

        // Gruba bağlı bayilerin grup bağlantısını kaldırıyoruz (silme engellenmez).
        foreach (var bayi in db.Bayiler.Where(b => b.IskontoGrubuId == grupId))
            bayi.IskontoGrubuId = null;

        db.IskontoGruplari.Remove(grup);
        db.SaveChanges();
    }
}
