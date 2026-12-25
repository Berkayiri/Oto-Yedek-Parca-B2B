using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>
/// Bir araç markasına bağlı araç modeli (örn. Golf, Focus, Clio).
/// </summary>
[Index(nameof(AracMarkaId), nameof(Ad), IsUnique = true)]
public class AracModel
{
    public int Id { get; set; }

    public int AracMarkaId { get; set; }
    public AracMarka AracMarka { get; set; } = null!;

    [MaxLength(60)]
    public string Ad { get; set; } = "";

    public List<UrunArac> UrunAraclar { get; set; } = [];
}
