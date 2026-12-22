namespace PanaderiaLosSauces.Models;

public class LoteInsumo
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    public int InsumoId { get; set; }
    public virtual Insumo InsumoaBse { get; set; } = null!;
    public int DetalleCompraId { get; set; }

    public virtual Lote Lote { get; set; } = null!;
}