using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>Parça grubu. Örnek: Yağ Filtresi, Fren Balatası.</summary>
[Index(nameof(Ad), IsUnique = true)]
public class Kategori
{
    public int Id { get; set; }

    [MaxLength(80)]
    public string Ad { get; set; } = "";
}
