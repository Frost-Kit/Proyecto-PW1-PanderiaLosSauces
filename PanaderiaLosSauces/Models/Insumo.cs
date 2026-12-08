using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Insumo
{
    public int Id { get; set; }
    
    [Required]
    public string Nombre { get; set; }
    
    [StringLength(10)]
    public string UnidadMedida { get; set; }
    
    [Required, Range(1, int.MaxValue)]
    public int StockActual { get; set; }
    
    [Required, Range(1, 5)]
    public byte Estado { get; set; }
    
    public int CategoriaId { get; set; }
    public virtual Categoria Categoria { get; set; }
    
    //Metodos
}