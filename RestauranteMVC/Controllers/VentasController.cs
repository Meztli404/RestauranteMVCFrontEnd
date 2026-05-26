using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteMVC.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [Authorize(Roles = "Administrador")] // Opcional: Cambia a [Authorize] si quieres que los meseros también cobren
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class VentasController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public VentasController(IHttpClientFactory httpClientFactory)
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

        // ================= GET: CORTE DE CAJA COMPLETO =================
        public async Task<IActionResult> Index(DateTime? inicio, DateTime? fin)
        {
            var client = GetConfiguredClient();
            var fechaInicio = inicio?.ToString("yyyy-MM-dd");
            var fechaFin = fin?.ToString("yyyy-MM-dd");
            var url = "Ventas/corte-caja";

            if (fechaInicio != null || fechaFin != null)
            {
                url += $"?inicio={fechaInicio}&fin={fechaFin}";
            }

            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var corte = JsonSerializer.Deserialize<CorteCajaViewModel>(content, _jsonOptions);
                return View(corte ?? new CorteCajaViewModel());
            }

            return View(new CorteCajaViewModel());
        }

        // ================= GET: PANTALLA DE COBRO =================
        public async Task<IActionResult> Cobrar(int pedidoId)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Pedidos/{pedidoId}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var pedido = JsonSerializer.Deserialize<PedidoViewModel>(content, _jsonOptions);

                // Si el pedido no existe o ya fue pagado/cancelado, lo devolvemos a la lista
                if (pedido == null || pedido.Estado == "Pagado" || pedido.Estado == "Cancelado")
                {
                    return RedirectToAction("Index", "Pedidos");
                }

                var model = new CobroViewModel
                {
                    PedidoId = pedido.Id,
                    Mesa = pedido.Mesa,
                    ClienteNombre = string.IsNullOrEmpty(pedido.ClienteNombre) ? "PÚBLICO GENERAL" : pedido.ClienteNombre,
                    Total = pedido.Total
                };

                return View(model);
            }

            return RedirectToAction("Index", "Pedidos");
        }

        // ================= POST: PROCESAR EL PAGO =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcesarCobro(CobroViewModel model)
        {
            var client = GetConfiguredClient();
            var data = new { PedidoId = model.PedidoId, MontoPagado = model.MontoPagado };
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("Ventas/cobrar", content);

            if (response.IsSuccessStatusCode)
            {
                // Si todo sale bien, lo redirigimos al historial de ventas
                return RedirectToAction(nameof(Index));
            }

            // Si hay un error (por ejemplo, el Público General intenta dejar deuda)
            var errorResult = await response.Content.ReadAsStringAsync();
            var mensajeError = "Error al procesar el pago.";

            try
            {
                // Extraemos el mensaje de error exacto que envía nuestra API
                using var jsonDoc = JsonDocument.Parse(errorResult);
                if (jsonDoc.RootElement.TryGetProperty("mensaje", out var msgElement))
                {
                    mensajeError = msgElement.GetString() ?? mensajeError;
                }
            }
            catch { }

            ModelState.AddModelError(string.Empty, mensajeError);
            return View("Cobrar", model);
        }
    }
}