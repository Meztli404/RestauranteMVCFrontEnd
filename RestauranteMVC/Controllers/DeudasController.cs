using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteMVC.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class DeudasController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public DeudasController(IHttpClientFactory httpClientFactory)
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

        public async Task<IActionResult> Index()
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync("Clientes/deudas-pendientes");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var deudas = JsonSerializer.Deserialize<List<DeudaPendienteViewModel>>(content, _jsonOptions);
                return View(deudas ?? new List<DeudaPendienteViewModel>());
            }

            ViewBag.Error = "No se pudieron cargar las deudas.";
            return View(new List<DeudaPendienteViewModel>());
        }
    }
}
