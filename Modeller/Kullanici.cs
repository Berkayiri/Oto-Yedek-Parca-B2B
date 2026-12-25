using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

public enum KullaniciRolu { Yonetici, Satis, Depo, Muhasebe }

/// <summary>Programa giriş yapabilen personel. Şifrenin kendisi değil, yalnızca özeti (hash) saklanır.</summary>
[Index(nameof(KullaniciAdi), IsUnique = true)]
public class Kullanici
{
    public int Id { get; set; }

    [MaxLength(40)]
    public string KullaniciAdi { get; set; } = "";

    [MaxLength(100)]
    public string AdSoyad { get; set; } = "";

    [MaxLength(200)]
    public string SifreOzeti { get; set; } = "";

    public KullaniciRolu Rol { get; set; }
    public bool Aktif { get; set; } = true;
    public DateTime? SonGiris { get; set; }

    // Üst üste yanlış şifre denemelerinde hesap kısa süre kilitlenir.
    public int HataliGiris { get; set; }
    public DateTime? KilitBitis { get; set; }
}
