using Inventario.BL;
using Inventario.DA;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Agrega soporte para controladores de API.
builder.Services.AddControllers();

// Configura CORS para permitir que React consuma la API.
// En desarrollo se permite cualquier origen para evitar problemas cuando los puertos son distintos
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configura Entity Framework Core para usar SQLite.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registra la lógica de negocio.
builder.Services.AddScoped<GestorInventario>();

var app = builder.Build();

// Redirige solicitudes HTTP a HTTPS.
app.UseHttpsRedirection();

// Activa CORS antes de mapear los controladores.
app.UseCors("PermitirReact");

// Activa autorización.
app.UseAuthorization();

// Mapea los controladores de la API.
app.MapControllers();

// Ruta simple para comprobar que la API funciona.
app.MapGet("/", () => "API de Inventario funcionando. Pruebe la ruta /api/products");

app.Run();