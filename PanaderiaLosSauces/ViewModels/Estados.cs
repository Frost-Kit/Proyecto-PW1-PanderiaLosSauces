using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

/// <summary>
/// Única fuente de verdad de los estados de registro (productos, categorías, insumos...).
/// Los controladores y las vistas usan esto en lugar de números sueltos.
/// </summary>
public static class Estados
{
    public const int Activo = 1;
    public const int Inactivo = 2;
    public const int Eliminado = 5;

    // Estados que un formulario puede asignar. El 5 (eliminado) solo se alcanza desde Eliminar.
    public static readonly int[] Editables = [1, 2, 3, 4];

    public static string Texto(int estado) => estado switch
    {
        Activo => "Activo",
        Inactivo => "Inactivo",
        Eliminado => "Eliminado",
        _ => $"Estado {estado}"
    };

    // Sufijo de la clase del badge: badge-soft--{success|neutral|danger|info}
    public static string Clase(int estado) => estado switch
    {
        Activo => "success",
        Inactivo => "neutral",
        Eliminado => "danger",
        _ => "info"
    };
}