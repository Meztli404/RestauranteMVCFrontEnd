using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteMVC.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [Authorize]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class PlatillosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PlatillosController(IHttpClientFactory httpClientFactory)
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

        public async Task<IActionResult> Index(string categoria, int pagina = 1)
        {
            var client = GetConfiguredClient();
            string url = "Platillos";

            if (!string.IsNullOrEmpty(categoria))
            {
                url += $"?categoria={categoria}";
            }

            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var platillos = JsonSerializer.Deserialize<List<PlatilloViewModel>>(content, options);

                int registrosPorPagina = 5;
                int totalRegistros = platillos?.Count ?? 0;
                int totalPaginas = (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina);

                var platillosPaginados = platillos?
                    .Skip((pagina - 1) * registrosPorPagina)
                    .Take(registrosPorPagina)
                    .ToList() ?? new List<PlatilloViewModel>();

                ViewBag.ApiServer = "http://localhost:5161";
                ViewBag.CategoriaActual = categoria;
                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = totalPaginas;

                return View(platillosPaginados);
            }

            ViewBag.Error = "No se pudieron cargar los platillos desde la API.";
            return View(new List<PlatilloViewModel>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Platillos/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var platillo = JsonSerializer.Deserialize<PlatilloViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (platillo == null) return NotFound();

                ViewBag.ApiServer = "http://localhost:5161";
                return View(platillo);
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlatilloCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetConfiguredClient();
            using var formData = new MultipartFormDataContent();

            formData.Add(new StringContent(model.Nombre), "Nombre");
            formData.Add(new StringContent(model.Descripcion ?? ""), "Descripcion");
            formData.Add(new StringContent(model.Precio.ToString(System.Globalization.CultureInfo.InvariantCulture)), "Precio");
            formData.Add(new StringContent(model.Categoria), "Categoria");
            formData.Add(new StringContent(model.Disponible.ToString()), "Disponible");

            if (model.Imagen != null && model.Imagen.Length > 0)
            {
                var streamContent = new StreamContent(model.Imagen.OpenReadStream());
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(model.Imagen.ContentType);
                formData.Add(streamContent, "Imagen", model.Imagen.FileName);
            }

            var response = await client.PostAsync("Platillos", formData);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, "Hubo un error al guardar el platillo.");
            return View(model);
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Platillos/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var platillo = JsonSerializer.Deserialize<PlatilloViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (platillo == null) return NotFound();

                var model = new PlatilloCreateViewModel
                {
                    Nombre = platillo.Nombre,
                    Descripcion = platillo.Descripcion,
                    Precio = platillo.Precio,
                    Categoria = platillo.Categoria,
                    Disponible = platillo.Disponible
                };

                ViewBag.Id = platillo.Id;
                ViewBag.ImagenActual = platillo.ImagenUrl;
                ViewBag.ApiServer = "http://localhost:5161";

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlatilloCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetConfiguredClient();
            using var formData = new MultipartFormDataContent();

            formData.Add(new StringContent(model.Nombre), "Nombre");
            formData.Add(new StringContent(model.Descripcion ?? ""), "Descripcion");
            formData.Add(new StringContent(model.Precio.ToString(System.Globalization.CultureInfo.InvariantCulture)), "Precio");
            formData.Add(new StringContent(model.Categoria), "Categoria");
            formData.Add(new StringContent(model.Disponible.ToString()), "Disponible");

            if (model.Imagen != null && model.Imagen.Length > 0)
            {
                var streamContent = new StreamContent(model.Imagen.OpenReadStream());
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(model.Imagen.ContentType);
                formData.Add(streamContent, "Imagen", model.Imagen.FileName);
            }

            var response = await client.PutAsync($"Platillos/{id}", formData);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, "Error al actualizar en la API.");
            return View(model);
        }

        // ================= GET: ELIMINAR (NUEVO PANTALLA) =================
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Platillos/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var platillo = JsonSerializer.Deserialize<PlatilloViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (platillo == null) return NotFound();

                ViewBag.ApiServer = "http://localhost:5161";
                return View(platillo);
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
            var response = await client.DeleteAsync($"Platillos/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorDelete"] = "No se puede eliminar este platillo porque ya está en un pedido. Mejor edítalo y ponlo como 'Agotado'.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}