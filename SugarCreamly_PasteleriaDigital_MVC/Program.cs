using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Resend;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using SugarCreamly.Infrastructure.Configuration;
using SugarCreamly.Infrastructure.Data;
using SugarCreamly.Infrastructure.ExternalServices;
using SugarCreamly.Infrastructure.Messaging;
using SugarCreamly.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Leer Settings
builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoSettings")
);

// ?? Registrar MongoClient y IMongoDatabase
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = builder.Configuration.GetSection("MongoSettings").Get<MongoSettings>();
    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var settings = builder.Configuration.GetSection("MongoSettings").Get<MongoSettings>();
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(settings.Database);
});

// Registrar Contexto
builder.Services.AddSingleton<MongoDbContext>();


builder.Services.Configure<ResendClientOptions>(builder.Configuration.GetSection("Resend"));
builder.Services.AddHttpClient<ResendClient>();
builder.Services.AddTransient<IResend>(sp => sp.GetRequiredService<ResendClient>());


// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();

// Repositorios (correcto)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();

// Proveedor de Email usando Resend
builder.Services.AddScoped<IEmailProvider, SugarCreamly.Infrastructure.ExternalServices.ResendEmailProvider>();


// Agregar Seeder
builder.Services.AddTransient<DatabaseSeeder>();

// Notification Gateway
builder.Services.AddScoped<NotificationGateway>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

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
    // El logger formal aún no está disponible o configurado para errores de nivel Program
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
