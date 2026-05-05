using MoodSync.Api.Data;

namespace MoodSync.Api.Endpoints;

public static class StatsEndpoints
{
    public static void MapStatsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/stats");

        // GET /api/stats - Get team statistics
        group.MapGet("/", async (DapperQueries queries) =>
        {
            var stats = await queries.GetTeamStatsAsync();
            return Results.Ok(stats);
        });
    }
}
