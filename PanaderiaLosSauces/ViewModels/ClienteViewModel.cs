using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.ViewModels;

public class ClienteViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido paterno es obligatorio.")]
    [StringLength(50, ErrorMessage = "El apellido paterno no puede superar los 50 caracteres.")]
    public string ApellidoPat { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "El apellido materno no puede superar los 50 caracteres.")]
    public string? ApellidoMat { get; set; }

    [Required(ErrorMessage = "El documento de identidad es obligatorio.")]
    [StringLength(10, ErrorMessage = "El documento no puede superar los 10 caracteres.")]
    public string DocumentoIdentidad { get; set; } = string.Empty;

    [StringLength(25, ErrorMessage = "El teléfono no puede superar los 25 caracteres.")]
    public string? Telefono { get; set; }

    [StringLength(50, ErrorMessage = "La dirección no puede superar los 50 caracteres.")]
    public string? Direccion { get; set; }

    [StringLength(80, ErrorMessage = "Las notas no pueden superar los 80 caracteres.")]
    public string? NotasPedido { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Los puntos de fidelidad no pueden ser negativos.")]
    public int PuntosFidelidad { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 5, ErrorMessage = "El estado debe estar entre 1 y 5.")]
    public byte Estado { get; set; } = 1;
}
