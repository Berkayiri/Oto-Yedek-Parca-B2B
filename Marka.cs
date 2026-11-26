using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace OtoParcaB2B
{
    public class Marka
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string Ad { get; set; } = "";
    }
}