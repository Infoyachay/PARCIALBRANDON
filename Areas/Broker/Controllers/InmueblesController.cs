using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2brandon.Areas.Broker.Models;
using pc2brandon.Data;
using pc2brandon.Models;
using pc2brandon.Services;

namespace pc2brandon.Areas.Broker.Controllers
{
    [Area("Broker")]
    [Authorize(Roles = "Broker")]
    public class InmueblesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IInmuebleCacheInvalidationService _cacheInvalidation;

        public InmueblesController(ApplicationDbContext context, IInmuebleCacheInvalidationService cacheInvalidation)
        {
            _context = context;
            _cacheInvalidation = cacheInvalidation;
        }

        public async Task<IActionResult> Index()
        {
            var inmuebles = await _context.Inmuebles
                .OrderByDescending(i => i.Id)
                .ToListAsync();
            
            return View(inmuebles);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CrearInmuebleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearInmuebleViewModel model)
        {
            // Validar código único
            var codigoExiste = await _context.Inmuebles
                .AnyAsync(i => i.Codigo == model.Codigo);
            
            if (codigoExiste)
            {
                ModelState.AddModelError(nameof(model.Codigo), "Ya existe un inmueble con este código");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var inmueble = new Inmueble
            {
                Codigo = model.Codigo,
                Titulo = model.Titulo,
                Imagen = model.Imagen,
                Tipo = model.Tipo,
                Ciudad = model.Ciudad,
                Direccion = model.Direccion,
                Dormitorios = model.Dormitorios,
                Banos = model.Banos,
                MetrosCuadrados = model.MetrosCuadrados,
                Precio = model.Precio,
                Activo = model.Activo
            };

            _context.Inmuebles.Add(inmueble);
            await _context.SaveChangesAsync();
            await _cacheInvalidation.InvalidateInmuebleCache();

            TempData["SuccessMessage"] = "Inmueble creado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inmueble == null)
            {
                return NotFound();
            }

            var model = new EditarInmuebleViewModel
            {
                Id = inmueble.Id,
                Codigo = inmueble.Codigo,
                Titulo = inmueble.Titulo,
                Imagen = inmueble.Imagen,
                Tipo = inmueble.Tipo,
                Ciudad = inmueble.Ciudad,
                Direccion = inmueble.Direccion,
                Dormitorios = inmueble.Dormitorios,
                Banos = inmueble.Banos,
                MetrosCuadrados = inmueble.MetrosCuadrados,
                Precio = inmueble.Precio,
                Activo = inmueble.Activo
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditarInmuebleViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Validar código único excluyendo el actual
            var codigoExiste = await _context.Inmuebles
                .AnyAsync(i => i.Codigo == model.Codigo && i.Id != model.Id);
            
            if (codigoExiste)
            {
                ModelState.AddModelError(nameof(model.Codigo), "Ya existe otro inmueble con este código");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inmueble == null)
            {
                return NotFound();
            }

            inmueble.Codigo = model.Codigo;
            inmueble.Titulo = model.Titulo;
            inmueble.Imagen = model.Imagen;
            inmueble.Tipo = model.Tipo;
            inmueble.Ciudad = model.Ciudad;
            inmueble.Direccion = model.Direccion;
            inmueble.Dormitorios = model.Dormitorios;
            inmueble.Banos = model.Banos;
            inmueble.MetrosCuadrados = model.MetrosCuadrados;
            inmueble.Precio = model.Precio;
            inmueble.Activo = model.Activo;

            await _context.SaveChangesAsync();
            await _cacheInvalidation.InvalidateInmuebleCache();

            TempData["SuccessMessage"] = "Inmueble actualizado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inmueble == null)
            {
                return NotFound();
            }

            inmueble.Activo = !inmueble.Activo;
            await _context.SaveChangesAsync();
            await _cacheInvalidation.InvalidateInmuebleCache();

            TempData["SuccessMessage"] = $"Inmueble {(inmueble.Activo ? "activado" : "desactivado")} exitosamente";
            return RedirectToAction(nameof(Index));
        }
    }
}