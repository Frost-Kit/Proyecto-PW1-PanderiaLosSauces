using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.ViewModels;

public class ProveedorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del proveedor es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    [Display(Name = "Nombre del proveedor")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "La dirección debe tener entre 5 y 200 caracteres.")]
    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de contacto es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre de contacto debe tener entre 3 y 100 caracteres.")]
    [Display(Name = "Nombre de contacto")]
    public string NombreContacto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono de contacto es obligatorio.")]
    [StringLength(20, MinimumLength = 7, ErrorMessage = "El teléfono debe tener entre 7 y 20 caracteres.")]
    [RegularExpression(@"^[0-9+\-\s()]+$", ErrorMessage = "Ingresa un número de teléfono válido.")]
    [Display(Name = "Teléfono de contacto")]
    public string TelefonoContacto { get; set; } = string.Empty;

    [Display(Name = "Estado")]
    public byte Estado { get; set; } = Estados.Activo;
}
