using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using SugarCreamly.Domain.Configuration;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using SugarCreamly.Infrastructure.Consul;
using SugarCreamly.Infrastructure.Data;
using SugarCreamly.Infrastructure.Repositories;
using SugarCreamly.Orders.API.Clients;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Bind JwtSettings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Register OrdersDbContext
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("OrdersConnection")));

// Register Repositories
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Register Fallback Handlers
builder.Services.AddTransient<ProductFallbackHandler>();
builder.Services.AddTransient<InventoryFallbackHandler>();

// --- Polly Policies ---

var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(
        sleepDurations: new[]
        {
            TimeSpan.FromSeconds(2),
            TimeSpan.FromSeconds(4),
            TimeSpan.FromSeconds(8)
        },
        onRetry: (outcome, timespan, retryCount, context) =>
        {
            Console.WriteLine($"[POLLY RETRY] Intento {retryCount}, espera {timespan.TotalSeconds}s - {context.PolicyKey}");
        });

// Products HTTP Client with Polly
builder.Services.AddHttpClient<IProductService, HttpProductClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:ProductsUri"] ?? "http://localhost:5001/");
})
.AddHttpMessageHandler<ProductFallbackHandler>()
.AddPolicyHandler(retryPolicy)
.AddTransientHttpErrorPolicy(p => p.CircuitBreakerAsync(
    handledEventsAllowedBeforeBreaking: 3,
    durationOfBreak: TimeSpan.FromSeconds(30),
    onBreak: (ex, duration) =>
    {
        Console.WriteLine($"[PRODUCTS CB] Circuito ABIERTO por {duration.TotalSeconds}s");
    },
    onReset: () =>
    {
        Console.WriteLine("[PRODUCTS CB] Circuito CERRADO - servicio restaurado");
    }));

// Inventory HTTP Client with Polly
builder.Services.AddHttpClient<IInventoryService, HttpInventoryClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:InventoryUri"] ?? "http://localhost:5003/");
})
.AddHttpMessageHandler<InventoryFallbackHandler>()
.AddPolicyHandler(retryPolicy)
.AddTransientHttpErrorPolicy(p => p.CircuitBreakerAsync(
    handledEventsAllowedBeforeBreaking: 3,
    durationOfBreak: TimeSpan.FromSeconds(30),
    onBreak: (ex, duration) =>
    {
        Console.WriteLine($"[INVENTORY CB] Circuito ABIERTO por {duration.TotalSeconds}s");
    },
    onReset: () =>
    {
        Console.WriteLine("[INVENTORY CB] Circuito CERRADO - servicio restaurado");
    }));

// Register Domain Services
builder.Services.AddScoped<IOrderService, OrderService>();

// Register Health Checks
builder.Services.AddHealthChecks()
    .AddNpgSql(
        builder.Configuration.GetConnectionString("OrdersConnection")!,
        name: "orders-db",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "orders" })
    .AddUrlGroup(new Uri((builder.Configuration["Services:ProductsUri"] ?? "http://localhost:5001/") + "health"), name: "products-api", tags: new[] { "http", "products" })
    .AddUrlGroup(new Uri((builder.Configuration["Services:InventoryUri"] ?? "http://localhost:5003/") + "health"), name: "inventory-api", tags: new[] { "http", "inventory" })
    .AddCheck("self", () => HealthCheckResult.Healthy("Orders API funcionando correctamente"));

// Register Consul
builder.Services.AddConsul(builder.Configuration);

// Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger con soporte JWT
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SugarCreamly Orders API",
        Version = "v1",
        Description = "API de pedidos y usuarios de pasteleria digital SugarCreamly"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese su token JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

_ = Task.Run(async () =>
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
        await db.Database.EnsureCreatedAsync();
        Console.WriteLine("[ORDERS] Base de datos creada/verificada correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[WARNING] No se pudo crear la base de datos de orders: {ex.Message}");
    }
});

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SugarCreamly Orders API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("db") || check.Tags.Contains("http"),
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                duration = e.Value.Duration.TotalMilliseconds,
                description = e.Value.Description
            })
        });
        await context.Response.WriteAsync(result);
    }
});
app.MapHealthChecks("/health/detailed", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration.TotalMilliseconds,
            service = "Orders API",
            version = "1.0.0",
            timestamp = DateTime.UtcNow,
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                duration = e.Value.Duration.TotalMilliseconds,
                description = e.Value.Description,
                exception = e.Value.Exception?.Message
            })
        });
        await context.Response.WriteAsync(result);
    }
});

app.Run();
