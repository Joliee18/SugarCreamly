using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using SugarCreamly.Infrastructure.Data;
using SugarCreamly.Infrastructure.Repositories;
using SugarCreamly.Orders.API.Clients;

var builder = WebApplication.CreateBuilder(args);

// Registrar DbContext de EF Core y configurar PostgreSQL (Supabase)
builder.Services.AddDbContext<SugarCreamlyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar Repositorios
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Registrar clientes HTTP para comunicación distribuida (microservicios) con Circuit Breaker (Polly)
builder.Services.AddHttpClient<IInventoryService, HttpInventoryClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:InventoryUri"] ?? "http://localhost:5003/");
})
.AddStandardResilienceHandler();

builder.Services.AddHttpClient<IProductService, HttpProductClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:ProductsUri"] ?? "http://localhost:5001/");
})
.AddStandardResilienceHandler();

// Registrar Servicios de Dominio
builder.Services.AddScoped<IOrderService, OrderService>();

// Registrar Health Checks para monitoreo
builder.Services.AddHealthChecks();

// Agregar soporte para Controladores
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
