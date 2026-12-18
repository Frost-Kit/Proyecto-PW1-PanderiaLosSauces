namespace PanaderiaLosSauces.ViewModels;

public class CuentaListadoViewModel
{
    public int Id { get; set; }

    public string Usuario { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public byte Estado { get; set; }

    public int? PersonaId { get; set; }

    public string PersonaNombre { get; set; } = "Sin persona";

    public string Roles { get; set; } = string.Empty;

    public string EstadoTexto => Estado switch
    {
        1 => "Activo",
        2 => "Inactivo",
        3 => "Suspendido",
        _ => $"Estado {Estado}"
    };
}