using Microsoft.AspNetCore.Mvc;

namespace Practica03_G5.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult PrincipalMenu()
        {
            return View();
        }
    }
}
