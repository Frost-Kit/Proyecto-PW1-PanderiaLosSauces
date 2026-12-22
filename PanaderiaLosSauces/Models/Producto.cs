using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.ViewModels;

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

    [NotMapped] public int StockActual => CalcularStockDisponible();
    
    [Required, Range(1, 5)]
    public byte Estado { get; set; }  = 1;
    
    public virtual ICollection<DetalleVenta> Ventas { get; set; }  = new HashSet<DetalleVenta>();
    public virtual ICollection<LoteProducto> Lotes { get; set; }  = new HashSet<LoteProducto>();
    
    public int CategoriaId { get; set; }
    
    public virtual Categoria Categoria { get; set; } = null!;
    
    //Metodos

    public int CalcularStockDisponible()
    {
        if (Lotes.Count == 0) return 0;

        return (int)Lotes
            .Where(lp => lp.Lote.FechaVencimiento >= DateTime.Today 
                         && lp.Lote is { Estado: Estados.Activo, CantidadActual: > 0 })
            .Sum(lp => lp.Lote.CantidadActual);
    }
    
    public bool BajoStock() => StockActual <= 5;
}