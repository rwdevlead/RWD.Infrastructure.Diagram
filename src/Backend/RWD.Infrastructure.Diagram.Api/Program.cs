using Microsoft.EntityFrameworkCore;
using RWD.Infrastructure.Diagram.Api.Endpoints;
using RWD.Infrastructure.Diagram.Core.Domain.Interfaces;
using RWD.Infrastructure.Diagram.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Connection String — supports sqlite:/// URIs, raw paths, and share-safe defaults
// ---------------------------------------------------------------------------
var poolingConfig = builder.Configuration["DATABASE_POOLING"];
bool? pooling = bool.TryParse(poolingConfig, out var parsedPooling) ? parsedPooling : null;
var busyTimeoutMs = int.TryParse(builder.Configuration["DATABASE_BUSY_TIMEOUT_MS"], out var parsedTimeout)
    ? parsedTimeout
    : SqliteConnectionHelper.DefaultBusyTimeoutMs;
var journalModeSql = SqliteConnectionHelper.GetJournalModePragmaSql(builder.Configuration["DATABASE_JOURNAL_MODE"]);

var connectionString = SqliteConnectionHelper.ResolveConnectionString(
    builder.Configuration["DATABASE_URL"],
    isDevelopment: builder.Environment.IsDevelopment(),
    pooling: pooling);

SqliteConnectionHelper.EnsureDatabaseDirectoryExists(connectionString);

// ---------------------------------------------------------------------------
// Services
// ---------------------------------------------------------------------------
builder.Services.AddSingleton(new SqlitePragmaInterceptor(busyTimeoutMs));
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
    options.UseSqlite(connectionString)
           .AddInterceptors(sp.GetRequiredService<SqlitePragmaInterceptor>()));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// CORS — allow the Vite dev server and same-origin production requests
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---------------------------------------------------------------------------
// Build
// ---------------------------------------------------------------------------
var app = builder.Build();

// Apply pending migrations on startup
using (var scope = app.Services.CreateScope())
{
    try
    {
        var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        ctx.Database.Migrate();
        ctx.Database.ExecuteSqlRaw(journalModeSql);
    }
    catch (Exception ex)
    {
        var log = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        log.LogError(ex, "Database migration failed on startup.");
    }
}

// ---------------------------------------------------------------------------
// Middleware pipeline
// ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "RWD Infrastructure Diagram API v1"));
    app.UseCors("DevCors");
}

// Enable HTTPS redirection only when TLS/HTTPS is configured (avoids redirect loops behind HTTP reverse proxies)
var configuredUrls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? string.Empty;
var httpsConfigured = configuredUrls.Contains("https://", StringComparison.OrdinalIgnoreCase)
    || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_HTTPS_PORT"));
if (httpsConfigured)
{
    app.UseHttpsRedirection();
}

// Serve index.html as the default file and enable static asset serving for the compiled React frontend
app.UseDefaultFiles();
app.UseStaticFiles();

// ---------------------------------------------------------------------------
// Endpoints
// ---------------------------------------------------------------------------
app.MapHealthChecks("/health")
   .WithTags("Health")
   .WithSummary("Health check")
   .WithDescription("Returns service health status.");

app.MapHardwareEndpoints();
app.MapVirtualMachineEndpoints();
app.MapAppEndpoints();
app.MapStorageEndpoints();
app.MapNetworkShareEndpoints();
app.MapNetworkEndpoints();
app.MapDocumentEndpoints();
app.MapMapEndpoints();
app.MapInventoryEndpoints();

// Route all non-API paths back to the client-side SPA index.html to support React Router navigation
app.MapFallbackToFile("index.html");

app.Run();

/// <summary>
/// Application entry point exposed for <c>WebApplicationFactory</c> integration tests.
/// </summary>
public partial class Program { }
