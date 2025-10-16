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
builder.Services.AddSingleton<IUserList, UserList>();
builder.Services.AddScoped<UserService>();
builder.Services.AddSingleton<AuditService>();
builder.Services.AddSingleton<CatalogueList>();
builder.Services.AddSingleton<ICatalogueList>(sp => sp.GetRequiredService<CatalogueList>());
builder.Services.AddSingleton<CatalogueServices>();
builder.Services.AddSingleton<CsvImportService>();

// Session storage + SessionLogic
builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddScoped<SessionLogic>();


// AuthService debe ser SCOPED porque usa SessionLogic (scoped)
builder.Services.AddScoped<AuthService>();


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{ 
    var userService = scope.ServiceProvider.GetRequiredService<UserService>();
    userService.CreateFirstUser("FirstUser", "AllPriviliges", "admin@mail.com", new DateTime(1988, 7, 10), "Admin.123");
}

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