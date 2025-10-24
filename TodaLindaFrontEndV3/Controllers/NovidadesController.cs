using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TodaLindaFrontEndV3.Models;

namespace TodaLindaFrontEndV3.Controllers
{
    public class NovidadesController : Controller
    {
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
    }
}
