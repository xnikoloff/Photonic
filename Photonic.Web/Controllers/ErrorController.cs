using Microsoft.AspNetCore.Mvc;

namespace Photonic.Web.Controllers
{
    public class ErrorController : Controller
    {
        [HttpGet]
        public IActionResult Error(string message)
        {
            return View(message);
        }
    }
}
