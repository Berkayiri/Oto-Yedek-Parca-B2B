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

        // Orijinal üretici parça numarası (OEM No) — arama ve muadil eşleştirmede kullanılır.
        [MaxLength(40)]
        public string OemNo { get; set; } = "";

        // Aynı parçanın diğer OEM numaraları (virgülle ayrılır). Aramada kullanılır.
        [MaxLength(500)]
        public string DigerOemNolar { get; set; } = "";

        // Opsiyonel muadil grup kodu: aynı OEM no veya aynı MuadilGrupKodu'na sahip ürünler birbirinin muadilidir.
        [MaxLength(40)]
        public string? MuadilGrupKodu { get; set; }

        // Ürün görselinin göreli dosya yolu (örn. Resources\Gorseller\BSH-1457.png).
        [MaxLength(260)]
        public string? GorselYolu { get; set; }

        [Precision(18, 2)]
        public decimal Fiyat { get; set; }

        // Fiyatlar KDV hariçtir. KDV, sipariş satırında bu orana göre eklenir.
        [Precision(5, 2)]
        public decimal KdvOrani { get; set; } = 20m;

        // Stok bu sayının altına düşerse ürün "kritik" sayılır.
        public int KritikStok { get; set; } = 10;

        // Depodaki yeri. Örnek: A-03-12
        [MaxLength(20)]
        public string RafNo { get; set; } = "";

        public int? KategoriId { get; set; }
        public Kategori? Kategori { get; set; }

        [ConcurrencyCheck]
        public int Stok { get; set; }

        public int MarkaId { get; set; }
        public Marka? Marka { get; set; }

        public List<UrunArac> UrunAraclar { get; set; } = [];
    }
}
