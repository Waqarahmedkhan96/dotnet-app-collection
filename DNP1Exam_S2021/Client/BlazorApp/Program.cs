using BlazorApp.Components;
using BlazorApp.Services.Interfaces;
using BlazorApp.Services.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Razor Components (Blazor Server)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient -> WebApi (HTTP) - Update according to project setup
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5120/")
});

// Application services - Update according to project setup
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<ITeamService, TeamService>();

var app = builder.Build();

// ❌ HTTPS redirection removed (HTTP-only setup)
// ❌ HSTS removed
// ❌ Error pages not needed for exam

app.UseAntiforgery(); // OK to keep (harmless, default Blazor)

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
