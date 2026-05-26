using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace RestauranteMVC.Controllers
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Si el usuario ya está logueado y quiere entrar al Login, lo mandamos al Dashboard
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var client = _httpClientFactory.CreateClient("RestauranteAPI");
            var loginData = new { Email = email, Password = password };
            var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("Auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                var resultString = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(resultString);
                var token = jsonDoc.RootElement.GetProperty("token").GetString();
                var nombre = jsonDoc.RootElement.GetProperty("nombreUsuario").GetString();
                var roles = jsonDoc.RootElement.GetProperty("roles").EnumerateArray().Select(r => r.GetString()).ToList();

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, nombre),
                    new Claim("JwtToken", token)
                };

                foreach (var rol in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, rol));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    new AuthenticationProperties { IsPersistent = true });

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Credenciales incorrectas o servidor no disponible.";
            return View();
        }

        // Método para cerrar sesión
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            // Borramos la cookie de sesión del navegador
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}