using System.ComponentModel.DataAnnotations;
using pc2brandon.Models;

namespace pc2brandon.Areas.Broker.Models
{
    public class CrearInmuebleViewModel
    {
        [Required(ErrorMessage = "El código es requerido")]
        [StringLength(10, ErrorMessage = "El código no puede exceder 10 caracteres")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Display(Name = "URL de Imagen")]
        [StringLength(500, ErrorMessage = "La URL de imagen no puede exceder 500 caracteres")]
        public string? Imagen { get; set; }

        [Required(ErrorMessage = "El tipo es requerido")]
        public TipoInmueble Tipo { get; set; }

        [Required(ErrorMessage = "La ciudad es requerida")]
        [StringLength(100, ErrorMessage = "La ciudad no puede exceder 100 caracteres")]
        public string Ciudad { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es requerida")]
        [StringLength(300, ErrorMessage = "La dirección no puede exceder 300 caracteres")]
        public string Direccion { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Los dormitorios deben ser mayor o igual a 0")]
        public int Dormitorios { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Los baños deben ser mayor a 0")]
        public int Banos { get; set; }

        [Required(ErrorMessage = "Los metros cuadrados son requeridos")]
        [Range(1, double.MaxValue, ErrorMessage = "Los metros cuadrados deben ser mayor a 0")]
        [Display(Name = "Metros Cuadrados")]
        public decimal MetrosCuadrados { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        public bool Activo { get; set; } = true;
    }

    public class EditarInmuebleViewModel : CrearInmuebleViewModel
    {
        public int Id { get; set; }
    }

    public class VisitasDelDiaViewModel
    {
        public DateTime Fecha { get; set; } = DateTime.Today;
        public List<VisitaConInmueble> Visitas { get; set; } = new();
    }

    public class VisitaConInmueble
    {
        public int Id { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoVisita Estado { get; set; }
        public string? Notas { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public Inmueble Inmueble { get; set; } = null!;
    }

    public class ReservasActivasViewModel
    {
        public List<ReservaConInmueble> Reservas { get; set; } = new();
    }

    public class ReservaConInmueble
    {
        public int Id { get; set; }
        public DateTime FechaExpiracion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public Inmueble Inmueble { get; set; } = null!;
        
        public TimeSpan TiempoRestante => FechaExpiracion - DateTime.UtcNow;
        public bool EstaActiva => DateTime.UtcNow < FechaExpiracion;
    }
}