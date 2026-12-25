using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>
/// Urun ile AracModel arasındaki çoktan-çoğa ilişkiyi yıl aralığı ve motor bilgisiyle kuran ara tablo.
/// Hangi parçanın hangi marka/model/yıl/motor seçeneğine uyduğunu saklar.
/// </summary>
[Index(nameof(UrunId), nameof(AracModelId), nameof(BaslangicYili), nameof(BitisYili), nameof(MotorBilgisi), IsUnique = true)]
public class UrunArac
{
    public int Id { get; set; }

    public int UrunId { get; set; }
    public Urun Urun { get; set; } = null!;

    public int AracModelId { get; set; }
    public AracModel AracModel { get; set; } = null!;

    public int BaslangicYili { get; set; }
    public int BitisYili { get; set; }

    [MaxLength(60)]
    public string MotorBilgisi { get; set; } = "";
}
