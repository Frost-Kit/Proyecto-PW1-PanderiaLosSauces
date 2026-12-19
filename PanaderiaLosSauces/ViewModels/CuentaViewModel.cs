using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class CuentaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una persona válida.")]
    public int? PersonaId { get; set; }

    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50, ErrorMessage = "El usuario no puede superar los 50 caracteres.")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
    [StringLength(80, ErrorMessage = "El email no puede superar los 80 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    public string Clave { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 5, ErrorMessage = "El estado debe estar entre 1 y 5.")]
    public byte Estado { get; set; } = 1;

    [Required(ErrorMessage = "Debes seleccionar un rol.")]
    [StringLength(80, ErrorMessage = "El rol no puede superar los 80 caracteres.")]
    public string Rol { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> Personas { get; set; } = [];

    public IEnumerable<SelectListItem> Roles { get; set; } = [];
}