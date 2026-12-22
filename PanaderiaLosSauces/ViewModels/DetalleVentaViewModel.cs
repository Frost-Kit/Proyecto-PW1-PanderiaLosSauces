using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.ViewModels;

[Authorize(Roles = "Administrador, Cajero")]
public class DetalleVentaViewModel
{
    [Display(Name = "Venta")]
    [Range(1, int.MaxValue,
        ErrorMessage = "La venta no es válida.")]
    public int VentaId { get; set; }

    [Display(Name = "Producto")]
    [Required(ErrorMessage = "Seleccione un producto.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un producto válido.")]
    public int ProductoId { get; set; }

    [Display(Name = "Lote del producto")]
    [Required(ErrorMessage = "Seleccione un lote.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un lote válido.")]
    public int LoteProductoId { get; set; }

    [Display(Name = "Cantidad")]
    [Required(ErrorMessage = "Ingrese una cantidad.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; } = 1;

    public IEnumerable<SelectListItem> Productos { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Lotes { get; set; }
        = new List<SelectListItem>();
}