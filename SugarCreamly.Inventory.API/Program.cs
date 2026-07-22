using Microsoft.EntityFrameworkCore;
using Resend;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using SugarCreamly.Infrastructure.Data;
using SugarCreamly.Infrastructure.ExternalServices;
using SugarCreamly.Infrastructure.Messaging;
using SugarCreamly.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Registrar DbContext de EF Core y configurar PostgreSQL (Supabase)
builder.Services.AddDbContext<SugarCreamlyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar Repositorios
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

// Proveedor de correo (Resend)
builder.Services.Configure<ResendClientOptions>(builder.Configuration.GetSection("Resend"));
builder.Services.AddHttpClient<ResendClient>();
builder.Services.AddTransient<IResend>(sp => sp.GetRequiredService<ResendClient>());
builder.Services.AddScoped<IEmailProvider, ResendEmailProvider>();

// Proveedor de SMS (Twilio)
builder.Services.AddScoped<ISmsProvider, SmsProvider>();

// Registrar Servicios de Dominio
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<NotificationGateway>();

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
