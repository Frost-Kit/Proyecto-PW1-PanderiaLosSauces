using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PanaderiaLosSauces.Models
{
    public class Venta
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime FechaVenta { get; set; } = DateTime.UtcNow;

        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public int ClienteId { get; set; }

        public int PersonalId { get; set; }

        //[Required]
        [StringLength(450)]
        public string? UsuarioId { get; set; }

        [Required, Range(1, 5)]
        public byte Estado { get; set; } = 1;

        // Propiedades de navegación
        public virtual Cliente Cliente { get; set; } = null!;

        public virtual Personal Personal { get; set; } = null!;

        public virtual ICollection<DetalleVenta> DetallesVenta
        { get; set; } = new HashSet<DetalleVenta>();

        // Método para calcular el total
        public decimal CalcularTotal()
        {
            Total = DetallesVenta.Sum(d => d.CalcularSubtotal());

            return Total;
        }
    }
}
