using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Lote
{
    public int Id { get; set; }
    
    [Required, StringLength(20)]
    public string CodigoLote { get; set; } = string.Empty;
    
    // Para Revisar este
    [Required, StringLength(20)]
    public string TipoLote { get; set; } = string.Empty;

    public DateTime FechaProduccion { get; set; }
    public DateTime FechaVencimiento { get; set; }
    
    [Range(0, (double)decimal.MaxValue)]
    public decimal CantidadInicial { get; set; }
    
    [Range(0, (double)decimal.MaxValue)]
    public decimal CantidadActual { get; set; }
    
    [Range(0, (double)decimal.MaxValue)]
    public decimal CostoUnitario { get; set; }
    
    [Required, Range(1, 5)] 
    public byte Estado { get; set; } = 1;

    public virtual LoteInsumo? LoteInsumo { get; set; }
    public virtual LoteProducto? LoteProducto { get; set; }
}