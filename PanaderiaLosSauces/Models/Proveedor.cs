using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models;

public class Proveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del proveedor es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(200)]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de contacto es obligatorio.")]
    [StringLength(100)]
    public string NombreContacto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono de contacto es obligatorio.")]
    [StringLength(20)]
    public string TelefonoContacto { get; set; } = string.Empty;

    //El estado en 1 es lo mismo que activo, mientras que el 0 es para inactivo
    public byte Estado { get; set; } = 1;

    public virtual ICollection<Compra> Compras { get; set; } = new HashSet<Compra>();

    public bool ValidarDatosContacto()
    {
        return !string.IsNullOrWhiteSpace(NombreContacto) && !string.IsNullOrWhiteSpace(TelefonoContacto);
    }
}