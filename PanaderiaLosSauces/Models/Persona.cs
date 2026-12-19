using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models
{
    public class Persona
    {
        public int Id { get; set; }

        [Required, StringLength (50)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string ApellidoPat { get; set; } = string.Empty;

        [StringLength(50)]
        public string ApellidoMat { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string DocumentoIdentidad { get; set; } = string.Empty;

        [StringLength(25)]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(50)]
        public string Direccion { get; set; } = string.Empty;

        [Required, Range(1, 5)]
        public byte Estado { get; set; } = 1;

        // Relación 1:N -> Una Persona puede tener una o más Cuentas
        public virtual ICollection<UsuarioAplicacion> Cuentas { get; set; } = new HashSet<UsuarioAplicacion>();

        public virtual string FormatearIdentidad()
        {
            return $"{DocumentoIdentidad} - {Nombre} {ApellidoPat}".Trim();
        }
    }
}