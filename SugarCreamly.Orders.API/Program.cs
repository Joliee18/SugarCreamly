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

// Registrar Servicios de Dominio
builder.Services.AddScoped<IOrderService, OrderService>();

// Registrar cliente HTTP de inventario (Dependency Resolver para IInventoryService)
builder.Services.AddScoped<IInventoryService, HttpInventoryClient>();

// Agregar soporte para Controladores
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
