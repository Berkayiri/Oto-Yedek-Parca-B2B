using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

[Index(nameof(SiparisId), nameof(UrunId), IsUnique = true)]
public class SiparisKalemi
{
    public int Id { get; set; }
    public int SiparisId { get; set; }
    public Siparis Siparis { get; set; } = null!;
    public int UrunId { get; set; }
    public Urun Urun { get; set; } = null!;
    public int Adet { get; set; }

    [Precision(18, 2)]
    public decimal BirimFiyat { get; set; }

    [Precision(5, 2)]
    public decimal IskontoOrani { get; set; }

    // KDV hariç satır tutarı
    [Precision(18, 2)]
    public decimal NetTutar { get; set; }

    [Precision(5, 2)]
    public decimal KdvOrani { get; set; }

    [Precision(18, 2)]
    public decimal KdvTutari { get; set; }

    // Teslimden sonra bayinin geri gönderdiği adet
    [ConcurrencyCheck]
    public int IadeAdedi { get; set; }
}
