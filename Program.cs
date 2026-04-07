using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────
// 1. REGISTER SERVICES (Dependency Injection)
// ─────────────────────────────────────────

// Register DbContext with SQLite (file: tasks.db in project root)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tasks.db"));

// Register our service — when someone asks for ITaskService, give them TaskService
// AddScoped = one instance per HTTP request (most common for services with DB access)
builder.Services.AddScoped<ITaskService, TaskService>();

// Add controllers (finds all classes with [ApiController])
builder.Services.AddControllers();

// Add Swagger UI (interactive API documentation)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Task Manager API",
        Version = "v1",
        Description = "A simple Task Management REST API built with ASP.NET Core 8"
    });
});

// ─────────────────────────────────────────
// 2. BUILD THE APP
// ─────────────────────────────────────────
var app = builder.Build();

// ─────────────────────────────────────────
// 3. AUTO-APPLY MIGRATIONS ON STARTUP
//    (creates the SQLite DB file if it doesn't exist)
// ─────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Creates DB + tables + seed data automatically
}

// ─────────────────────────────────────────
// 4. CONFIGURE HTTP PIPELINE (Middleware)
// ─────────────────────────────────────────

// Enable Swagger in all environments for this demo
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Manager API v1");
    c.RoutePrefix = string.Empty; // Swagger at root URL: http://localhost:5000
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();  // Wire up all [ApiController] classes

app.Run();
