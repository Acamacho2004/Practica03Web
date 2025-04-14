using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Practica03_G5_API.Models
{
    public class Principal
    {
        [Key]
        public long Id_Compra { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,5)")]
        public decimal Precio { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,5)")]
        public decimal Saldo { get; set; }

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(100)]
        public string Estado { get; set; }
    }
}
