namespace PanaderiaLosSauces.Models;

public class LoteProducto
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    public int ProductoId { get; set; }
    public virtual Producto ProductoBase { get; set; } = null!;
    
    public virtual Lote Lote { get; set; } = null!;
}