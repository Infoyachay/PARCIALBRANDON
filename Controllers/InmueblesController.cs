using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2brandon.Data;
using pc2brandon.Models;
using pc2brandon.Models.ViewModels;
using pc2brandon.Services;
using pc2brandon.Extensions;
using System.Text.Json;

namespace pc2brandon.Controllers
{
    public class InmueblesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICacheService _cacheService;

        public InmueblesController(ApplicationDbContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        public async Task<IActionResult> Index(InmuebleFiltros filtros)
        {
            // Si no hay filtros específicos, intentar recuperar de la sesión
            if (string.IsNullOrEmpty(filtros.Ciudad) && !filtros.Tipo.HasValue && 
                !filtros.PrecioMin.HasValue && !filtros.PrecioMax.HasValue && !filtros.DormitoriosMin.HasValue)
            {
                var filtrosSesion = HttpContext.Session.Get<InmuebleFiltros>(SessionKeys.FiltrosCatalogo);
                if (filtrosSesion != null)
                {
                    filtros.Ciudad = filtrosSesion.Ciudad;
                    filtros.Tipo = filtrosSesion.Tipo;
                    filtros.PrecioMin = filtrosSesion.PrecioMin;
                    filtros.PrecioMax = filtrosSesion.PrecioMax;
                    filtros.DormitoriosMin = filtrosSesion.DormitoriosMin;
                }
            }

            // Guardar filtros en sesión
            HttpContext.Session.Set(SessionKeys.FiltrosCatalogo, filtros);

            // Validaciones server-side
            if (filtros.PrecioMin < 0)
            {
                ModelState.AddModelError(nameof(filtros.PrecioMin), "El precio mínimo debe ser mayor o igual a 0");
            }

            if (filtros.PrecioMax < 0)
            {
                ModelState.AddModelError(nameof(filtros.PrecioMax), "El precio máximo debe ser mayor o igual a 0");
            }

            if (filtros.DormitoriosMin < 0)
            {
                ModelState.AddModelError(nameof(filtros.DormitoriosMin), "Los dormitorios deben ser mayor o igual a 0");
            }

            if (!filtros.EsRangoPrecioValido())
            {
                ModelState.AddModelError(nameof(filtros.PrecioMax), "El precio máximo debe ser mayor o igual al precio mínimo");
            }

            // Generar clave de caché basada en filtros
            var cacheKey = GenerarClaveFiltros(filtros);
            
            // Intentar obtener desde caché
            var viewModelCached = await _cacheService.GetAsync<CatalogoViewModel>(cacheKey);
            if (viewModelCached != null)
            {
                return View(viewModelCached);
            }

            var query = _context.Inmuebles.Where(i => i.Activo);

            // Aplicar filtros
            if (!string.IsNullOrEmpty(filtros.Ciudad))
            {
                query = query.Where(i => i.Ciudad.Contains(filtros.Ciudad));
            }

            if (filtros.Tipo.HasValue)
            {
                query = query.Where(i => i.Tipo == filtros.Tipo.Value);
            }

            if (filtros.PrecioMin.HasValue)
            {
                query = query.Where(i => i.Precio >= filtros.PrecioMin.Value);
            }

            if (filtros.PrecioMax.HasValue)
            {
                query = query.Where(i => i.Precio <= filtros.PrecioMax.Value);
            }

            if (filtros.DormitoriosMin.HasValue)
            {
                query = query.Where(i => i.Dormitorios >= filtros.DormitoriosMin.Value);
            }

            var totalInmuebles = await query.CountAsync();
            var totalPaginas = (int)Math.Ceiling(totalInmuebles / (double)filtros.TamanoPagina);

            var inmuebles = await query
                .Skip((filtros.Pagina - 1) * filtros.TamanoPagina)
                .Take(filtros.TamanoPagina)
                .ToListAsync();

            var viewModel = new CatalogoViewModel
            {
                Inmuebles = inmuebles,
                Filtros = filtros,
                TotalInmuebles = totalInmuebles,
                TotalPaginas = totalPaginas
            };

            // Cachear por 60 segundos
            await _cacheService.SetAsync(cacheKey, viewModel, TimeSpan.FromSeconds(60));

            return View(viewModel);
        }

        private string GenerarClaveFiltros(InmuebleFiltros filtros)
        {
            return $"catalogo_{filtros.Ciudad}_{filtros.Tipo}_{filtros.PrecioMin}_{filtros.PrecioMax}_{filtros.DormitoriosMin}_{filtros.Pagina}_{filtros.TamanoPagina}";
        }

        public async Task<IActionResult> Details(int id)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == id && i.Activo);

            if (inmueble == null)
            {
                return NotFound();
            }

            // Guardar como último inmueble visitado en sesión
            var ultimoInmueble = new UltimoInmuebleVisitado
            {
                Id = inmueble.Id,
                Titulo = inmueble.Titulo,
                FechaVisita = DateTime.Now
            };
            HttpContext.Session.Set(SessionKeys.UltimoInmuebleVisitado, ultimoInmueble);

            return View(inmueble);
        }
    }
}