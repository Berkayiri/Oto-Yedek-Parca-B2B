using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>
/// Belirli tarih aralığında seçili ürünlere ek indirim uygulayan kampanya tanımı.
/// </summary>
public class Kampanya
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Ad { get; set; } = "";

    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }

    [Precision(5, 2)]
    public decimal IndirimOrani { get; set; }

    public bool Aktif { get; set; } = true;

    // Çoktan-çoğa ilişki: bir kampanya birden fazla ürüne bağlanabilir.
    public List<KampanyaUrun> KampanyaUrunler { get; set; } = [];
}
