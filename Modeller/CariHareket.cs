using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

public enum CariHareketTipi { Borc, Alacak }
public enum OdemeTuru { Nakit, Havale, KrediKarti, Cek }

[Index(nameof(BayiId), nameof(Tarih))]
[Index(nameof(SiparisId), nameof(Tip), IsUnique = true)]
public class CariHareket
{
    public int Id { get; set; }
    public int BayiId { get; set; }
    public Bayi Bayi { get; set; } = null!;
    public DateTime Tarih { get; set; }
    public CariHareketTipi Tip { get; set; }

    [Precision(18, 2)]
    public decimal Tutar { get; set; }

    [MaxLength(200)]
    public string Aciklama { get; set; } = "";

    public int? SiparisId { get; set; }
    public Siparis? Siparis { get; set; }
    public OdemeTuru? OdemeTuru { get; set; }
}
