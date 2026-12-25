using System.Security.Cryptography;

namespace OtoParcaB2B;

/// <summary>
/// Şifreleri geri döndürülemez bir özete çevirir (PBKDF2 yöntemi).
/// Böylece veritabanını gören biri şifreleri okuyamaz.
/// </summary>
public static class SifreServisi
{
    public const int EnAzUzunluk = 8;
    private const int TekrarSayisi = 210_000;

    public static string OzetOlustur(string sifre)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, TekrarSayisi, HashAlgorithmName.SHA256, 32);
        return $"{TekrarSayisi}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(ozet)}";
    }

    public static bool Dogrula(string sifre, string kayitliOzet)
    {
        string[] parcalar = kayitliOzet.Split('.');
        if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out int tekrar))
            return false;
        byte[] beklenen = Convert.FromBase64String(parcalar[2]);
        byte[] gelen = Rfc2898DeriveBytes.Pbkdf2(sifre, Convert.FromBase64String(parcalar[1]),
            tekrar, HashAlgorithmName.SHA256, beklenen.Length);
        return CryptographicOperations.FixedTimeEquals(beklenen, gelen);
    }

    public static void KurallariKontrolEt(string sifre)
    {
        if (sifre.Length < EnAzUzunluk || !sifre.Any(char.IsLetter) || !sifre.Any(char.IsDigit))
            throw new IslemUyarisi($"Şifre en az {EnAzUzunluk} karakter olmalı, harf ve rakam içermelidir.");
    }
}
