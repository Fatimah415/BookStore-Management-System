using BookStore.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Service Registration (DI Container) ──────────────────────────────────────

// Register EF Core with the SQLite provider.
// Reads "DefaultConnection" (a file path) from appsettings.json via IConfiguration.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── CORS ─────────────────────────────────────────────────────────────────────
// The React dev server (Vite) runs on a different origin (http://localhost:5173).
// Browsers block cross-origin requests unless the API explicitly allows them.
const string FrontendCors = "AllowFrontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCors, policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Register all controllers found in this assembly.
builder.Services.AddControllers();

// Register OpenAPI/Swagger document generator.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── Build the application ────────────────────────────────────────────────────
var app = builder.Build();

// ── Database initialization ──────────────────────────────────────────────────
// Apply any pending migrations at startup so the SQLite file is created and
// seeded automatically. The mentor only needs `dotnet run` — no EF CLI required.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ── Middleware Pipeline ──────────────────────────────────────────────────────

// Enable Swagger only in Development — never expose it in Production.
if (app.Environment.IsDevelopment())
{
    // Generates the OpenAPI JSON document at /swagger/v1/swagger.json
    app.UseSwagger();

    // Serves the interactive Swagger UI at /swagger
    app.UseSwaggerUI();
}

// Apply the CORS policy before the endpoints that need it.
app.UseCors(FrontendCors);

// Enable the ASP.NET Core authorization middleware.
// Required even without [Authorize] attributes — ensures the pipeline is wired correctly.
app.UseAuthorization();

// Map controller route attributes to the request pipeline.
app.MapControllers();

app.Run();
