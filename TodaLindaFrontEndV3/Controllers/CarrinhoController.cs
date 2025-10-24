using Microsoft.AspNetCore.Mvc;

namespace TodaLindaFrontEndV3.Controllers
{
    public class CarrinhoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
