using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingresa tu usuario.")]
    [StringLength(50, ErrorMessage = "El usuario no puede superar los 50 caracteres.")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [DataType(DataType.Password)]
    public string Clave { get; set; } = string.Empty;

    public bool Recordarme { get; set; }
}
