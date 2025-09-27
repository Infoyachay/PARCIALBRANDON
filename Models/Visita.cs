using System.ComponentModel.DataAnnotations;

namespace pc2brandon.Models
{
    public enum EstadoVisita
    {
        Solicitada,
        Confirmada,
        Cancelada
    }

    public class Visita
    {
        public int Id { get; set; }

        [Required]
        public int InmuebleId { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public EstadoVisita Estado { get; set; } = EstadoVisita.Solicitada;

        [StringLength(500)]
        public string? Notas { get; set; }

        // Navegación
        public virtual Inmueble Inmueble { get; set; } = null!;

        // Validación personalizada
        public bool EsFechaValida()
        {
            return FechaInicio < FechaFin;
        }

        public bool EsHorarioLaboral()
        {
            var horaInicio = FechaInicio.TimeOfDay;
            var horaFin = FechaFin.TimeOfDay;
            var inicioLaboral = new TimeSpan(8, 0, 0);  // 08:00
            var finLaboral = new TimeSpan(19, 0, 0);    // 19:00

            return horaInicio >= inicioLaboral && horaFin <= finLaboral;
        }
    }
}