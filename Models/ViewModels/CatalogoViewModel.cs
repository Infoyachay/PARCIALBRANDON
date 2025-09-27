using System.ComponentModel.DataAnnotations;

namespace pc2brandon.Models.ViewModels
{
    public class InmuebleFiltros
    {
        public string? Ciudad { get; set; }
        public TipoInmueble? Tipo { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "El precio mínimo debe ser mayor o igual a 0")]
        public decimal? PrecioMin { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "El precio máximo debe ser mayor o igual a 0")]
        public decimal? PrecioMax { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "Los dormitorios deben ser mayor o igual a 0")]
        public int? DormitoriosMin { get; set; }

        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 6;

        public bool EsRangoPrecioValido()
        {
            if (PrecioMin.HasValue && PrecioMax.HasValue)
            {
                return PrecioMin <= PrecioMax;
            }
            return true;
        }
    }

    public class CatalogoViewModel
    {
        public IEnumerable<Inmueble> Inmuebles { get; set; } = new List<Inmueble>();
        public InmuebleFiltros Filtros { get; set; } = new InmuebleFiltros();
        public int TotalInmuebles { get; set; }
        public int TotalPaginas { get; set; }
        public bool TienePaginaAnterior => Filtros.Pagina > 1;
        public bool TienePaginaSiguiente => Filtros.Pagina < TotalPaginas;
    }
}