using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteMVC.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ReportesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public ReportesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        private HttpClient GetConfiguredClient()
        {
            var client = _httpClientFactory.CreateClient("RestauranteAPI");
            var token = User.FindFirst("JwtToken")?.Value;
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        public async Task<IActionResult> Index(DateTime? inicio, DateTime? fin)
        {
            var client = GetConfiguredClient();
            var url = $"Reportes/financiero?inicio={inicio:yyyy-MM-dd}&fin={fin:yyyy-MM-dd}";

            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var model = JsonSerializer.Deserialize<ReporteFinancieroViewModel>(content, _jsonOptions);
                return View(model ?? new ReporteFinancieroViewModel());
            }

            ViewBag.Error = "No se pudieron cargar los datos financieros.";
            return View(new ReporteFinancieroViewModel());
        }

        public async Task<IActionResult> Platillos(DateTime? inicio, DateTime? fin)
        {
            var client = GetConfiguredClient();
            var url = $"Reportes/platillos?inicio={inicio:yyyy-MM-dd}&fin={fin:yyyy-MM-dd}";

            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var model = JsonSerializer.Deserialize<ReportePlatillosViewModel>(content, _jsonOptions);
                return View(model ?? new ReportePlatillosViewModel());
            }

            ViewBag.Error = "No se pudieron cargar los datos de platillos.";
            return View(new ReportePlatillosViewModel());
        }

        public async Task<IActionResult> DescargarExcel(DateTime? inicio, DateTime? fin)
        {
            var client = GetConfiguredClient();
            var url = $"Reportes/exportar-excel?inicio={inicio:yyyy-MM-dd}&fin={fin:yyyy-MM-dd}";

            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var excelBytes = await response.Content.ReadAsByteArrayAsync();
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Reporte_{inicio:yyyyMMdd}_{fin:yyyyMMdd}.xlsx");
            }

            TempData["Error"] = "No se pudo generar el Excel.";
            return RedirectToAction(nameof(Index), new { inicio, fin });
        }
    }
}
