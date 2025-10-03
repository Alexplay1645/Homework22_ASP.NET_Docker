using Homework22_ASP.NET_Docker.Data;
using Homework22_ASP.NET_Docker.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Read connection string from environment variable or default local
var conn = builder.Configuration.GetConnectionString("DefaultConnection")
           ?? Environment.GetEnvironmentVariable("CONNECTION_STRING")
           ?? "Host=db;Port=5432;Database=moviesdb;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(conn));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply DB creation and seeding on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Ensure database exists and create tables
    db.Database.EnsureCreated();

    // Seed if empty
    if (!db.Movies.Any())
    {
        db.Movies.AddRange(new[]
        {
            new Movie { Title = "The Matrix", Description = "Sci-fi action classic." },
            new Movie { Title = "Inception", Description = "Mind-bending thriller." },
            new Movie { Title = "Interstellar", Description = "Epic space journey." }
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();

// Listen to port configured by environment (in Docker we'll set ASPNETCORE_URLS)
app.Run();
