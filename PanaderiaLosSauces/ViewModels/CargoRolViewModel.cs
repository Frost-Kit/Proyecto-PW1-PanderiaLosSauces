using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.ViewModels;

public class CargoRolViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del cargo es obligatorio.")]
    [StringLength(80, ErrorMessage = "El nombre no puede superar los 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(120, ErrorMessage = "La descripción no puede superar los 120 caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 5, ErrorMessage = "El estado debe estar entre 1 y 5.")]
    public byte Estado { get; set; } = 1;
}
