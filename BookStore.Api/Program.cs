using BookStore.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Service Registration (DI Container) ──────────────────────────────────────

// Register EF Core with SQL Server provider.
// Reads "DefaultConnection" from appsettings.json via IConfiguration.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register all controllers found in this assembly.
builder.Services.AddControllers();

// Register OpenAPI/Swagger document generator.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── Build the application ────────────────────────────────────────────────────
var app = builder.Build();

// ── Middleware Pipeline ──────────────────────────────────────────────────────

// Enable Swagger only in Development — never expose it in Production.
if (app.Environment.IsDevelopment())
{
    // Generates the OpenAPI JSON document at /swagger/v1/swagger.json
    app.UseSwagger();

    // Serves the interactive Swagger UI at /swagger
    app.UseSwaggerUI();
}

// Redirect all HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Enable the ASP.NET Core authorization middleware.
// Required even without [Authorize] attributes — ensures the pipeline is wired correctly.
app.UseAuthorization();

// Map controller route attributes to the request pipeline.
app.MapControllers();

app.Run();
