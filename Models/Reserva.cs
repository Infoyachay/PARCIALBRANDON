using System.ComponentModel.DataAnnotations;

namespace pc2brandon.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        public int InmuebleId { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        [Required]
        public DateTime FechaExpiracion { get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Navegación
        public virtual Inmueble Inmueble { get; set; } = null!;

        public bool EstaActiva()
        {
            return DateTime.UtcNow < FechaExpiracion;
        }

        public static DateTime CalcularExpiracion()
        {
            return DateTime.UtcNow.AddHours(48);
        }
    }
}