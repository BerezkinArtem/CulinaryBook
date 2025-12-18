using CulinaryBook.Components;
using CulinaryBook.Data.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Регистрация наших сервисов
builder.Services.AddScoped<IRecipeService, RecipeService>();  // Изменил RecipesService на RecipeService

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Используйте правильный корневой компонент
app.MapRazorComponents<App>()  // Убрал Components.
    .AddInteractiveServerRenderMode();

app.Run();