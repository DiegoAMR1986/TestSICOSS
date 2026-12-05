using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using TestSICOSS.Components;
using TestSICOSS.Data;
using TestSICOSS.Data.Interface;
using TestSICOSS.Mappers;
using TestSICOSS.Models;
using TestSICOSS.Tools;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContext<BddpruebaSicossContext>(options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));   
    }
        );
builder.Services.AddScoped<IAuthRepository, AuthRepository>(); 
builder.Services.AddScoped<IApiRepository, ApiRepository>();
builder.Services.AddAutoMapper(cfg =>
{
    // 1. Permite colecciones nulas en lugar de generar listas vacías
    cfg.AllowNullCollections = true; 
    
    // 2. Deshabilita el mapeo automático de métodos (tu solución)
    cfg.ShouldMapMethod = (m => false); 
    
    // 3. Añade tu perfil de mapeo personalizado
    cfg.AddProfile<AutoMapperProfiles>(); 
    
    // NOTA: Si tienes múltiples perfiles en el mismo ensamblado, 
    // puedes usar alternativamente: cfg.AddMaps(typeof(Program).Assembly);
});

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddValidation();

builder.Services.AddBlazoredSessionStorage();
builder.Services.AddScoped<AuthenticationStateProvider, AutenticacionTools>();
builder.Services.AddAuthorizationCore();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAntiforgery();
app.MapControllers();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
