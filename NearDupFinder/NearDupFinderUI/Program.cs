

using NearDupFinderUI.Components;
using Repository;
using Services;
using Repository.Interfaces;




var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddScoped<Repository.Interfaces.IUserList, Repository.UserList>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<Repository.Interfaces.ICatalogueList, Repository.CatalogueList>();
builder.Services.AddScoped<CatalogueServices>();
builder.Services.AddSingleton<Services.AuthService>();


var app = builder.Build();


//usar Service ->  builder.Services.AddSingleton<UserService>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();