using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace pc2brandon.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost]
        public async Task<IActionResult> BecomeBroker()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            if (!await _userManager.IsInRoleAsync(user, "Broker"))
            {
                await _userManager.AddToRoleAsync(user, "Broker");
                TempData["SuccessMessage"] = "Ahora tienes acceso al Panel Broker";
            }
            else
            {
                TempData["InfoMessage"] = "Ya tienes el rol de Broker asignado";
            }

            return RedirectToAction("Index", "Home");
        }
    }
}