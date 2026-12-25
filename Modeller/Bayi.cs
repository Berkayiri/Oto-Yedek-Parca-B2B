using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

[Index(nameof(BayiKodu), IsUnique = true)]
public class Bayi
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string BayiKodu { get; set; } = "";

    [MaxLength(100)]
    public string Unvan { get; set; } = "";

    [MaxLength(100)]
    public string YetkiliKisi { get; set; } = "";

    [MaxLength(20)]
    public string Telefon { get; set; } = "";

    [MaxLength(120)]
    public string Eposta { get; set; } = "";

    [MaxLength(50)]
    public string Sehir { get; set; } = "";

    [MaxLength(80)]
    public string VergiDairesi { get; set; } = "";

    [MaxLength(11)]
    public string VergiNo { get; set; } = "";

    [MaxLength(300)]
    public string Adres { get; set; } = "";

    // Bayinin en fazla ne kadar borçlanabileceği. Sipariş kaydedilirken otomatik kontrol edilir.
    [Precision(18, 2)]
    public decimal RiskLimiti { get; set; }

    [Precision(5, 2)]
    public decimal IskontoOrani { get; set; }

    // Bayinin bağlı olduğu iskonto grubu (opsiyonel FK).
    public int? IskontoGrubuId { get; set; }
    public IskontoGrubu? IskontoGrubu { get; set; }

    public bool Aktif { get; set; } = true;
}
