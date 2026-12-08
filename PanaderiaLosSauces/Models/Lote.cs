using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Lote
{
    public int Id { get; set; }
    [Required, StringLength(20)]
    public string CodigoLote { get; set; }
    [Required, StringLength(20)]
    public string TipoLote { get; set; }
    public DateTime FechaProduccion { get; set; }
    public DateTime FechaVencimiento { get; set; }
    [Range(1, (double)decimal.MaxValue)]
    public decimal CantidadInicial { get; set; }
    [Range(1, (double)decimal.MaxValue)]
    public decimal CantidadActual { get; set; }
    [Range(1, (double)decimal.MaxValue)]
    public decimal CostoUnitario { get; set; }
    public int InsumoId { get; set; }
    public int ProductoId { get; set; }
    [Range(1, 5)]
    public byte Estado { get; set; }
}