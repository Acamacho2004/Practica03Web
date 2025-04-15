using System.ComponentModel.DataAnnotations;

namespace Practica03_G5.Models
{
    public class AbonoDTO
    {
        [Required]
        public long Id_Compra { get; set; }

        [Required]
        public decimal Monto { get; set; }
    }
} 