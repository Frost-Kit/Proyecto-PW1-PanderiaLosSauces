using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Categoria
{
    public int Id { get; set; }
    
    [Required, StringLength(50)]
    public string Nombre { get; set; } = string.Empty;
    
    [StringLength(255)]
    public string? Descripcion { get; set; }
    
    [Required, Range(1, 5)]
    public byte Estado { get; set; } = 1;
    
    public virtual ICollection<Producto> Productos { get; set; } = new HashSet<Producto>();
    public virtual ICollection<Insumo> Insumos { get; set; } = new HashSet<Insumo>();

    // Metodos
    public bool TieneProductos() => Productos.Count > 0;
    public bool TieneInsumos() => Insumos.Count > 0;
}