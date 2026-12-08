using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PanaderiaLosSauces.Models;

public class Producto
{
    public int Id { get; set; }
    
    [Required, StringLength(50)]
    public string Nombre { get; set; }
    
    [StringLength(255)]
    public string Descripcion { get; set; }
    
    [Precision(10, 2)]
    public decimal PrecioVenta { get; set; }
    
    [Range(1, int.MaxValue)]
    public int StockActual { get; set; }
    
    [Required, Range(1, 5)]
    public byte Estado { get; set; }
    
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; }
    
    //Metodos
}