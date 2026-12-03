using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Infraestructura.Conexiones;
using VeterinariaApi.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Leer la cadena de conexion desde appsettings.json
var cadenaConexion = builder.Configuration.GetConnectionString("VeterinariaBD");

// Registrar DbContext con SQL Server
builder.Services.AddDbContext<VeterinariaDbContext>(options =>
{
    options.UseSqlServer(cadenaConexion);
});

// Registrar servicios de logica de negocio
builder.Services.AddScoped<IMascotaService, MascotaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
