using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using TodaLindaFrontEndV3.Models;

namespace TodaLindaFrontEndV3.Controllers
{
    public class AdmistradorController : Controller
    {
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("https://localhost:7109/api/Produto");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var produtos = JsonSerializer.Deserialize<List<Produto>>(json, options);

            if (produtos == null)
                produtos = new List<Produto>();

            return View(produtos);
        
        }

        [HttpPost]
        public async Task<IActionResult> Create(Produto produto)
        {
            using var client = new HttpClient();

            var json = JsonSerializer.Serialize(produto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("https://localhost:7109/api/Produto", content);
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync($"https://localhost:7109/api/Produto/{id}");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var produto = JsonSerializer.Deserialize<Produto>(json,options);
            return View(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Produto produto)
        {
            using var client = new HttpClient();
            var json = JsonSerializer.Serialize(produto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync($"http://localhost:5168/api/Produto/{produto.id}", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync($"http://localhost:5168/api/Produto/{id}");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var produto = JsonSerializer.Deserialize<Produto>(json,options);
            if (produto == null) return NotFound();
            return View(produto);
        }


        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            using var client = new HttpClient();
            await client.DeleteAsync($"http://localhost:5168/api/Produto/{id}");
            return RedirectToAction("Index");
        }


        [Authorize(Roles = "Admin, Financeiro")]
        public IActionResult Financeiro()
        {
            return View();
        }

        [Authorize(Roles = "Admin, TI")]
        public IActionResult Tecnologia()
        {
            return View();
        }

    }   
}
