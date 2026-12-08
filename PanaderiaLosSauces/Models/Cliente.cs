using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.Models
{
    public class Cliente : Persona
    {
        public int PersonaId { get; set; }

        [StringLength(80)]
        public string NotasPedido { get; set; } = string.Empty;

        public int PuntosFidelidad { get; set; }

        [Range(1, 5)]
        public new byte Estado { get; set; }
        
        public virtual ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();

        public string ObtenerResumenPedido()
        {
            return $"{Nombre} {ApellidoPat} | Puntos: {PuntosFidelidad} | {NotasPedido}";
        }
    }
}