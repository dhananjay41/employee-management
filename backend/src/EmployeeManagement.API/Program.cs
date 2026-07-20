using EmployeeManagement.API.Middlewares;
using EmployeeManagement.API.Services;
using EmployeeManagement.Application.Extensions;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure.Extensions;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ========== Serilog ==========
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Host.UseSerilog();

// ========== Services ==========

// Application Layer
builder.Services.AddApplicationServices();

// Infrastructure (DbContext, Repositories, Auth, JWT)
builder.Services.AddInfrastructureServices(builder.Configuration);

// HTTP Context & Current User
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Controllers
builder.Services.AddControllers();

// CORS
var allowedOrigins = builder.Configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000", "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Employee Management API",
        Version = "v1",
        Description = "Production-ready Employee Management System API"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and your JWT token.\nExample: Bearer eyJhbGciOi..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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

// Health Checks
builder.Services.AddHealthChecks()
    .AddSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")!,
        name: "sqlserver",
        tags: new[] { "db", "sql" });

// Memory Cache
builder.Services.AddMemoryCache();

// ========== Build ==========
var app = builder.Build();

// ========== Middleware Pipeline ==========

// Global Exception Handling (first in pipeline)
app.UseMiddleware<GlobalExceptionMiddleware>();

// Swagger (all environments for now)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee Management API v1");
    c.RoutePrefix = "swagger";
});

// CORS
app.UseCors("AllowFrontend");

// Serve static files for uploaded photos
var uploadsDir = builder.Configuration["FileStorage:UploadDirectory"] ?? "Uploads/Photos";
var fullUploadsPath = Path.Combine(Directory.GetCurrentDirectory(), uploadsDir);
if (!Directory.Exists(fullUploadsPath)) Directory.CreateDirectory(fullUploadsPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(fullUploadsPath),
    RequestPath = "/uploads/photos"
});

// Auth
app.UseAuthentication();
app.UseAuthorization();

// Health Check
app.MapHealthChecks("/health");

// Controllers
app.MapControllers();

// Serilog request logging
app.UseSerilogRequestLogging();

// ========== Database Seed ==========
await DatabaseSeeder.SeedAsync(app.Services);

// ========== Run ==========
Log.Information("Employee Management API starting on {Urls}", string.Join(", ", app.Urls));
app.Run();
