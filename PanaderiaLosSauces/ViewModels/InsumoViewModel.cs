using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class InsumoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(10, ErrorMessage = "No se pase de largo")]
    public string UnidadMedida { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int StockActual { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 5, ErrorMessage = "El estado debe estar entre 1 y 5.")]
    public byte Estado { get; set; } = 1;

    [Required(ErrorMessage = "Debes seleccionar una categoría.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una categoría válida.")]
    public int CategoriaId { get; set; }

    public IEnumerable<SelectListItem> Categorias { get; set; } = Enumerable.Empty<SelectListItem>();
}