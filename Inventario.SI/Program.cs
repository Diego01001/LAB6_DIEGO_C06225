using Inventario.BL;
using Inventario.DA;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Agrega soporte para controladores de API.
builder.Services.AddControllers();

// Configura Entity Framework Core para usar SQLite.
// La API usará la misma base inventario.db que usa Inventario.Web.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registra la lógica de negocio.
// Esto permite que ProductsController reciba GestorInventario por inyección de dependencias.
builder.Services.AddScoped<GestorInventario>();

var app = builder.Build();

// Redirige solicitudes HTTP a HTTPS.
app.UseHttpsRedirection();

// Activa autorización.
// Aunque este proyecto no tenga login, se deja como configuración estándar.
app.UseAuthorization();

// Mapea los controladores de la API.
// Sin esto, rutas como /api/products no funcionan.
app.MapControllers();

// Ruta simple para comprobar que la API está ejecutándose.
app.MapGet("/", () => "API de Inventario funcionando. Pruebe la ruta /api/products");

// Inicia la aplicación.
app.Run();