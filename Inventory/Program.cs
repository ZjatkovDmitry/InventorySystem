using Inventory.Components;
using Inventory.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var fileName = builder.Configuration["Inventory:File"] ?? "App_Data/inventory.json";
var path = Path.Combine(builder.Environment.ContentRootPath, fileName);
bool demo = builder.Configuration.GetValue("Inventory:Demo", true);

// Один экземпляр на сервер обслуживает все вкладки и сеансы Blazor.
builder.Services.AddSingleton<IInventoryService>(_ =>
    new InventoryService(new InventoryFile(path), demo));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error", createScopeForErrors: true);

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
