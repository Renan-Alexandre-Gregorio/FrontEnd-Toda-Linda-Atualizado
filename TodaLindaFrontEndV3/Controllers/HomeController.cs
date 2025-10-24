using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using TodaLindaFrontEndV3.Models;

namespace TodaLindaFrontEndV3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5168/api/Produto");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var produtos = JsonSerializer.Deserialize<List<Produto>>(json, options);

            if (produtos == null)
                produtos = new List<Produto>();

            return View(produtos);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
