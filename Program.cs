// Archivo: Program.cs (Usando el nuevo modelo de .NET 6+)
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Nombre de la política CORS
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
// 1. OBTENER LOS ORÍGENES DE appsettings.json
var allowedOriginsSetting = builder.Configuration.GetSection("CorsOrigins:Allowed").Get<string>();

// Si hay orígenes definidos, divídelos en un array
var allowedOrigins = allowedOriginsSetting?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                         ?? Array.Empty<string>();

// 2. Configurar la política CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          // Usa WithOrigins para permitir solo los orígenes listados en appsettings.json
                          policy.WithOrigins(allowedOrigins)
                                .AllowAnyMethod()
                                .AllowAnyHeader()
                                .AllowCredentials(); // Agrega si necesitas manejo de cookies/auth
                      });
});
// Configuración de la conexión a SQL Server (Usando la cadena de conexión de appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Inyección de Dependencias: Registrar el Repositorio CRUD
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();

// Agregar controladores para la API
builder.Services.AddControllers();

// ... (Resto de la configuración: Swagger, etc.) ...


var app = builder.Build();

// ... (Configuración del middleware: app.UseHttpsRedirection(), etc.) ...
// 3. Aplicar el middleware CORS
app.UseCors(MyAllowSpecificOrigins);

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
