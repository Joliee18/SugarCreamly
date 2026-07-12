var builder = WebApplication.CreateBuilder(args);

// Registrar YARP Reverse Proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseHttpsRedirection();

// Mapear rutas del Proxy Reverso
app.MapReverseProxy();

app.Run();
