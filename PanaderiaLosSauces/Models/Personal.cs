using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models
{
    public class Personal : Persona
    {
        public int PersonaId { get; set; }

        public int CargoRolId { get; set; }
        public virtual CargoRol? CargoRol { get; set; }

        [Required, StringLength(50)]
        public string Turno { get; set; } = string.Empty;

        public DateOnly FechaInicio { get; set; }

        public DateOnly FechaFin { get; set; }

        public new byte Estado { get; set; }

        public bool EstaHabilitado()
        {
            return Estado == 1;
        }
    }
}