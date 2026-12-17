using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class RecetaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debes seleccionar un producto.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un producto válido.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "Las indicaciones son obligatorias.")]
    [StringLength(70, MinimumLength = 5, ErrorMessage = "Las indicaciones deben tener entre 5 y 70 caracteres.")]
    [Display(Name = "Indicaciones")]
    public string Indicaciones { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 4, ErrorMessage = "Selecciona un estado válido.")]
    public byte Estado { get; set; } = 1;

    public string NombreProducto { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> Productos { get; set; } = Enumerable.Empty<SelectListItem>();
}