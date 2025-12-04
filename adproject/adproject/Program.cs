using adproject.Components;
using adproject.Services;

var builder = WebApplication.CreateBuilder(args);

// Регистрируем Razor-компоненты (серверный Blazor)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Наши сервисы для AD
builder.Services.AddSingleton<AdUserService>();
builder.Services.AddSingleton<AdGroupService>();
builder.Services.AddSingleton<PunchService>();


var app = builder.Build();

// Конфигурация HTTP-пайплайна
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
