using Microsoft.AspNetCore.Mvc;
using pc2brandon.Extensions;

namespace pc2brandon.ViewComponents
{
    public class UltimoInmuebleViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var ultimoInmueble = HttpContext.Session.Get<UltimoInmuebleVisitado>(SessionKeys.UltimoInmuebleVisitado);
            return View(ultimoInmueble);
        }
    }
}