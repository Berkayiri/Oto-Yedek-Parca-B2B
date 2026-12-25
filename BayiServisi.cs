namespace OtoParcaB2B;

public class BayiServisi(AppDbContext db)
{
    public bool KodKullaniliyor(string kod, int bayiId = 0)
    {
        kod = kod.Trim().ToUpperInvariant();
        return db.Bayiler.Any(b => b.BayiKodu == kod && b.Id != bayiId);
    }

    public void Kaydet(Bayi bilgiler)
    {
        string kod = bilgiler.BayiKodu.Trim().ToUpperInvariant();
        string unvan = bilgiler.Unvan.Trim();
        if (kod.Length is 0 or > 30 || unvan.Length is 0 or > 100)
            throw new IslemUyarisi("Bayi kodu ve unvanı girin. Sınırlar sırasıyla 30 ve 100 karakterdir.");

        decimal iskontoOrani = bilgiler.IskontoOrani;
        if (bilgiler.IskontoGrubuId.HasValue)
        {
            var grup = db.IskontoGruplari.Find(bilgiler.IskontoGrubuId.Value)
                ?? throw new IslemUyarisi("Seçilen iskonto grubu bulunamadı.");
            // Bayi bir iskonto grubuna atandıysa grubun oranı geçerli olur.
            iskontoOrani = grup.IskontoOrani;
        }

        if (iskontoOrani is < 0 or > 50)
            throw new IslemUyarisi("İskonto oranı %0 ile %50 arasında olmalıdır.");

        if (KodKullaniliyor(kod, bilgiler.Id))
            throw new IslemUyarisi("Bu bayi kodu zaten kullanılıyor.");

        var bayi = bilgiler.Id == 0 ? new Bayi() : db.Bayiler.Find(bilgiler.Id)
            ?? throw new IslemUyarisi("Bayi bulunamadı.");

        bayi.BayiKodu = kod;
        bayi.Unvan = unvan;
        bayi.YetkiliKisi = bilgiler.YetkiliKisi.Trim();
        bayi.Telefon = bilgiler.Telefon.Trim();
        bayi.Eposta = bilgiler.Eposta.Trim();
        bayi.Sehir = bilgiler.Sehir.Trim();
        bayi.IskontoGrubuId = bilgiler.IskontoGrubuId;
        bayi.IskontoOrani = iskontoOrani;
        bayi.Aktif = bilgiler.Aktif;

        if (bayi.Id == 0)
            db.Bayiler.Add(bayi);
        db.SaveChanges();
    }

    public void PasifeAl(int bayiId)
    {
        var bayi = db.Bayiler.Find(bayiId) ?? throw new IslemUyarisi("Bayi bulunamadı.");
        bayi.Aktif = false;
        db.SaveChanges();
    }
}
