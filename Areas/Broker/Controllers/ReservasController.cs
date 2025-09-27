using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2brandon.Areas.Broker.Models;
using pc2brandon.Data;

namespace pc2brandon.Areas.Broker.Controllers
{
    [Area("Broker")]
    [Authorize(Roles = "Broker")]
    public class ReservasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ReservasController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Activas()
        {
            var reservas = await _context.Reservas
                .Include(r => r.Inmueble)
                .Where(r => r.FechaExpiracion > DateTime.UtcNow)
                .OrderBy(r => r.FechaExpiracion)
                .ToListAsync();

            var reservasConUsuario = new List<ReservaConInmueble>();
            
            foreach (var reserva in reservas)
            {
                var usuario = await _userManager.FindByIdAsync(reserva.UsuarioId);
                reservasConUsuario.Add(new ReservaConInmueble
                {
                    Id = reserva.Id,
                    FechaExpiracion = reserva.FechaExpiracion,
                    FechaCreacion = reserva.FechaCreacion,
                    NombreUsuario = usuario?.Email ?? "Usuario desconocido",
                    Inmueble = reserva.Inmueble
                });
            }

            var viewModel = new ReservasActivasViewModel
            {
                Reservas = reservasConUsuario
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Liberar(int id)
        {
            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r => r.Id == id && r.FechaExpiracion > DateTime.UtcNow);

            if (reserva == null)
            {
                TempData["ErrorMessage"] = "Reserva no encontrada o ya expirada";
                return RedirectToAction(nameof(Activas));
            }

            // "Liberar" la reserva estableciendo su fecha de expiración al pasado
            reserva.FechaExpiracion = DateTime.UtcNow.AddMinutes(-1);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reserva liberada exitosamente";
            return RedirectToAction(nameof(Activas));
        }
    }
}