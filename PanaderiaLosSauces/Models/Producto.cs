using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PanaderiaLosSauces.Models;

public class Producto
{
    public int Id { get; set; }
    
    [Required, StringLength(50)]
    public string Nombre { get; set; } = string.Empty;
    
    [StringLength(255)]
    public string? Descripcion { get; set; }
    
    [Precision(18, 2)]
    public decimal PrecioVenta { get; set; }
    
    [Range(0, int.MaxValue)]
    public int StockActual { get; set; }
    
    [Required, Range(1, 5)]
    public byte Estado { get; set; }  = 1;
    
    public virtual ICollection<DetalleVenta> Ventas { get; set; }  = new HashSet<DetalleVenta>();
    
    public int CategoriaId { get; set; }
    
    public virtual Categoria Categoria { get; set; } = null!;
    
    //Metodos
    public bool BajoStock() => StockActual >= 5;
}