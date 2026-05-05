using MoodSync.Api.Data;
using MoodSync.Api.Models;

namespace MoodSync.Api.Endpoints;

public static class MoodEndpoints
{
    public static void MapMoodEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/moods");

        // PUT /api/moods - Update a team member's mood
        group.MapPut("/", async (UpdateMoodRequest request, DapperQueries queries) =>
        {
            // Validate mood value
            if (!Enum.TryParse<Mood>(request.Mood, true, out _))
                return Results.BadRequest($"Invalid mood value. Valid values are: {string.Join(", ", Enum.GetNames<Mood>())}");

            // Verify team member exists
            var member = await queries.GetTeamMemberByIdAsync(request.TeamMemberId);
            if (member is null)
                return Results.NotFound("Team member not found");

            var updated = await queries.UpdateTeamMemberMoodAsync(request.TeamMemberId, request.Mood);
            if (updated is null)
                return Results.NotFound();

            return Results.Ok(updated);
        });
    }
}
