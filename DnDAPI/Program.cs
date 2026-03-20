using Microsoft.EntityFrameworkCore;
using DnDAPI;
using DnDAPI.Data;
using DnDAPI.Models;

using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    o.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "..", "DnDApp.sqlite");
builder.Services.AddDbContext<DnDContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

var app = builder.Build();

// If database is empty, apply migrations. Seed runs on every startup (idempotent).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DnDContext>();
    var env = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
    var appliedMigrations = await db.Database.GetAppliedMigrationsAsync();
    if (!appliedMigrations.Any())
        db.Database.Migrate();
    await SeedData.SeedAsync(db, env);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.MapGet("/api/characters", async (DnDContext db) =>
{
    var characters = await db.Characters
        .Include(c => c.ClassLevels!)
        .ThenInclude(cl => cl.Class)
        .OrderBy(c => c.Name)
        .ToListAsync();
    return Results.Ok(characters);
})
.WithName("GetCharacters");

app.MapGet("/api/characters/{id}", async (int id, DnDContext db) =>
{
    var character = await db.Characters
        .Include(c => c.ClassLevels!)
        .ThenInclude(cl => cl.Class)
        .Include(c => c.Species)
        .Include(c => c.Background)
        .Include(c => c.Alignment)
        .FirstOrDefaultAsync(c => c.Id == id);
    return character is not null ? Results.Ok(character) : Results.NotFound();
})
.WithName("GetCharacter");

app.Run();
