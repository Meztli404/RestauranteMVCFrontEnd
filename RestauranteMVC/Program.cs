using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 1. Configurar la URL base de tu API (Asegúrate de que este sea el puerto correcto de tu API)
builder.Services.AddHttpClient("RestauranteAPI", client =>
{
    client.BaseAddress = new Uri("http://localhost:5161/api/");
});

// 2. CORRECCIÓN APLICADA: Configurar Autenticación por Cookies para el MVC correctamente
builder.Services.AddAuthentication(options =>
{
    // ESTAS DOS LÍNEAS FALTABAN: Le dicen al sistema que use Cookies por defecto
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Auth/Login"; // A dónde ir si no está logueado
    options.AccessDeniedPath = "/Auth/AccesoDenegado";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Activar Autenticación en MVC
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();