using MoodSync.Api.Data;
using MoodSync.Api.Models;

namespace MoodSync.Api.Endpoints;

public static class TeamMemberEndpoints
{
    public static void MapTeamMemberEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/team-members");

        // GET /api/team-members - Get all team members with their goals
        group.MapGet("/", async (DapperQueries queries) =>
        {
            var members = await queries.GetAllTeamMembersAsync();
            var result = new List<TeamMemberDto>();

            foreach (var member in members)
            {
                var goals = (await queries.GetGoalsByTeamMemberIdAsync(member.Id)).ToList();
                var goalDtos = goals.Select(g => new GoalDto(g.Id, g.Description, g.IsCompleted)).ToList();
                var completedCount = goals.Count(g => g.IsCompleted);

                result.Add(new TeamMemberDto(
                    member.Id,
                    member.Name,
                    member.CurrentMood,
                    goalDtos,
                    goals.Count,
                    completedCount
                ));
            }

            return Results.Ok(result);
        });

        // GET /api/team-members/{id:long} - Get a single team member with their goals
        group.MapGet("/{id:long}", async (long id, DapperQueries queries) =>
        {
            var member = await queries.GetTeamMemberByIdAsync(id);
            if (member is null)
                return Results.NotFound();

            var goals = (await queries.GetGoalsByTeamMemberIdAsync(id)).ToList();
            var goalDtos = goals.Select(g => new GoalDto(g.Id, g.Description, g.IsCompleted)).ToList();
            var completedCount = goals.Count(g => g.IsCompleted);

            var dto = new TeamMemberDto(
                member.Id,
                member.Name,
                member.CurrentMood,
                goalDtos,
                goals.Count,
                completedCount
            );

            return Results.Ok(dto);
        });
    }
}
