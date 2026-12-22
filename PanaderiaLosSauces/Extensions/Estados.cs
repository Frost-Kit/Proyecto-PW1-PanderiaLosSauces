using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

/// <summary>
/// Única fuente de verdad de los estados de registro (productos, categorías, insumos...).
/// Los controladores y las vistas usan esto en lugar de números sueltos.
/// PARA PENSAR SEÑORES...
/// </summary>
public static class Estados
{
    public const byte Activo = 1;
    public const byte Inactivo = 2;
    public const byte BajoStock = 3;
    public const byte Eliminado = 5;

    // Estados que un formulario puede asignar. El 5 (eliminado) solo se alcanza desde Eliminar.
    public static readonly byte[] Editables = [1, 2, 3, 4];

    public static string Texto(byte estado) => estado switch
    {
        Activo => "Activo",
        Inactivo => "Inactivo",
        BajoStock => "Bajo Stock",
        Eliminado => "Eliminado",
        _ => $"Estado {estado}"
    };

    // Sufijo de la clase del badge: badge-soft--{success|neutral|danger|info}
    public static string Clase(byte estado) => estado switch
    {
        Activo => "success",
        Inactivo => "neutral",
        BajoStock => "warning",
        Eliminado => "danger",
        _ => "info"
    };
}

/// <summary>Opciones del select de estado, compartidas por todos los formularios.</summary>
public static class EstadoOpciones
{
    // Se crea una lista nueva en cada uso (nunca se comparten instancias entre peticiones).
    public static IEnumerable<SelectListItem> Items =>
    [
        new("Activo", "1"),
        new("Inactivo", "2"),
        new("Bajo Stock", "3"),
        new("Estado 4", "4")
    ];
}