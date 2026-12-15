using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class VentaViewModel
{
    [Display(Name = "Cliente")]
    [Required(ErrorMessage = "Seleccione un cliente.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un cliente válido.")]
    public int ClienteId { get; set; }

    [Display(Name = "Personal")]
    [Required(ErrorMessage = "Seleccione un empleado.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un empleado válido.")]
    public int PersonalId { get; set; }

    [Display(Name = "Estado de la venta")]
    [Required(ErrorMessage = "Ingrese el estado.")]
    [Range(1, 5,
        ErrorMessage = "El estado debe estar entre 1 y 5.")]
    public byte Estado { get; set; } = 1;

    public IEnumerable<SelectListItem> Clientes { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Personales { get; set; }
        = new List<SelectListItem>();
}