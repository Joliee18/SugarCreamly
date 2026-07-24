using SugarCreamly.Domain.Interfaces;
using SugarCreamly_PasteleriaDigital_MVC.HttpServices;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Register IHttpContextAccessor for JWT cookie reading
builder.Services.AddHttpContextAccessor();

// Register JwtAuthorizationHandler
builder.Services.AddTransient<JwtAuthorizationHandler>();

// Register HTTP clients with JWT authorization handler
var gatewayUrl = builder.Configuration["GatewayUrl"] ?? "http://localhost:5000/";
builder.Services.AddHttpClient<IProductService, HttpProductService>(client =>
{
    client.BaseAddress = new Uri(gatewayUrl);
}).AddHttpMessageHandler<JwtAuthorizationHandler>();

builder.Services.AddHttpClient<IOrderService, HttpOrderService>(client =>
{
    client.BaseAddress = new Uri(gatewayUrl);
}).AddHttpMessageHandler<JwtAuthorizationHandler>();

builder.Services.AddHttpClient<IInventoryService, HttpInventoryService>(client =>
{
    client.BaseAddress = new Uri(gatewayUrl);
}).AddHttpMessageHandler<JwtAuthorizationHandler>();

builder.Services.AddHttpClient<INotificationService, HttpNotificationService>(client =>
{
    client.BaseAddress = new Uri(gatewayUrl);
}).AddHttpMessageHandler<JwtAuthorizationHandler>();

builder.Services.AddHttpClient<IUserService, HttpUserService>(client =>
{
    client.BaseAddress = new Uri(gatewayUrl);
}).AddHttpMessageHandler<JwtAuthorizationHandler>();

// Recommendation service
builder.Services.AddScoped<IRecommendationService, HttpRecommendationService>();

// Controllers + Views
builder.Services.AddControllersWithViews();

// Health Checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("MVC Frontend OK"));

// Cookie Authentication for MVC frontend
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHealthChecks("/health");

app.Run();
