using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace PanaderiaLosSauces.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingresa tu usuario o correo.")]
    [StringLength(80, ErrorMessage = "El usuario no puede superar los 80 caracteres.")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [DataType(DataType.Password)]
    public string Clave { get; set; } = string.Empty;

    public bool Recordarme { get; set; }

    [HiddenInput]
    public string? ReturnUrl { get; set; }
}