using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using si730pc2u20241d958.API.BoundedContext.Application.CommandServices;
using si730pc2u20241d958.API.BoundedContext.Application.Internal.CommandServices;
using si730pc2u20241d958.API.BoundedContext.Domain.Repositories;
using si730pc2u20241d958.API.BoundedContext.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using si730pc2u20241d958.API.BoundedContext.Resources;
using si730pc2u20241d958.API.Shared.Domain.Repositories;
using si730pc2u20241d958.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using si730pc2u20241d958.API.Shared.Infrastructure.Mediator.Cortex.Configuration;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using si730pc2u20241d958.API.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using si730pc2u20241d958.API.Shared.Resources;
using si730pc2u20241d958.API.Shared.Resources.Errors;
using ProblemDetailsFactory = si730pc2u20241d958.API.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

// ── Routing + controllers ─────────────────────────────────────────────────
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options =>
        options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

builder.Services.AddProblemDetails();

// ── Database ──────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not configured.");
    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors();
    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// ── Localization (EN default + ES supported) ─────────────────────────────
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
// Add one line per bounded context messages class:
builder.Services.AddSingleton<IStringLocalizer<BoundedContextMessages>, StringLocalizer<BoundedContextMessages>>();

// ── ProblemDetailsFactory ─────────────────────────────────────────────────
builder.Services.AddSingleton<ProblemDetailsFactory>();

// ── Swagger / OpenAPI ─────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title          = "si730pc2u20241d958.API",
        Version        = "v1",
        Description    = "Generic RESTful API — adapt per exam specification.",
        TermsOfService = new Uri("https://example.com/tos"),
        Contact        = new OpenApiContact { Name = "Author Name", Email = "author@example.com" },
        License        = new OpenApiLicense
        {
            Name = "Apache 2.0",
            Url  = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
        }
    });
    options.EnableAnnotations();
});

// ── Dependency injection ──────────────────────────────────────────────────

// Shared
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// BoundedContext
builder.Services.AddScoped<IAggregateRepository, AggregateRepository>();
builder.Services.AddScoped<IAggregateCommandService, AggregateCommandService>();

// Mediator
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddCortexMediator([typeof(Program)]);

// ── Build ─────────────────────────────────────────────────────────────────
var app = builder.Build();

// Auto-apply EF Core migrations on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

app.UseGlobalExceptionHandler();

var supportedCultures = new[] { "en", "es" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
