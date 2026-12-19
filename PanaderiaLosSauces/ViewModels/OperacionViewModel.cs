namespace PanaderiaLosSauces.ViewModels;

/// <summary>Resultado sencillo de una operación de aplicación.</summary>
public class OperacionViewModel
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;

    /// <summary>Errores por campo. La clave vacía ("") representa un error general del formulario.</summary>
    public Dictionary<string, string> ErroresCampo { get; set; } = [];
}
