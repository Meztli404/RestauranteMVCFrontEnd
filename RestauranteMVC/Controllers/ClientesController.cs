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
    public class ClientesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ClientesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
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

        // ================= GET: LISTA =================
        public async Task<IActionResult> Index(string buscar, int pagina = 1)
        {
            var client = GetConfiguredClient();
            string url = "Clientes";

            if (!string.IsNullOrEmpty(buscar))
            {
                url += $"?buscar={buscar}";
            }

            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var clientes = JsonSerializer.Deserialize<List<ClienteViewModel>>(content, options);

                int registrosPorPagina = 8;
                int totalRegistros = clientes?.Count ?? 0;
                int totalPaginas = (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina);

                var clientesPaginados = clientes?
                    .Skip((pagina - 1) * registrosPorPagina)
                    .Take(registrosPorPagina)
                    .ToList() ?? new List<ClienteViewModel>();

                ViewBag.BusquedaActual = buscar;
                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = totalPaginas;

                return View(clientesPaginados);
            }

            ViewBag.Error = "No se pudieron cargar los clientes desde la API.";
            return View(new List<ClienteViewModel>());
        }

        // ================= GET/POST: CREAR =================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetConfiguredClient();
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("Clientes", content);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, "Hubo un error al guardar el cliente.");
            return View(model);
        }

        // ================= GET/POST: EDITAR =================
        public async Task<IActionResult> Edit(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Clientes/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cliente = JsonSerializer.Deserialize<ClienteViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (cliente == null) return NotFound();

                var model = new ClienteCreateViewModel
                {
                    Nombre = cliente.Nombre,
                    Telefono = cliente.Telefono,
                    Email = cliente.Email
                };

                ViewBag.Id = cliente.Id;
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetConfiguredClient();
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"Clientes/{id}", content);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, "Error al actualizar en la API.");
            return View(model);
        }

        // ================= GET: ELIMINAR (NUEVA PANTALLA) =================
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Clientes/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cliente = JsonSerializer.Deserialize<ClienteViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (cliente == null) return NotFound();

                return View(cliente);
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= POST: CONFIRMAR ELIMINAR =================
        [HttpPost, ActionName("Delete")] // ActionName enlaza este POST con la vista Delete
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.DeleteAsync($"Clientes/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorDelete"] = "No se puede eliminar este cliente porque tiene historial de compras o deudas.";
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Clientes/{id}/detalles");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var cliente = JsonSerializer.Deserialize<ClienteDetallesViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(cliente);
            }
            return RedirectToAction(nameof(Index));
        }

        // ================= POST: ABONAR A DEUDA (AJAX) =================
        [HttpPost]
        public async Task<IActionResult> Abonar(int id, [FromBody] AbonoViewModel model)
        {
            if (model == null || model.Monto <= 0)
                return Json(new { success = false, mensaje = "El monto debe ser mayor a 0." });

            var client = GetConfiguredClient();
            var content = new StringContent(JsonSerializer.Serialize(model.Monto), Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"Clientes/{id}/abonar", content);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return Content(result, "application/json");
            }

            var error = await response.Content.ReadAsStringAsync();
            return BadRequest(error);
        }
    }
}