using System.Text;
using FluentValidation;
using LoanManagement.App.Behaviors;
using LoanManagement.App.Interfaces;
using LoanManagement.App.UseCases.Loans.Commands.CreateLoan;
using LoanManagement.Infra.Persistence;
using LoanManagement.Infra.Persistence.Repositories;
using LoanManagement.Infra.Persistence.Seed;
using LoanManagement.Infra.Security;
using LoanManagement.Service.WebAPI.Configuration;
using LoanManagement.Service.WebAPI.Middleware;
using LoanManagement.Service.WebAPI.Security;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

// ── Serilog (structured logging) ───────────────────────────────────────────────
var loggerConfiguration = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "LoanManagement.Api")
    .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName);

if (builder.Environment.IsDevelopment())
    // Human-readable console for local development (includes structured properties).
    loggerConfiguration.WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}");
else
    // Compact JSON — one structured event per line, ready for log aggregators.
    loggerConfiguration.WriteTo.Console(new RenderedCompactJsonFormatter());

Log.Logger = loggerConfiguration.CreateLogger();

builder.Host.UseSerilog();

// ── MediatR ──────────────────────────────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateLoanHandler).Assembly));

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));

// ── FluentValidation ─────────────────────────────────────────────────────────
builder.Services.AddValidatorsFromAssembly(typeof(CreateLoanValidator).Assembly);

// ── Database ─────────────────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
        options.UseSqlite(connectionString);
    else
        options.UseSqlServer(connectionString);
});

// ── Repositories ─────────────────────────────────────────────────────────────
builder.Services.AddScoped<ILoanRepository, LoanRepository>();

// ── API ──────────────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Loan Management API",
        Version = "v1",
        Description = "RESTful API for managing loan applications — built with .NET 10 Clean Architecture."
    });
    c.EnableAnnotations();

    // JWT bearer support so the "Authorize" button works in Swagger UI.
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Paste the JWT returned by POST /auth/login (no need to prefix with 'Bearer').",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ── CORS ──────────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(
                "http://localhost:4200",  // Angular dev server
                "http://localhost:80")    // Angular in Docker (future)
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ── Authentication & Authorization (JWT) ───────────────────────────────────────
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName));

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("Missing 'Jwt' configuration section.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer      = jwtSettings.Issuer,
            ValidAudience    = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ClockSkew        = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

// ── Security services ──────────────────────────────────────────────────────────
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

var app = builder.Build();

// ── Seed database ─────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var context    = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher     = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    var seedLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    await DbSeeder.SeedAsync(context, seedLogger);

    var adminUser = builder.Configuration["Auth:Admin:Username"] ?? "admin";
    var adminPass = builder.Configuration["Auth:Admin:Password"] ?? "Admin@123";
    await DbSeeder.SeedAdminUserAsync(context, hasher, adminUser, adminPass, seedLogger);
}

// ── Middleware pipeline ───────────────────────────────────────────────────────
// Serilog request logging wraps the exception middleware so it records the final,
// handled status code (e.g. 400/401) instead of treating handled exceptions as 500s.
app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("UserName", httpContext.User.Identity?.Name ?? "anonymous");
    };
});
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Loan Management API v1");
        c.RoutePrefix = "swagger";
    });

    // Scalar API reference — modern UI over the same Swashbuckle OpenAPI document.
    // UI at /scalar; reads the "v1" document from /swagger/v1/swagger.json.
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Loan Management API")
            .WithTheme(ScalarTheme.Purple)
            .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json");
    });
}

app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

Log.Information("🚀 Loan Management API started on {Urls}", 
    string.Join(", ", builder.WebHost.GetSetting("urls")?.Split(";") ?? ["http://localhost:8080"]));

app.Run();

// Expose for integration tests
public partial class Program { }
