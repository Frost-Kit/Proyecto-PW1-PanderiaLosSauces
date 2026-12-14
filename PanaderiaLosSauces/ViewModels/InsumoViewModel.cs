using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class InsumoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
    [StringLength(10, ErrorMessage = "La unidad de medida no puede superar los 10 caracteres.")]
    [Display(Name = "Unidad de medida")]
    public string UnidadMedida { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    [Display(Name = "Stock actual")]
    public int StockActual { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 5, ErrorMessage = "El estado debe estar entre 1 y 5.")]
    public byte Estado { get; set; } = 1;

    [Required(ErrorMessage = "Debes seleccionar una categoría.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una categoría válida.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    public string NombreCategoria { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> Categorias { get; set; } = [];
}