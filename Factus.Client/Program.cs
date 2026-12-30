using Factus.Client.Components;
using Factus.Client.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Trazos.UI;
using Trazos.UI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Los formularios admiten archivos (logo, PDF en base64) que viajan por el circuito.
builder.Services.AddSignalR(options => options.MaximumReceiveMessageSize = 1024 * 1024);

builder.Services.AddTrazosUI(options => options.Localization = TrazosLocalization.Spanish());
builder.Services.AddScoped<FactusSession>();

builder.Services.AddHealthChecks();

// Las credenciales recordadas se cifran con estas claves: deben sobrevivir a un despliegue.
if (builder.Configuration["Claves"] is { Length: > 0 } keys)
    builder.Services.AddDataProtection().SetApplicationName("Factus.Client").PersistKeysToFileSystem(new DirectoryInfo(keys));

// El túnel termina HTTPS. El contenedor solo escucha en el servidor local, así que se acepta su encabezado.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/error", createScopeForErrors: true);

app.Use((context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    return next();
});

app.UseAntiforgery();
app.MapHealthChecks("/health");
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
