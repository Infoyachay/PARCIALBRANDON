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
    public class ReservasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Reservar(int inmuebleId)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == inmuebleId && i.Activo);

            if (inmueble == null)
            {
                return NotFound("Inmueble no encontrado");
            }

            // Verificar si ya tiene una reserva activa
            var tieneReservaActiva = await _context.Reservas
                .Where(r => r.InmuebleId == inmuebleId && r.FechaExpiracion > DateTime.UtcNow)
                .AnyAsync();

            var viewModel = new ReservarViewModel
            {
                InmuebleId = inmuebleId,
                Inmueble = inmueble,
                FechaExpiracion = Reserva.CalcularExpiracion(),
                TieneReservaActiva = tieneReservaActiva
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reservar(ReservarViewModel model)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == model.InmuebleId && i.Activo);

            if (inmueble == null)
            {
                return NotFound("Inmueble no encontrado");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            // Verificar si ya existe una reserva activa para este inmueble
            var reservaExistente = await _context.Reservas
                .Where(r => r.InmuebleId == model.InmuebleId && r.FechaExpiracion > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            if (reservaExistente != null)
            {
                TempData["ErrorMessage"] = "Este inmueble ya tiene una reserva activa";
                return RedirectToAction("Details", "Inmuebles", new { id = model.InmuebleId });
            }

            // Crear nueva reserva
            var reserva = new Reserva
            {
                InmuebleId = model.InmuebleId,
                UsuarioId = userId,
                FechaExpiracion = Reserva.CalcularExpiracion(),
                FechaCreacion = DateTime.UtcNow
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Inmueble reservado exitosamente hasta {reserva.FechaExpiracion:dd/MM/yyyy HH:mm}";
            return RedirectToAction("Details", "Inmuebles", new { id = model.InmuebleId });
        }

        [HttpGet]
        public async Task<IActionResult> MisReservas()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var reservas = await _context.Reservas
                .Include(r => r.Inmueble)
                .Where(r => r.UsuarioId == userId)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();

            return View(reservas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var reserva = await _context.Reservas
                .Where(r => r.Id == id && r.UsuarioId == userId && r.FechaExpiracion > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            if (reserva == null)
            {
                TempData["ErrorMessage"] = "Reserva no encontrada o ya expirada";
                return RedirectToAction("MisReservas");
            }

            // "Cancelar" la reserva estableciendo su fecha de expiración al pasado
            reserva.FechaExpiracion = DateTime.UtcNow.AddMinutes(-1);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reserva cancelada exitosamente";
            return RedirectToAction("MisReservas");
        }
    }
}