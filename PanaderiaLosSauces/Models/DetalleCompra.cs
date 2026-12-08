using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class DetalleCompra
{
    public int Id { get; set; }

    // Claves Foráneas (FK)
    [Required]
    public int CompraId { get; set; }

    [Required]
    public int InsumoId { get; set; }

    [Required]
    [Range(0.01, 999999.99, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public decimal Cantidad { get; set; }

    [Required]
    [Range(0.01, 99999999.99, ErrorMessage = "El costo unitario debe ser mayor a cero.")]
    public decimal CostoUnitario { get; set; }

    // Propiedades de Navegación hacia los Padres (N:1)
    public virtual Compra Compra { get; set; } = null!;
    public virtual Insumo Insumo { get; set; } = null!;

    // Método definido en el diagrama de clases
    public decimal CalcularSubtotal()
    {
        return Cantidad * CostoUnitario;
    }
}