using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Insumo
{
    public int Id { get; set; }
    
    [Required, StringLength(50)]
    public string Nombre { get; set; } = string.Empty;
    
    [Required, StringLength(10)]
    public string UnidadMedida { get; set; } = string.Empty;
    
    [Range(0, int.MaxValue)]
    public int StockActual { get; set; }

    [Required, Range(1, 5)] 
    public byte Estado { get; set; } = 1;
    
    public int CategoriaId { get; set; }
    public virtual Categoria Categoria { get; set; } = null!;
    
    //Metodos
    public bool BajoStock() => StockActual >= 5;
}