using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

public enum StokHareketTipi { Giris, Cikis }

[Index(nameof(UrunId), nameof(Tarih))]
public class StokHareketi
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public Urun Urun { get; set; } = null!;
    public DateTime Tarih { get; set; }
    public StokHareketTipi HareketTipi { get; set; }
    public int Miktar { get; set; }

    [MaxLength(200)]
    public string Aciklama { get; set; } = "";

    public int? SiparisId { get; set; }
    public Siparis? Siparis { get; set; }
}
