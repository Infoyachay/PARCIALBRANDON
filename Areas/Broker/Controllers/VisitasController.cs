using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2brandon.Areas.Broker.Models;
using pc2brandon.Data;
using pc2brandon.Models;

namespace pc2brandon.Areas.Broker.Controllers
{
    [Area("Broker")]
    [Authorize(Roles = "Broker")]
    public class VisitasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VisitasController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> AgendaDelDia(DateTime? fecha)
        {
            var fechaSeleccionada = fecha ?? DateTime.Today;

            var visitas = await _context.Visitas
                .Include(v => v.Inmueble)
                .Where(v => v.FechaInicio.Date == fechaSeleccionada.Date)
                .OrderBy(v => v.FechaInicio)
                .ToListAsync();

            var visitasConUsuario = new List<VisitaConInmueble>();
            
            foreach (var visita in visitas)
            {
                var usuario = await _userManager.FindByIdAsync(visita.UsuarioId);
                visitasConUsuario.Add(new VisitaConInmueble
                {
                    Id = visita.Id,
                    FechaInicio = visita.FechaInicio,
                    FechaFin = visita.FechaFin,
                    Estado = visita.Estado,
                    Notas = visita.Notas,
                    NombreUsuario = usuario?.Email ?? "Usuario desconocido",
                    Inmueble = visita.Inmueble
                });
            }

            var viewModel = new VisitasDelDiaViewModel
            {
                Fecha = fechaSeleccionada,
                Visitas = visitasConUsuario
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarVisita(int id)
        {
            var visita = await _context.Visitas
                .FirstOrDefaultAsync(v => v.Id == id);

            if (visita == null)
            {
                return NotFound();
            }

            visita.Estado = EstadoVisita.Confirmada;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Visita confirmada exitosamente";
            return RedirectToAction(nameof(AgendaDelDia), new { fecha = visita.FechaInicio.Date });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarVisita(int id)
        {
            var visita = await _context.Visitas
                .FirstOrDefaultAsync(v => v.Id == id);

            if (visita == null)
            {
                return NotFound();
            }

            visita.Estado = EstadoVisita.Cancelada;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Visita cancelada exitosamente";
            return RedirectToAction(nameof(AgendaDelDia), new { fecha = visita.FechaInicio.Date });
        }
    }
}