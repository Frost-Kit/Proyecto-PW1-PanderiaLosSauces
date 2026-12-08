using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Compra
{
    public int Id { get; set; }

    [Required]
    public DateTime FechaCompra { get; set; } = DateTime.UtcNow;

    [Range(0, 99999999.99, ErrorMessage = "El total no puede ser negativo.")]
    public decimal Total { get; set; }

    // Claves Foráneas (FK)
    [Required]
    public int ProveedorId { get; set; }

    // Para aumentar en un futuro si es que se implementa el identity
    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [Required]
    public int PersonalId { get; set; }

    // 1 = Activo/Completada, 0 = Anulada
    public byte Estado { get; set; } = 1;

    // Propiedades de Navegación hacia los Padres (N:1)
    public virtual Proveedor Proveedor { get; set; } = null!;
    public virtual Personal Personal { get; set; } = null!;

    // Propiedad de Navegación hacia los Hijos (1:N)
    public virtual ICollection<DetalleCompra> DetallesCompra { get; set; } = new HashSet<DetalleCompra>();

    // Método definido en el diagrama de clases
    public decimal CalcularTotal()
    {
        return DetallesCompra.Sum(d => d.CalcularSubtotal());
    }
}