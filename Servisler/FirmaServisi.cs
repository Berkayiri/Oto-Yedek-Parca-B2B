namespace OtoParcaB2B;

/// <summary>Firma bilgilerini okur ve kaydeder.</summary>
public class FirmaServisi(AppDbContext db)
{
    public FirmaAyari Getir() => db.FirmaAyarlari.FirstOrDefault() ?? new FirmaAyari();

    public void Kaydet(FirmaAyari bilgiler)
    {
        if (string.IsNullOrWhiteSpace(bilgiler.FirmaAdi))
            throw new IslemUyarisi("Firma adını girin.");
        string vergiNo = bilgiler.VergiNo.Trim();
        if (vergiNo.Length > 0 && !VergiNoGecerli(vergiNo))
            throw new IslemUyarisi("Vergi numarası 10, T.C. kimlik numarası 11 rakam olmalıdır.");
        if (bilgiler.VarsayilanRiskLimiti < 0 || bilgiler.VarsayilanKdvOrani is < 0 or > 100)
            throw new IslemUyarisi("Varsayılan risk limiti ve KDV oranını kontrol edin.");

        var kayit = db.FirmaAyarlari.FirstOrDefault();
        if (kayit == null)
            db.FirmaAyarlari.Add(kayit = new FirmaAyari());
        kayit.FirmaAdi = bilgiler.FirmaAdi.Trim();
        kayit.VergiDairesi = bilgiler.VergiDairesi.Trim();
        kayit.VergiNo = vergiNo;
        kayit.Telefon = bilgiler.Telefon.Trim();
        kayit.Eposta = bilgiler.Eposta.Trim();
        kayit.Adres = bilgiler.Adres.Trim();
        kayit.VarsayilanRiskLimiti = bilgiler.VarsayilanRiskLimiti;
        kayit.VarsayilanKdvOrani = bilgiler.VarsayilanKdvOrani;
        IslemGecmisi.Ekle(db, "Ayarlar", "Firma bilgileri güncellendi.");
        db.SaveChanges();
    }

    public static bool VergiNoGecerli(string no) => no.Length is 10 or 11 && no.All(char.IsAsciiDigit);
}
