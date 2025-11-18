
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Product_Configurator_Backend.Data;
using Product_Configurator_Backend.Interfaces.SuperAdmin;
using Product_Configurator_Backend.Models;
using Product_Configurator_Backend.Services;
using Product_Configurator_Backend.Services.SuperAdmin;

var builder = WebApplication.CreateBuilder(args);

/*builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8080);  // listens on all network interfaces
    options.ListenAnyIP(8081);  // if you use HTTPS or a second port
});*/


// --- Configuration ---
builder.Services.Configure<BackendOptions>(
    builder.Configuration.GetSection("ProductConfigurator"));
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<GoogleAuthSettings>(
    builder.Configuration.GetSection("Authentication:Google"));
builder.Services.Configure<GoogleRecaptchaSettings>(
    builder.Configuration.GetSection("GoogleRecaptcha"));

// --- Services ---
builder.Services.ConfigureDbContext(builder.Configuration);
builder.Services.ConfigureIdentity();

builder.Services.ConfigureJwtAndGoogle(builder.Configuration);

builder.Services.AddControllers();
builder.Services.ConfigureSwagger();
builder.Services.ConfigureCors();

builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddTransient<BackendService>();
builder.Services.AddHttpClient(); // For reCAPTCHA

builder.Services.AddScoped<ILoginAuditService, LoginAuditService>();
builder.Services.AddScoped<IExternalLoginService, ExternalLoginService>();
builder.Services.AddHttpContextAccessor(); // Required for IP/User-Agent
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IEmailService, UserRegister_Email_Confirmation>();

builder.Services.AddScoped<ISuperAdminUserService, SuperAdminUserService>();
builder.Services.AddScoped<ISuperAdminAssignAdminService, SuperAdminAssignAdminService>();
builder.Services.AddScoped<ISuperAdminLogService, SuperAdminLogService>();


var app = builder.Build();

await ApplyMigrationsAsync(app);

// --- Middleware ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Configurator API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowFrontend");

app.UseCors(builder =>
{
    builder.AllowAnyOrigin()
           .AllowAnyHeader()
           .AllowAnyMethod();
});
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Run the Identity Seeder on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    await IdentitySeeder.SeedRolesAndUsersAsync(userManager, roleManager);
}

app.Run();

async Task ApplyMigrationsAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    var retries = 10;
    while (retries > 0)
    {
        try
        {
            // Ensure DB exists
            //await db.Database.EnsureCreatedAsync();

            // Apply migrations
            await db.Database.MigrateAsync();
            Console.WriteLine("Database migrated successfully.");
            break;
        }
        catch (MySqlException ex)
        {
            retries--;
            Console.WriteLine($"MySQL not ready yet ({ex.Message}), retries left: {retries}");
            if (retries == 0) throw;
            await Task.Delay(5000); // wait 5 seconds before retry
        }
    }
}