using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PanaderiaLosSauces.Models;

public class UsuarioAplicacion : IdentityUser<int>
{
    public int? PersonaId { get; set; }

    public virtual Persona? Persona { get; set; }

    [Range(1, 5)]
    public byte Estado { get; set; } = 1;
}