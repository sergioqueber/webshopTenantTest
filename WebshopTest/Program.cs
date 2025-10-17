using Microsoft.EntityFrameworkCore;
using WebshopTest.Components;
using WebshopTest.Data;
using WebshopTest.Multitenancy;
using WebshopTest.Services;

var builder = WebApplication.CreateBuilder(args);

// Register multitenancy services
builder.Services.AddScoped<ICurrentTenant, CurrentTenant>();
builder.Services.AddScoped<ITenantStore, EfTenantStore>();
builder.Services.AddScoped<TenantSaveChangesInterceptor>();

// Register business services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ITenantService, TenantService>();

// Configure Entity Framework with SQLite
builder.Services.AddDbContext<AppDbContext>((sp, opts) =>
{
    opts.UseSqlite(builder.Configuration.GetConnectionString("Default"));
    opts.AddInterceptors(sp.GetRequiredService<TenantSaveChangesInterceptor>());
});

// Add MVC and Blazor services
builder.Services.AddControllers();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient();

var app = builder.Build();

// Apply tenant resolution middleware early in the pipeline
app.UseMiddleware<TenantMiddleware>();

// Initialize database and seed demo data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await Seeder.SeedAsync(db);
}

// Configure middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();

// Map endpoints
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
