using Inventario.BL;
using Inventario.DA;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Agrega soporte para controladores y vistas MVC.
builder.Services.AddControllersWithViews();

// Configura Entity Framework Core para usar SQLite.
// La cadena de conexión viene desde appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registra la clase de lógica de negocio para que el controlador pueda recibirla por inyección de dependencias.
builder.Services.AddScoped<GestorInventario>();

var app = builder.Build();

// Configura el manejo de errores cuando la aplicación no está en modo desarrollo.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirige HTTP a HTTPS.
app.UseHttpsRedirection();

// Permite usar archivos estáticos como CSS, JS e imágenes.
app.UseStaticFiles();

// Activa el sistema de rutas.
app.UseRouting();

// Activa autorización.
app.UseAuthorization();

// Define la ruta principal del sistema.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Inicia la aplicación.
app.Run();