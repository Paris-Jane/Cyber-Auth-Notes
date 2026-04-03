// =============================================================================
// PURPOSE:
//   Central hosting setup for the teaching API: EF Core + ASP.NET Core Identity
//   (including mapped /api/auth endpoints), optional Google external login,
//   authorization policies, auth cookie hardening, CORS, security headers, and
//   startup seeding of roles/admin. Commented blocks preserve the instructor's
//   original boilerplate for comparison—leave them commented unless you merge
//   them back on purpose.
//
// CUSTOMIZE FOR A NEW PROJECT:
//   - Replace namespace RootkitAuth.API.* with your project's root namespace.
//   - Uncomment/restore a full WebApplication builder (var builder / var app)
//     and merge the *active* service registrations below into that template.
//   - Add variables such as googleClientId, googleClientSecret, frontendUrl,
//     FrontendCorsPolicy from builder.Configuration (see commented lines).
//   - Point ConnectionStrings and FrontendUrl at your environments.
//   - Re-enable UseHttpsRedirection, UseHsts, UseCors, MapControllers, etc.,
//     when your app needs them alongside Identity.
// =============================================================================
// using Microsoft.EntityFrameworkCore;
// using RootkitAuth.API.Data;
using Microsoft.AspNetCore.Identity; // Identity types (roles, cookie options, IdentityConstants)
using RootkitAuth.API.Infrastructure; // SecurityHeaders middleware extension
using Microsoft.AspNetCore.Authentication.Google; // GoogleDefaults, external auth handler


// var builder = WebApplication.CreateBuilder(args);
// const string FrontendCorsPolicy = "FrontendClient";
// const string DefaultFrontendUrl = "http://localhost:3000";
// var frontendUrl = builder.Configuration["FrontendUrl"] ?? DefaultFrontendUrl;
// var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
// var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

// builder.Services.AddControllers();
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

// builder.Services.AddDbContext<RootbeerDbContext>(options =>
//     options.UseSqlite(builder.Configuration.GetConnectionString("RootkitAuthConnection")));

// Registers the Identity database (SQLite file from appsettings connection string).
builder.Services.AddDbContext<AuthIdentityDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RootkitIdentityConnection")));

// Identity with API-style endpoints (register/login/2fa) + role store + EF persistence.
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AuthIdentityDbContext>();

// External login only when Google client id/secret exist (typically user secrets / env).
if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret))
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleClientId;
            options.ClientSecret = googleClientSecret;
            // Correlation/external cookie used by Identity before linking to the local user.
            options.SignInScheme = IdentityConstants.ExternalScheme;
            options.CallbackPath = "/signin-google";
        });
}

// Named policy used by [Authorize(Policy = "...")] on controllers.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthPolicies.ManageCatalog, policy => policy.RequireRole(AuthRoles.Admin));
});

// Password complexity for teaching—tighten for production (and consider lockout).
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 14;
    options.Password.RequiredUniqueChars = 1;
});

// Auth cookie flags: HttpOnly mitigates XSS theft; SameSite reduces CSRF surface;
// SecurePolicy.Always expects HTTPS (dev certs or reverse proxy TLS).
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

// SPA on a different origin must send cookies: AllowCredentials + explicit origin (not *).
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins(frontendUrl)
            .AllowCredentials()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// var app = builder.Build();

// One-time seed: ensure roles exist and ensure a configured admin account is in Admin role.
using (var scope = app.Services.CreateScope())
{
    await AuthIdentityGenerator.GenerateDefaultIdentityAsync(scope.ServiceProvider, app.Configuration);
    }

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// if (!app.Environment.IsDevelopment())
// {
//     app.UseHsts();
// }

// Adds Content-Security-Policy (see SecurityHeaders.cs); skips strict CSP on /swagger in dev.
app.UseSecurityHeaders();
// app.UseCors(FrontendCorsPolicy);
// app.UseHttpsRedirection();
// Authentication must run before endpoints that read User / issue challenges.
app.UseAuthentication();
// app.UseAuthorization();
// app.MapControllers();
// Exposes /api/auth/register, /api/auth/login, /api/auth/manage/2fa, etc.
app.MapGroup("/api/auth").MapIdentityApi<ApplicationUser>(); 
// app.Run();