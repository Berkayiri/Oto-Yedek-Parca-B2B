using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B
{
    public class Bayi
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string FirmaAdi { get; set; } = "";

        [MaxLength(50)]
        public string Sehir { get; set; } = "";

        [MaxLength(20)]
        public string Telefon { get; set; } = "";
    }
}