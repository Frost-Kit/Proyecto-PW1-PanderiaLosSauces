using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class CompraViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debes seleccionar un proveedor.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un proveedor válido.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "Debes seleccionar el personal responsable.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un personal válido.")]
    [Display(Name = "Personal responsable")]
    public int PersonalId { get; set; }

    [Required(ErrorMessage = "La fecha de compra es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de compra")]
    public DateTime FechaCompra { get; set; } = DateTime.Today;

    [Display(Name = "Estado")]
    public byte Estado { get; set; } = Estados.Activo;

    public List<DetalleCompraItemViewModel> Detalles { get; set; } = [new()];

    public IEnumerable<SelectListItem> Proveedores { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> PersonalLista { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Insumos { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class DetalleCompraItemViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Selecciona un insumo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un insumo válido.")]
    [Display(Name = "Insumo")]
    public int InsumoId { get; set; }

    [Required(ErrorMessage = "Ingresa la cantidad.")]
    [Range(0.01, 999999.99, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    [Display(Name = "Cantidad")]
    public decimal Cantidad { get; set; } = 1;

    [Required(ErrorMessage = "Ingresa el costo unitario.")]
    [Range(0.01, 99999999.99, ErrorMessage = "El costo debe ser mayor a 0.")]
    [Display(Name = "Costo unitario (Bs.)")]
    public decimal CostoUnitario { get; set; }
}

public class CompraListadoViewModel
{
    public int Id { get; set; }
    public DateTime FechaCompra { get; set; }
    public string ProveedorNombre { get; set; } = string.Empty;
    public string PersonalNombre { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public byte Estado { get; set; }
    public int CantidadInsumos { get; set; }
    public string ResumenInsumos { get; set; } = string.Empty;
}

public class CompraDetalleViewModel
{
    public int Id { get; set; }
    public DateTime FechaCompra { get; set; }
    public string ProveedorNombre { get; set; } = string.Empty;
    public string PersonalNombre { get; set; } = string.Empty;
    public string? UsuarioId { get; set; }
    public byte Estado { get; set; }
    public decimal Total { get; set; }
    public List<DetalleCompraResumenViewModel> Detalles { get; set; } = [];
}

public class DetalleCompraResumenViewModel
{
    public int Id { get; set; }
    public string InsumoNombre { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
