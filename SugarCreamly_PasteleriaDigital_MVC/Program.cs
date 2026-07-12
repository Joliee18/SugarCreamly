using SugarCreamly.Domain.Interfaces;
using SugarCreamly_PasteleriaDigital_MVC.HttpServices;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Registrar clientes HTTP que consumen los microservicios a través del API Gateway YARP (puerto 5000 - HTTP para evitar errores SSL)
builder.Services.AddHttpClient<IProductService, HttpProductService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/");
});
builder.Services.AddHttpClient<IOrderService, HttpOrderService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/");
});
builder.Services.AddHttpClient<IInventoryService, HttpInventoryService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/");
});
builder.Services.AddHttpClient<INotificationService, HttpNotificationService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/");
});
builder.Services.AddHttpClient<IUserService, HttpUserService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/");
});

// Servicio de recomendaciones
builder.Services.AddScoped<IRecommendationService, HttpRecommendationService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
