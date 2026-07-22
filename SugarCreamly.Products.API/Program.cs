using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using SugarCreamly.Infrastructure.Data;
using SugarCreamly.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Registrar DbContext de EF Core y configurar PostgreSQL (Supabase)
builder.Services.AddDbContext<SugarCreamlyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar Repositorios
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();

// Registrar Servicios de Dominio
builder.Services.AddScoped<IProductService, ProductService>();

// Registrar Seeder de base de datos
builder.Services.AddTransient<DatabaseSeeder>();

// Registrar Health Checks para monitoreo
builder.Services.AddHealthChecks();

// Agregar soporte para Controladores
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Ejecutar Sembrado de datos en segundo plano para no bloquear el inicio de Kestrel si la base de datos tarda en responder
_ = Task.Run(async () =>
{
    try 
    {
        using (var scope = app.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
            await seeder.SeedAsync();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[WARNING] No se pudo conectar a la base de datos para sembrar datos: {ex.Message}");
    }
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
