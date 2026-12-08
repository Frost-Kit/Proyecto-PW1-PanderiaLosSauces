using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Receta
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    
    [Required, StringLength(70)] 
    public string Indicaciones { get; set; } = string.Empty;

    [Required, Range(1, 5)]
    public byte Estado { get; set; } = 1;
}