using Frontend.Components;
using Logging;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContext<SqlContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
    ,providerOptions => providerOptions.EnableRetryOnFailure()));
builder.Services.AddScoped<CatalogRepository>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddSingleton<SessionRepository>();
builder.Services.AddScoped<DuplicateRepository>();
builder.Services.AddScoped<NotificationRepository>();
builder.Services.AddSingleton<UserProvider>();
builder.Services.AddSingleton<AuditLogger>();
builder.Services.AddScoped<ItemRepository>();
builder.Services.AddScoped<ClusterRepository>();
builder.Services.AddScoped<ItemService>();
builder.Services.AddScoped<IAuditExportService, AuditExportService>();

var app = builder.Build();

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