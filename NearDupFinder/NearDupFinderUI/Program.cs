using Repository;
using Services;
using Repository.Interfaces;
using NearDupFinderUI.Data;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using Repository.SqlRepository;
using Services.Audit;
using CatalogueRepository = Repository.SqlRepository.CatalogueRepository;
using UserRepository = Repository.SqlRepository.UserRepository;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddDbContext<SqlContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure()
    );
    
});

// Repositorios y servicios de dominio
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<AuditService>();


builder.Services.AddScoped<ICatalogueRepository, CatalogueRepository>();
builder.Services.AddScoped<CatalogueServices>();

//COMENTADO TEMPORALMENTE
//builder.Services.AddSingleton<CsvImportService>();

// Session storage + SessionLogic
builder.Services.AddScoped<SessionLogic>();
builder.Services.AddScoped<ProtectedSessionStorage>();

// AuthService debe ser SCOPED porque usa SessionLogic (scoped)
builder.Services.AddScoped<AuthService>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SqlContext>();
    context.Database.Migrate();
     
}

/*
     
        var userService = scope.ServiceProvider.GetRequiredService<UserService>();
                     userService.CreateFirstUser("FirstUser", "AllPriviliges", "admin@mail.com", new DateTime(1988, 7, 10), "Admin.123");
              
                      
*/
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