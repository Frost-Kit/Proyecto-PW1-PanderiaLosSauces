using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

/// <summary>Opciones del select de estado, compartidas por todos los formularios.</summary>
public static class EstadoOpciones
{
    // Se crea una lista nueva en cada uso (nunca se comparten instancias entre peticiones).
    public static IEnumerable<SelectListItem> Items =>
    [
        new("Activo", "1"),
        new("Inactivo", "2"),
        new("Estado 3", "3"),
        new("Estado 4", "4")
    ];
}