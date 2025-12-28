using BlazorApp.Components;
using BlazorApp.Services.Interfaces;
using BlazorApp.Services.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Razor Components (Blazor Server)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient -> WebApi (HTTP)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5120/")
});

// Application services
builder.Services.AddScoped<IChildService, ChildService>();
builder.Services.AddScoped<IToyService, ToyService>();

var app = builder.Build();

// ❌ HTTPS redirection removed (HTTP-only setup)
// ❌ HSTS removed
// ❌ Error pages not needed for exam

app.UseAntiforgery(); // OK to keep (harmless, default Blazor)

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
