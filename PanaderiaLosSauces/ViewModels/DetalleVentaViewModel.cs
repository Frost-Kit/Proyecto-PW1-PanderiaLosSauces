using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class DetalleVentaViewModel
{
    [Display(Name = "Venta")]
    [Range(1, int.MaxValue)]
    public int VentaId { get; set; }

    [Display(Name = "Producto")]
    [Range(1, int.MaxValue)]
    public int ProductoId { get; set; }

    [Display(Name = "Lote del producto")]
    [Range(1, int.MaxValue)]
    public int LoteProductoId { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; } = 1;

    public IEnumerable<SelectListItem> Ventas { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Productos { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Lotes { get; set; }
        = new List<SelectListItem>();
}