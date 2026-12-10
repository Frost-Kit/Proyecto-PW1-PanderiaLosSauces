using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class CompraViewModel
{
    [Required(ErrorMessage = "Debes seleccionar un proveedor.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un proveedor válido.")]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "Debes seleccionar el personal responsable.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un personal válido.")]
    public int PersonalId { get; set; }

    [Required(ErrorMessage = "La fecha de compra es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime FechaCompra { get; set; } = DateTime.Today;

    public List<DetalleCompraItemViewModel> Detalles { get; set; } = [new()];

    public IEnumerable<SelectListItem> Proveedores { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> PersonalLista { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Insumos { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class DetalleCompraItemViewModel
{
    [Required(ErrorMessage = "Selecciona un insumo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un insumo válido.")]
    public int InsumoId { get; set; }

    [Required(ErrorMessage = "Ingresa la cantidad.")]
    [Range(0.01, 999999.99, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public decimal Cantidad { get; set; } = 1;

    [Required(ErrorMessage = "Ingresa el costo unitario.")]
    [Range(0.01, 99999999.99, ErrorMessage = "El costo debe ser mayor a 0.")]
    public decimal CostoUnitario { get; set; }
}