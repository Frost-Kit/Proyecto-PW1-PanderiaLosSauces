using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PanaderiaLosSauces.ViewModels;

public class VentaViewModel
{
    [Display(Name = "Cliente")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId { get; set; }

    [Display(Name = "Personal")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un empleado.")]
    public int PersonalId { get; set; }

    [MinLength(1,
        ErrorMessage = "Agregue al menos un producto.")]
    public List<LineaVentaViewModel> Detalles { get; set; }
        = new() { new LineaVentaViewModel() };

    [BindNever, ValidateNever]
    public IEnumerable<SelectListItem> Clientes { get; set; }
        = new List<SelectListItem>();

    [BindNever, ValidateNever]
    public IEnumerable<SelectListItem> Personales { get; set; }
        = new List<SelectListItem>();

    [BindNever, ValidateNever]
    public IEnumerable<SelectListItem> Productos { get; set; }
        = new List<SelectListItem>();

    [BindNever, ValidateNever]
    public Dictionary<int, decimal> Precios { get; set; }
        = new();

    [BindNever, ValidateNever]
    public Dictionary<int, int> Stocks { get; set; }
        = new();
}

public class LineaVentaViewModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un producto.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; } = 1;
}