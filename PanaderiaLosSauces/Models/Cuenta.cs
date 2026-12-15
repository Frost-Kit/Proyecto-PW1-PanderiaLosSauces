using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace PanaderiaLosSauces.Models
{
    public class Cuenta
    {
        public int Id { get; set; }

        public int PersonaId { get; set; }
        public virtual Persona? Persona { get; set; }

        [Required, StringLength(50)]
        public string Usuario { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(80)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, Range(1, 5)] 
        public byte Estado { get; set; } = 1;

        public bool VerificarAcceso(string clave)
        {
            if (Estado != 1 || string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(PasswordHash))
                return false;

            return string.Equals(HashearClave(clave), PasswordHash.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static string HashearClave(string clave)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(clave));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}