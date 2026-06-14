using System;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Identity.Web;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.AddPrototypeOrder;
using PrototypingAndTestingRotoDST.Infrastructure;
using PrototypingAndTestingRotoDST.Infrastructure.Behaviours;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using YourProject.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ---------- CONSTANTS ----------
const long TenGiB = 10L * 1024 * 1024 * 1024;

// ---------- FEATURE FLAG: Entra ID vs ASP.NET Identity ----------
var useEntraId = builder.Configuration.GetValue<bool>("Authentication:UseEntraId");

// ---------- Logging ----------
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// ---------- DbContext ----------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------- IApplicationDbContext ----------
builder.Services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

// ---------- Identity vs Entra ID ----------
if (!useEntraId)
{
    // ===== DEVELOPMENT / LOCAL: classic ASP.NET Identity with cookie login =====
    builder.Services
        .AddDefaultIdentity<ApplicationUser>(options =>
        {
            // // Password options for local dev accounts
            options.SignIn.RequireConfirmedAccount = false;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireDigit = false;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>();

    builder.Services.ConfigureApplicationCookie(o =>
    {
        o.LoginPath = "/Identity/Account/Login";
        o.AccessDeniedPath = "/Identity/Account/AccessDenied";
        o.SlidingExpiration = true;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
}
else
{
    // ===== PRODUCTION / DEV-ENTRA: Entra ID (Azure AD) + IdentityCore for user data =====

    // // IdentityCore provides UserManager / RoleManager and AspNetUsers schema
    builder.Services
        .AddIdentityCore<ApplicationUser>(options =>
        {
            // // Password options are mostly irrelevant for Entra, but required by IdentityCore
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireDigit = false;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddSignInManager(); // // needed for DI (e.g. in _LoginPartial)

    // // Authentication via Entra ID (OpenID Connect)
    builder.Services
        .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("EntraId"));

    builder.Services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
    {
        // // Roles are in ClaimTypes.Role for Entra tokens
        options.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;

        options.Events = new OpenIdConnectEvents
        {
            OnTokenValidated = async context =>
            {
                // // Create a scoped service provider to resolve IUserSynchronizationService
                var scopeFactory = context.HttpContext.RequestServices.GetRequiredService<IServiceScopeFactory>();
                using var scope = scopeFactory.CreateScope();

                var syncService = scope.ServiceProvider.GetRequiredService<IUserSynchronizationService>();

                // // Ensure ApplicationUser exists and roles are synchronized
                await syncService.EnsureUserExistsAsync(context.Principal!);
            }
        };
    });
}

// ---------- Authorization ----------
// // Use FallbackPolicy so every endpoint requires authenticated user by default
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// ---------- MVC + Razor Pages + FluentValidation ----------
builder.Services.AddControllersWithViews()
    .AddFluentValidation(fv =>
    {
        fv.RegisterValidatorsFromAssemblyContaining<Program>();
        fv.DisableDataAnnotationsValidation = true;
    });

// Razor Pages – allow anonymous access to Identity area (login, register, etc.)
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToAreaFolder("Identity", "/Account");
})
.AddFluentValidation(fv =>
{
    fv.RegisterValidatorsFromAssemblyContaining<Program>();
    fv.DisableDataAnnotationsValidation = true;
});

builder.Services.AddValidatorsFromAssemblyContaining<CreateTestOrderDtoValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<AddPrototypeOrderValidator>();

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ---------- MediatR ----------
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// ---------- Custom Services ----------
builder.Services.AddProjectServices();
builder.Services.AddInfrastructure(builder.Configuration);

// ---------- HttpClient(s) ----------
builder.Services.AddHttpClient<ITextTranslationService, AzureTextTranslationService>(client =>
{
    client.BaseAddress = new Uri("https://api.cognitive.microsofttranslator.com/");
});

builder.Services.AddHttpContextAccessor();

// ---------- Cosmos DB ----------
builder.Services.AddSingleton<ICosmosDbService, CosmosDbService>();

// ---------- HEALTH CHECKS (Professional: live + ready) ----------
// // - live: only checks the app process ("self")
// // - ready: checks dependencies needed before swapping to production (Blob + Cosmos), but NO SQL here
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live", "ready" })
    .AddCheck<BlobStorageHealthCheck>("blob-storage", tags: new[] { "ready" })
    .AddCheck<CosmosDbHealthCheck>("cosmos-db", tags: new[] { "ready" });

// ---------- LARGE UPLOADS ----------
builder.Services.Configure<FormOptions>(o => { o.MultipartBodyLengthLimit = TenGiB; });
builder.WebHost.ConfigureKestrel(o => { o.Limits.MaxRequestBodySize = TenGiB; });
builder.Services.Configure<Microsoft.AspNetCore.Builder.IISServerOptions>(o => { o.MaxRequestBodySize = TenGiB; });

// ---------- Antiforgery ----------
builder.Services.AddAntiforgery(o => { o.HeaderName = "RequestVerificationToken"; });

var app = builder.Build();

// ---------- Middleware ----------
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// In dev: when user is already logged in, don't allow access to /Identity/Account/Login
// In prod (Entra) this path should not be used, but middleware is harmless.
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/Identity/Account/Login") &&
        context.User.Identity?.IsAuthenticated == true)
    {
        context.Response.Redirect("/");
        return;
    }
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

// ---------- HEALTH ENDPOINTS (Anonymous + JSON) ----------
// // Important: FallbackPolicy requires auth, so we must explicitly AllowAnonymous on these endpoints.
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains("live"),
    ResponseWriter = WriteHealthJsonResponse
}).AllowAnonymous();

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains("ready"),
    ResponseWriter = WriteHealthJsonResponse
}).AllowAnonymous();

// (Optional) A single endpoint that aggregates everything
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = WriteHealthJsonResponse
}).AllowAnonymous();

app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == 403)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

        logger.LogWarning("403 Forbidden for path {Path}. User: {User}, Roles: {Roles}",
            context.Request.Path,
            context.User.Identity?.Name ?? "anonymous",
            string.Join(", ", context.User.Claims
                .Where(c => c.Type == ClaimTypes.Role || c.Type == "roles")
                .Select(c => c.Value)));
    }
});

app.MapRazorPages(); // Identity UI lives here (dev); in prod practically not used.

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapGet("/debug/claims", (ClaimsPrincipal user) =>
{
    return string.Join("\n", user.Claims.Select(c => $"{c.Type} = {c.Value}"));
});

// ---------- Local function: Health JSON response writer ----------
static Task WriteHealthJsonResponse(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json; charset=utf-8";

    var payload = new
    {
        status = report.Status.ToString(),
        totalDurationMs = report.TotalDuration.TotalMilliseconds,
        checks = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            durationMs = e.Value.Duration.TotalMilliseconds,
            description = e.Value.Description,
            error = e.Value.Exception?.Message
        })
    };

    // // Keep JSON stable and easy for pipelines to parse
    var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
    {
        WriteIndented = true
    });

    return context.Response.WriteAsync(json);
}

app.Run();


// NOTE:
// You must add the classes: BlobStorageHealthCheck and CosmosDbHealthCheck.
// We'll do that in the next step (separate files), using your current configuration model.
