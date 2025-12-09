using Microsoft.AspNetCore.Mvc;
using Skynetz.Models;
using Skynetz.Services;

namespace Skynetz.Controllers
{
    // Controller Api
    public class HomeController : Controller
    {
        private readonly CalculadoraDeChamada _service;
        public HomeController(CalculadoraDeChamada service)
        {
            _service = service;
        }

        // Chamar Api
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Planos = await _service.GetPlanosAsync();
            return View();
        }

        [HttpPost("calculo")]
        public async Task<IActionResult> Calculo([FromBody] ResultadoDoCalculo req)
        {
            var res = await _service.CalculoAsync(req);
            return Json(res);
        }
    }
}
