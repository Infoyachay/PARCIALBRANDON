using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2brandon.Data;
using pc2brandon.Models;
using pc2brandon.Models.ViewModels;

namespace pc2brandon.Controllers
{
    public class InmueblesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InmueblesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(InmuebleFiltros filtros)
        {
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

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == id && i.Activo);

            if (inmueble == null)
            {
                return NotFound();
            }

            return View(inmueble);
        }
    }
}