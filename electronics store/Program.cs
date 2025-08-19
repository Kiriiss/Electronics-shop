using electronics_store.Data;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using electronics_store.Models;
using electronics_store.Interfaces;
using electronics_store.Repositories;
using System.Text.Json.Serialization;
using electronics_store.Models.Seeding;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "ClientPermission",
                      builder =>
                      {
                          builder.WithOrigins(

                           "https://localhost:7234",
                          "https://localhost:7025",
                          "https://localhost:44394",
                           "http://localhost:63342",
                           "https://localhost:44394"
                            );
                          builder.AllowAnyMethod();
                          builder.AllowAnyHeader();
                          builder.AllowCredentials();
                          //builder.WithHeaders("accept", "Content-Type: application/json", "https://localhost", "Access-Control-Allow-Credentials: true");
                      });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")),
    ServiceLifetime.Scoped);

builder.Services.AddIdentity<User, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddDefaultTokenProviders()
                .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
});

builder.Services.AddScoped<RoleManager<IdentityRole>>();
builder.Services.AddScoped<SignInManager<User>>();
builder.Services.AddScoped<UserManager<User>>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

builder.Services.AddControllers()
                .AddJsonOptions(options => {
                    options.JsonSerializerOptions.ReferenceHandler =
                        ReferenceHandler.Preserve;
                    });


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var productRepository = services.GetRequiredService<IProductRepository>();

        var seeder = new Seed(userManager, roleManager, dbContext, productRepository);
        await seeder.Initialize();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка при выполнении сидирования");
    }
}
app.UseCors("ClientPermission");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseAuthentication();
app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Map("/admin", () => {
    var mimeType = "text/html";
    var path = @"admin/html/main.html";
    return Results.File(path, contentType: mimeType);
});

app.Map("/privacy", () => {
    var mimeType = "text/html";
    var path = @"html/Privacy.html";
    return Results.File(path, contentType: mimeType);
});

app.Map("/", () => {
    var mimeType = "text/html";
    var path = @"catalog/html/catalog.html";
    return Results.File(path, contentType: mimeType);
});
app.Map("/register", () => {
    var mimeType = "text/html";
    var path = @"authenticate/html/register.html";
    return Results.File(path, contentType: mimeType);
});
app.Map("/login", () => {
    var mimeType = "text/html";
    var path = @"authenticate/html/login.html";
    return Results.File(path, contentType: mimeType);
});

app.Map("/profile", () => {
    var mimeType = "text/html";
    var path = @"user/html/profile.html";
    return Results.File(path, contentType: mimeType);
});
app.Run();
