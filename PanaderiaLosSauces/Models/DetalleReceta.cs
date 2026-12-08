using System.ComponentModel.DataAnnotations;
namespace PanaderiaLosSauces.Models;

public class DetalleReceta
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    public int InsumoId { get; set; }
    [Range(1, (double)decimal.MaxValue)]
    public decimal CantidadRequerida { get; set; }
}