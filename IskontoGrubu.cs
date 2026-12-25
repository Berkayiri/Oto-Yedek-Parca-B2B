using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>
/// Bayilerin bağlı olabileceği iskonto grubu (örn. A, B, C grubu).
/// </summary>
[Index(nameof(Ad), IsUnique = true)]
public class IskontoGrubu
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Ad { get; set; } = "";

    [Precision(5, 2)]
    public decimal IskontoOrani { get; set; }

    [MaxLength(200)]
    public string Aciklama { get; set; } = "";

    public List<Bayi> Bayiler { get; set; } = [];
}
