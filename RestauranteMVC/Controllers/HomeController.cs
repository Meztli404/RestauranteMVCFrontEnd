using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteMVC.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [Authorize]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IHttpClientFactory httpClientFactory, ILogger<HomeController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.NombreUsuario = User.Identity?.Name;
            var rol = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;
            ViewBag.Rol = rol;

            var model = new DashboardViewModel();
            ViewBag.ErrorApi = null;

            if (rol == "Administrador")
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("RestauranteAPI");
                    var token = User.FindFirst("JwtToken")?.Value;

                    if (string.IsNullOrEmpty(token))
                    {
                        _logger.LogWarning("Token JWT no encontrado en claims al intentar cargar Dashboard.");
                        ViewBag.ErrorApi = "No se encontró un token de acceso. Inicia sesión nuevamente.";
                    }
                    else
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }

                    var response = await client.GetAsync("Dashboard/resumen");

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        model = JsonSerializer.Deserialize<DashboardViewModel>(content, options) ?? new DashboardViewModel();
                    }
                    else
                    {
                        var errorBody = await response.Content.ReadAsStringAsync();
                        _logger.LogWarning("API Dashboard/resumen respondió {StatusCode}: {Body}", (int)response.StatusCode, errorBody);
                        ViewBag.ErrorApi = $"La API respondió {(int)response.StatusCode}. Verifica que el servidor esté corriendo.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al llamar a la API Dashboard/resumen");
                    ViewBag.ErrorApi = "No se pudo conectar con la API del servidor. Verifica que esté corriendo.";
                }
            }

            return View(model);
        }
    }
}