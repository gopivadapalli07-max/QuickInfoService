using QuickInfoService.Components;
using QuickInfoService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<QuickInfoService.Services.QuickInfoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapGet("/api/quick-info", (QuickInfoService.Services.QuickInfoService service) => service.GetAll());
app.MapGet("/api/quick-info/{term}", (string term, QuickInfoService.Services.QuickInfoService service) =>
{
    var entry = service.Find(term);
    return entry is null
        ? Results.NotFound(new { message = $"No quick info found for '{term}'." })
        : Results.Ok(entry);
});
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
