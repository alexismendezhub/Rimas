using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Rimas.Application.Models;
using Rimas.Application.Services.iup;
using Rimas.Managers.iup;
using Rimas.Persistence.Data;
using Rimas.Persistence.UoW;
using Rimas.Server;
using Rimas.Server.Data;
using Rimas.Server.Middleware;
using Rimas.Server.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;

var logger = LoggerFactory.Create(config =>
{
    config.AddConsole();
}).CreateLogger("Program");

try
{

    // Add services to the container.
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "ConnectionStrings:DefaultConnection is required. Configure it through appsettings, User Secrets, or environment variables.");
    }

    var jwtKey = configuration["Jwt:Key"];
    if (string.IsNullOrWhiteSpace(jwtKey))
    {
        throw new InvalidOperationException(
            "Jwt:Key is required. Configure it through appsettings, User Secrets, or environment variables.");
    }

    builder.Services.AddControllersWithViews();
    builder.Services.AddRazorPages();

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));

    builder.Services.AddDbContext<iUpContext>(options =>
        options.UseSqlServer(connectionString));

    builder.Services.AddScoped<IiUpContext>(serviceProvider =>
        serviceProvider.GetRequiredService<iUpContext>());
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

    builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders()
        .AddDefaultUI();

    #region Authentication
    builder.Services.AddAuthentication(option =>
    {
        option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

    }).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
    #endregion

    builder.Services.Configure<IdentityOptions>(options =>
    {
        // Configure Identity to use the same JWT claims as OpenIddict instead
        // of the legacy WS-Federation claims it uses by default (ClaimTypes),
        // which saves you from doing the mapping in your authorization controller.
        options.ClaimsIdentity.UserNameClaimType = ClaimTypes.Name;
        options.ClaimsIdentity.UserIdClaimType = ClaimTypes.Email;
        options.ClaimsIdentity.RoleClaimType = ClaimTypes.Role;
        options.ClaimsIdentity.EmailClaimType = ClaimTypes.Email;

        // Note: to require account confirmation before login,
        // register an email sender service (IEmailSender) and
        // set options.SignIn.RequireConfirmedAccount to true.
        //
        // For more information, visit https://aka.ms/aspaccountconf.
        options.SignIn.RequireConfirmedAccount = false;

        // Password settings
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    });

    builder.Services.Configure<FormOptions>(o =>
    {
        o.ValueLengthLimit = int.MaxValue;
        o.MultipartBodyLengthLimit = long.MaxValue;
        //o.MemoryBufferThreshold = int.MaxValue;
    });

    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        serverOptions.Limits.MaxRequestBodySize = long.MaxValue;
        serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(25);
    });

    builder.Logging.ClearProviders().AddConsole();

    // Persistence
    builder.Services.AddScoped(typeof(IiUpRepository<,>), typeof(iUpRepository<,>));
    builder.Services.AddScoped<IiUpUnitOfWork, iUpUnitOfWork>();

    // Application
    builder.Services.AddScoped<IPlatformsControllerService, PlatformsControllerService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<INoReferenceControllerService, NoReferenceControllerService>();

    // Managers
    builder.Services.AddScoped<IUploadManager, UploadManager>();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseMigrationsEndPoint();
    }
    else
    {
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseCors("CorsPolicy");

    app.UseStaticFiles();
//app.UseStaticFiles(new StaticFileOptions()
//{
//    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"cache")),
//    RequestPath = new PathString("/cache")
//});

app.UseRouting();

    //app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action=Index}/{id?}");
    app.MapRazorPages();

    app.MapFallbackToFile("index.html");

    app.UseMiddleware<JWTMiddleware>();

    app.Run();

}
catch (Exception ex)
{
    logger.LogCritical(ex, ex.ToString());
}