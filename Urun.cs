using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B
{
    public class Urun
    {
        public int Id { get; set; }

        [MaxLength(30)]
        public string UrunKodu { get; set; } = "";

        [MaxLength(150)]
        public string Ad { get; set; } = "";
            
        [Precision(18, 2)]
        public decimal Fiyat { get; set; }

        [ConcurrencyCheck]
        public int Stok { get; set; }

        public int MarkaId { get; set; }
        public Marka? Marka { get; set; }
    }
}
