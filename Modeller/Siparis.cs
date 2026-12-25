using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

public enum SiparisDurumu { Alindi, Hazirlaniyor, Kargoda, TeslimEdildi, Iptal }

[Index(nameof(SiparisNo), IsUnique = true)]
public class Siparis
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string SiparisNo { get; set; } = "";

    public int BayiId { get; set; }
    public Bayi Bayi { get; set; } = null!;
    public DateTime Tarih { get; set; }
    [ConcurrencyCheck]
    public SiparisDurumu Durum { get; set; }

    // KDV hariç toplam
    [Precision(18, 2)]
    public decimal AraToplam { get; set; }

    [Precision(18, 2)]
    public decimal KdvTutari { get; set; }

    [MaxLength(300)]
    public string Notlar { get; set; } = "";

    [MaxLength(50)]
    public string KargoFirmasi { get; set; } = "";

    [MaxLength(50)]
    public string KargoTakipNo { get; set; } = "";

    // Siparişi giren kullanıcının adı
    [MaxLength(40)]
    public string Kaydeden { get; set; } = "";

    // Ödenecek tutar = AraToplam + KdvTutari
    [Precision(18, 2)]
    public decimal ToplamTutar { get; set; }

    public List<SiparisKalemi> Kalemler { get; set; } = [];
}
