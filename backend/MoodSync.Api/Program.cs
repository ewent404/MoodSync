using MoodSync.Api.Data;
using MoodSync.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Configure SQLite connection string
var connectionString = "Data Source=moodsync.db";

// Register DapperQueries as a singleton
builder.Services.AddSingleton(new DapperQueries(connectionString));

// Configure CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Initialize database
DbInitializer.Initialize(connectionString);

// Enable CORS
app.UseCors();

// Health check endpoint
app.MapGet("/", () => "MoodSync API is running!");

// Map API endpoints
app.MapTeamMemberEndpoints();
app.MapGoalEndpoints();
app.MapMoodEndpoints();
app.MapStatsEndpoints();

app.Run();
