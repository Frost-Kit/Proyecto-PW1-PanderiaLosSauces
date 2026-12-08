using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PanaderiaLosSauces.Models
{
    public class DetalleVenta
    {

        [Key]
        public int Id { get; set; }

        public int VentaId { get; set; }

        public int ProductoId { get; set; }

        public int LoteProductoId { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioUnitario { get; set; }

        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        // Propiedades de navegación
        public virtual Venta Venta { get; set; } = null!;

        public virtual Producto Producto { get; set; } = null!;

        public virtual LoteProducto LoteProducto { get; set; } = null!;

        // Método para calcular el subtotal
        public decimal CalcularSubtotal()
        {
            Subtotal = Cantidad * PrecioUnitario;

            return Subtotal;
        }
    }
}
