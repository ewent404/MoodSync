using MoodSync.Api.Data;
using MoodSync.Api.Models;

namespace MoodSync.Api.Endpoints;

public static class GoalEndpoints
{
    public static void MapGoalEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/goals");

        // POST /api/goals - Create a new goal
        group.MapPost("/", async (CreateGoalRequest request, DapperQueries queries) =>
        {
            // Validate request
            if (string.IsNullOrWhiteSpace(request.Description))
                return Results.BadRequest("Description is required");

            if (request.Description.Length > 200)
                return Results.BadRequest("Description must be 200 characters or less");

            // Verify team member exists
            var member = await queries.GetTeamMemberByIdAsync(request.TeamMemberId);
            if (member is null)
                return Results.NotFound("Team member not found");

            var goal = await queries.CreateGoalAsync(request.TeamMemberId, request.Description);
            var dto = new GoalDto(goal.Id, goal.Description, goal.IsCompleted);

            return Results.Created($"/api/goals/{goal.Id}", dto);
        });

        // PUT /api/goals/{id:long}/complete - Mark a goal as complete
        group.MapPut("/{id:long}/complete", async (long id, DapperQueries queries) =>
        {
            var existingGoal = await queries.GetGoalByIdAsync(id);
            if (existingGoal is null)
                return Results.NotFound();

            var goal = await queries.CompleteGoalAsync(id);
            if (goal is null)
                return Results.NotFound();

            var dto = new GoalDto(goal.Id, goal.Description, goal.IsCompleted);
            return Results.Ok(dto);
        });
    }
}
