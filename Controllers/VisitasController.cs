using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2brandon.Data;
using pc2brandon.Models;
using pc2brandon.Models.ViewModels;
using System.Security.Claims;

namespace pc2brandon.Controllers
{
    [Authorize]
    public class VisitasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> AgendarVisita(int inmuebleId)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == inmuebleId && i.Activo);

            if (inmueble == null)
            {
                return NotFound("Inmueble no encontrado");
            }

            var viewModel = new AgendarVisitaViewModel
            {
                InmuebleId = inmuebleId,
                Inmueble = inmueble
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgendarVisita(AgendarVisitaViewModel model)
        {
            // Recargar inmueble para mostrar en caso de error
            model.Inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == model.InmuebleId && i.Activo);

            if (model.Inmueble == null)
            {
                return NotFound("Inmueble no encontrado");
            }

            // Validaciones server-side
            if (!model.EsFechaValida())
            {
                ModelState.AddModelError(nameof(model.FechaFin), "La fecha de fin debe ser posterior a la fecha de inicio");
            }

            if (!model.EsHorarioLaboral())
            {
                ModelState.AddModelError("", "Las visitas solo pueden agendarse en horario laboral (08:00 - 19:00)");
            }

            if (!model.EsFechaFutura())
            {
                ModelState.AddModelError(nameof(model.FechaInicio), "La visita debe ser agendada para una fecha futura");
            }

            // Verificar solapamiento con otras visitas del mismo inmueble
            var hayConflicto = await _context.Visitas
                .Where(v => v.InmuebleId == model.InmuebleId && 
                           v.Estado != EstadoVisita.Cancelada &&
                           ((v.FechaInicio <= model.FechaInicio && model.FechaInicio < v.FechaFin) ||
                            (v.FechaInicio < model.FechaFin && model.FechaFin <= v.FechaFin) ||
                            (model.FechaInicio <= v.FechaInicio && v.FechaFin <= model.FechaFin)))
                .AnyAsync();

            if (hayConflicto)
            {
                ModelState.AddModelError("", "Ya existe una visita programada que se solapa con el horario solicitado");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var visita = new Visita
            {
                InmuebleId = model.InmuebleId,
                UsuarioId = userId,
                FechaInicio = model.FechaInicio,
                FechaFin = model.FechaFin,
                Estado = EstadoVisita.Solicitada,
                Notas = model.Notas
            };

            _context.Visitas.Add(visita);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Visita agendada exitosamente. Estado: Solicitada";
            return RedirectToAction("Details", "Inmuebles", new { id = model.InmuebleId });
        }

        [HttpGet]
        public async Task<IActionResult> MisVisitas()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var visitas = await _context.Visitas
                .Include(v => v.Inmueble)
                .Where(v => v.UsuarioId == userId)
                .OrderByDescending(v => v.FechaInicio)
                .ToListAsync();

            return View(visitas);
        }
    }
}