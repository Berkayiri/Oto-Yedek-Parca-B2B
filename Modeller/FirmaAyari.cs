using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>Programı kullanan toptancının bilgileri. Tabloda tek satır bulunur ve çıktılarda kullanılır.</summary>
public class FirmaAyari
{
    public int Id { get; set; }

    [MaxLength(150)]
    public string FirmaAdi { get; set; } = "";
    [MaxLength(80)]
    public string VergiDairesi { get; set; } = "";
    [MaxLength(11)]
    public string VergiNo { get; set; } = "";
    [MaxLength(20)]
    public string Telefon { get; set; } = "";
    [MaxLength(120)]
    public string Eposta { get; set; } = "";
    [MaxLength(300)]
    public string Adres { get; set; } = "";

    // Yeni bayi ve ürün formlarında hazır gelen değerler
    [Precision(18, 2)]
    public decimal VarsayilanRiskLimiti { get; set; } = 50000m;
    [Precision(5, 2)]
    public decimal VarsayilanKdvOrani { get; set; } = 20m;
}
