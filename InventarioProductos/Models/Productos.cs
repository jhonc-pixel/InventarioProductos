using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioProductos.Models
{
    /// <summary>
    /// Entidad que Entity Framework mapea a la tabla "Productos" (Code First).
    /// </summary>
    [Table("Productos")]
    public class Productos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Autoincremental
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Producto { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }
    }
}
