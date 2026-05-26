using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteMVC.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [Authorize]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class PedidosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public PedidosController(IHttpClientFactory httpClientFactory)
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

        public async Task<IActionResult> Index(string filtro = "Activos")
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync("Pedidos");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var pedidos = JsonSerializer.Deserialize<List<PedidoViewModel>>(content, _jsonOptions) ?? new List<PedidoViewModel>();

                if (filtro == "Activos")
                    pedidos = pedidos.Where(p => p.Estado != "Pagado" && p.Estado != "Cancelado").ToList();
                else if (filtro == "Historial")
                    pedidos = pedidos.Where(p => p.Estado == "Pagado" || p.Estado == "Cancelado").ToList();

                ViewBag.FiltroActual = filtro;
                return View(pedidos.OrderByDescending(p => p.FechaHora).ToList());
            }

            ViewBag.Error = "No se pudieron cargar los pedidos.";
            return View(new List<PedidoViewModel>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Pedidos/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var pedido = JsonSerializer.Deserialize<PedidoViewModel>(content, _jsonOptions);
                return View(pedido);
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Create()
        {
            var client = GetConfiguredClient();

            var responsePlatillos = await client.GetAsync("Platillos");
            var platillos = new List<PlatilloViewModel>();
            if (responsePlatillos.IsSuccessStatusCode)
            {
                var content = await responsePlatillos.Content.ReadAsStringAsync();
                platillos = JsonSerializer.Deserialize<List<PlatilloViewModel>>(content, _jsonOptions);
                platillos = platillos?.Where(p => p.Disponible).ToList();
            }

            var responseClientes = await client.GetAsync("Clientes");
            var clientes = new List<ClienteViewModel>();
            if (responseClientes.IsSuccessStatusCode)
            {
                var content = await responseClientes.Content.ReadAsStringAsync();
                clientes = JsonSerializer.Deserialize<List<ClienteViewModel>>(content, _jsonOptions);
            }

            ViewBag.Platillos = platillos;
            ViewBag.Clientes = clientes;
            ViewBag.ApiServer = "http://localhost:5161";

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PedidoCreateViewModel model)
        {
            if (model.Detalles == null || !model.Detalles.Any()) return BadRequest("El pedido debe contener al menos un platillo.");

            var client = GetConfiguredClient();
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("Pedidos", content);

            if (response.IsSuccessStatusCode)
                return Ok(new { success = true, redirectUrl = Url.Action("Index", "Pedidos") });

            return BadRequest("Error al intentar registrar el pedido en la API.");
        }

        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
        {
            var client = GetConfiguredClient();
            var data = new { Estado = nuevoEstado };
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"Pedidos/{id}/estado", content);

            if (!response.IsSuccessStatusCode) TempData["ErrorEstado"] = "No se pudo actualizar el estado del pedido.";
            return RedirectToAction(nameof(Index));
        }

        // ================= GET: ELIMINAR =================
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Pedidos/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var pedido = JsonSerializer.Deserialize<PedidoViewModel>(content, _jsonOptions);
                return View(pedido);
            }
            return RedirectToAction(nameof(Index));
        }

        // ================= POST: CONFIRMAR ELIMINAR =================
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.DeleteAsync($"Pedidos/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorEstado"] = "No se puede eliminar un pedido que ya ha sido pagado y registrado en caja.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}