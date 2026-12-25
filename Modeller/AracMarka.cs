using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>
/// Parçaların uyumlu olduğu araç markaları (örn. Volkswagen, Ford, Renault).
/// </summary>
[Index(nameof(Ad), IsUnique = true)]
public class AracMarka
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Ad { get; set; } = "";

    public List<AracModel> Modeller { get; set; } = [];
}
