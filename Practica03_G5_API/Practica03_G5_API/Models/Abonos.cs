using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Practica03_G5_API.Models
{
    public class Abonos
    {
        [Key]
        public long Id_Abono { get; set; }

        [Required]
        public long Id_Compra { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Required]
        public DateTime Fecha { get; set; }


        [ForeignKey("Id_Compra")]
        public virtual Principal Principal { get; set; }

    }
}
