using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Infrastructure.DependencyInjection;
using OrderManagement.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ── Services ────────────────────────────────────────────────────────────────

builder.Services.AddControllers();

// Application layer: MediatR + FluentValidation + pipeline behaviors
builder.Services.AddApplication();

// Infrastructure layer: EF Core + UnitOfWork
builder.Services.AddInfrastructure(builder.Configuration);

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Order Management API",
        Version = "v1",
        Description = "A mini Order Management System demonstrating Clean Architecture, CQRS, DDD, FluentValidation, and Repository/UoW patterns."
    });

    // Include XML comments if present (optional, improves Swagger docs)
    // var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    // var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    // options.IncludeXmlComments(xmlPath);
});

// Use .NET's built-in logging (ILogger<T>) — no third-party required
builder.Logging.AddConsole();

// ── Middleware ───────────────────────────────────────────────────────────────

var app = builder.Build();

// Auto-apply EF migrations on startup (convenient for development)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var provider = config["DatabaseProvider"] ?? "Sqlite";

    if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        db.Database.Migrate();
    }
    else
    {
        db.Database.EnsureCreated();
    }
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Order Management API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger at root
    });
}

app.UseMiddleware<OrderManagement.API.Middleware.GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Make Program accessible for integration tests
public partial class Program { }
