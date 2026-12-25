using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B;

/// <summary>Kim, ne zaman, ne yaptı? Önemli işlemlerin geçmişi.</summary>
[Index(nameof(Tarih))]
public class IslemKaydi
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    [MaxLength(40)]
    public string KullaniciAdi { get; set; } = "";
    [MaxLength(40)]
    public string Konu { get; set; } = "";
    [MaxLength(300)]
    public string Aciklama { get; set; } = "";
}
