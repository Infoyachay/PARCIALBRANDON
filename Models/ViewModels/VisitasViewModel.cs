using System.ComponentModel.DataAnnotations;
using pc2brandon.Models;

namespace pc2brandon.Models.ViewModels
{
    public class AgendarVisitaViewModel
    {
        [Required]
        public int InmuebleId { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es requerida")]
        [Display(Name = "Fecha y hora de inicio")]
        public DateTime FechaInicio { get; set; } = DateTime.Now.AddDays(1).Date.AddHours(9);

        [Required(ErrorMessage = "La fecha de fin es requerida")]
        [Display(Name = "Fecha y hora de fin")]
        public DateTime FechaFin { get; set; } = DateTime.Now.AddDays(1).Date.AddHours(10);

        [StringLength(500, ErrorMessage = "Las notas no pueden exceder 500 caracteres")]
        [Display(Name = "Notas adicionales")]
        public string? Notas { get; set; }

        public Inmueble? Inmueble { get; set; }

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

        public bool EsFechaFutura()
        {
            return FechaInicio > DateTime.Now;
        }
    }

    public class ReservarViewModel
    {
        [Required]
        public int InmuebleId { get; set; }
        
        public Inmueble? Inmueble { get; set; }
        public DateTime FechaExpiracion { get; set; }
        public bool TieneReservaActiva { get; set; }
    }
}