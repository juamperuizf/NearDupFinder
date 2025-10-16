using Repository;
using Services;
using Repository.Interfaces;
using NearDupFinderUI.Data;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Services.Audit;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();



// Repositorios y servicios de dominio
builder.Services.AddScoped<IUserList, UserList>();
builder.Services.AddScoped<UserService>();
builder.Services.AddSingleton<ICatalogueList, CatalogueList>();
builder.Services.AddSingleton<AuditService>();
builder.Services.AddSingleton<CatalogueList>();
builder.Services.AddSingleton<Services.CatalogueServices>();



// Session storage + SessionLogic
builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddScoped<SessionLogic>();


// AuthService debe ser SCOPED porque usa SessionLogic (scoped)
builder.Services.AddScoped<AuthService>();


var app = builder.Build();


// Middleware estándar
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");


app.Run();