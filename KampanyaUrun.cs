using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Kampanya ile Urun arasındaki çoktan-çoğa (many-to-many) ilişkiyi kuran ara tablo.
/// </summary>
[Index(nameof(KampanyaId), nameof(UrunId), IsUnique = true)]
public class KampanyaUrun
{
    public int Id { get; set; }

    public int KampanyaId { get; set; }
    public Kampanya Kampanya { get; set; } = null!;

    public int UrunId { get; set; }
    public Urun Urun { get; set; } = null!;
}
