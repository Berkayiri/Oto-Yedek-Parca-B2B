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

        if (bilgiler.RiskLimiti < 0)
            throw new IslemUyarisi("Risk limiti negatif olamaz.");
        string vergiNo = bilgiler.VergiNo.Trim();
        if (vergiNo.Length > 0 && !FirmaServisi.VergiNoGecerli(vergiNo))
            throw new IslemUyarisi("Vergi numarası 10, T.C. kimlik numarası 11 rakam olmalıdır.");

        var bayi = bilgiler.Id == 0 ? new Bayi() : db.Bayiler.Find(bilgiler.Id)
            ?? throw new IslemUyarisi("Bayi bulunamadı.");

        // Satış personeli limit ve iskontoyu değiştiremez. Yeni bayide ayarlardaki varsayılan limit kullanılır.
        if (!Oturum.RiskDegistirebilir)
        {
            bool yeni = bayi.Id == 0;
            bilgiler.RiskLimiti = yeni ? new FirmaServisi(db).Getir().VarsayilanRiskLimiti : bayi.RiskLimiti;
            bilgiler.IskontoGrubuId = bayi.IskontoGrubuId;
            iskontoOrani = bayi.IskontoOrani;
        }
        if (bayi.Id != 0 && bayi.RiskLimiti != bilgiler.RiskLimiti)
            IslemGecmisi.Ekle(db, "Risk", $"{kod} risk limiti {bayi.RiskLimiti:N2} ₺ → {bilgiler.RiskLimiti:N2} ₺");

        bayi.BayiKodu = kod;
        bayi.Unvan = unvan;
        bayi.YetkiliKisi = bilgiler.YetkiliKisi.Trim();
        bayi.Telefon = bilgiler.Telefon.Trim();
        bayi.Eposta = bilgiler.Eposta.Trim();
        bayi.Sehir = bilgiler.Sehir.Trim();
        bayi.VergiDairesi = bilgiler.VergiDairesi.Trim();
        bayi.VergiNo = vergiNo;
        bayi.Adres = bilgiler.Adres.Trim();
        bayi.RiskLimiti = bilgiler.RiskLimiti;
        bayi.IskontoGrubuId = bilgiler.IskontoGrubuId;
        bayi.IskontoOrani = iskontoOrani;
        bayi.Aktif = bilgiler.Aktif;

        if (bayi.Id == 0)
        {
            db.Bayiler.Add(bayi);
            IslemGecmisi.Ekle(db, "Bayi", $"{kod} · {unvan} eklendi.");
        }
        db.SaveChanges();
    }

    public void PasifeAl(int bayiId)
    {
        var bayi = db.Bayiler.Find(bayiId) ?? throw new IslemUyarisi("Bayi bulunamadı.");
        bayi.Aktif = false;
        IslemGecmisi.Ekle(db, "Bayi", $"{bayi.BayiKodu} · {bayi.Unvan} pasife alındı.");
        db.SaveChanges();
    }
}
