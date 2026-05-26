using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteMVC.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class UsuariosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public UsuariosController(IHttpClientFactory httpClientFactory)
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

        // ================= INDEX: LISTA DE USUARIOS =================
        public async Task<IActionResult> Index()
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync("Usuarios");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var usuarios = JsonSerializer.Deserialize<List<UsuarioViewModel>>(content, _jsonOptions);
                ViewBag.ApiServer = "http://localhost:5161";
                return View(usuarios ?? new List<UsuarioViewModel>());
            }

            ViewBag.Error = "No se pudieron cargar los usuarios.";
            return View(new List<UsuarioViewModel>());
        }

        // ================= DETAILS: VER DETALLE DE UN USUARIO =================
        public async Task<IActionResult> Details(string id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Usuarios/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var usuario = JsonSerializer.Deserialize<UsuarioViewModel>(content, _jsonOptions);

                if (usuario == null) return NotFound();

                ViewBag.ApiServer = "http://localhost:5161";
                return View(usuario);
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= CREATE GET =================
        public IActionResult Create()
        {
            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetConfiguredClient();
            using var formData = new MultipartFormDataContent();

            formData.Add(new StringContent(model.NombreCompleto), "NombreCompleto");
            formData.Add(new StringContent(model.Email), "Email");
            formData.Add(new StringContent(model.Password), "Password");
            formData.Add(new StringContent(model.Rol), "Rol");

            if (model.Imagen != null && model.Imagen.Length > 0)
            {
                var streamContent = new StreamContent(model.Imagen.OpenReadStream());
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(model.Imagen.ContentType);
                formData.Add(streamContent, "Imagen", model.Imagen.FileName);
            }

            var response = await client.PostAsync("Usuarios", formData);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            var errorContent = await response.Content.ReadAsStringAsync();
            try
            {
                using var jsonDoc = JsonDocument.Parse(errorContent);
                if (jsonDoc.RootElement.TryGetProperty("mensaje", out var msg))
                {
                    ModelState.AddModelError(string.Empty, msg.GetString() ?? "Error al crear usuario.");
                }
                else if (jsonDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var err in jsonDoc.RootElement.EnumerateArray())
                    {
                        var desc = err.TryGetProperty("description", out var d) ? d.GetString() : "Error desconocido";
                        ModelState.AddModelError(string.Empty, desc ?? "Error desconocido");
                    }
                }
            }
            catch { }

            return View(model);
        }

        // ================= EDIT GET =================
        public async Task<IActionResult> Edit(string id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Usuarios/{id}");

            if (!response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            var content = await response.Content.ReadAsStringAsync();
            var usuario = JsonSerializer.Deserialize<UsuarioViewModel>(content, _jsonOptions);

            if (usuario == null) return NotFound();

            var model = new UsuarioUpdateViewModel
            {
                NombreCompleto = usuario.NombreCompleto,
                Activo = usuario.Activo,
                Rol = usuario.Rol
            };

            ViewBag.Id = id;
            ViewBag.Email = usuario.Email;
            ViewBag.ImagenActual = usuario.ImagenUrl;
            ViewBag.ApiServer = "http://localhost:5161";
            return View(model);
        }

        // ================= EDIT POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UsuarioUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(model);
            }

            var client = GetConfiguredClient();
            using var formData = new MultipartFormDataContent();

            formData.Add(new StringContent(model.NombreCompleto), "NombreCompleto");
            formData.Add(new StringContent(model.Activo.ToString()), "Activo");
            formData.Add(new StringContent(model.Rol), "Rol");

            if (model.Imagen != null && model.Imagen.Length > 0)
            {
                var streamContent = new StreamContent(model.Imagen.OpenReadStream());
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(model.Imagen.ContentType);
                formData.Add(streamContent, "Imagen", model.Imagen.FileName);
            }

            var response = await client.PutAsync($"Usuarios/{id}", formData);

            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            ViewBag.Id = id;
            ModelState.AddModelError(string.Empty, "Error al actualizar el usuario.");
            return View(model);
        }

        // ================= DELETE GET: CONFIRMACIÓN =================
        public async Task<IActionResult> Delete(string id)
        {
            var client = GetConfiguredClient();
            var response = await client.GetAsync($"Usuarios/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var usuario = JsonSerializer.Deserialize<UsuarioViewModel>(content, _jsonOptions);

                if (usuario == null) return NotFound();

                ViewBag.ApiServer = "http://localhost:5161";
                return View(usuario);
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE POST: CONFIRMAR ELIMINACIÓN =================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var client = GetConfiguredClient();
            var response = await client.DeleteAsync($"Usuarios/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorDelete"] = "No se pudo eliminar el usuario. Puede tener pedidos registrados. Mejor edítalo y desactívalo.";
            }
            else
            {
                TempData["SuccessDelete"] = "Usuario eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
