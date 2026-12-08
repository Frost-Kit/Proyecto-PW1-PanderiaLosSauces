using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models
{
    public class CargoRol
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(120)]
        public string Descripcion { get; set; } = string.Empty;
        
        [Required, Range(1, 5)]
        public byte Estado { get; set; }

        // Relación 1:N (Se_Asigna_A)
        public virtual ICollection<Personal> Personales { get; set; } = new HashSet<Personal>();

        public bool EsRolValido()
        {
            return Estado == 1 && !string.IsNullOrWhiteSpace(Nombre);
        }
    }
}