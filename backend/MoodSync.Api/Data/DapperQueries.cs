using Microsoft.Data.Sqlite;
using Dapper;
using MoodSync.Api.Models;

namespace MoodSync.Api.Data;

public class DapperQueries
{
    private readonly string _connectionString;

    public DapperQueries(string connectionString)
    {
        _connectionString = connectionString;
    }

    private SqliteConnection GetConnection() => new(_connectionString);

    // TeamMember queries
    public async Task<IEnumerable<TeamMember>> GetAllTeamMembersAsync()
    {
        using var connection = GetConnection();
        return await connection.QueryAsync<TeamMember>("SELECT Id, Name, CurrentMood FROM TeamMembers");
    }

    public async Task<TeamMember?> GetTeamMemberByIdAsync(long id)
    {
        using var connection = GetConnection();
        return await connection.QueryFirstOrDefaultAsync<TeamMember>(
            "SELECT Id, Name, CurrentMood FROM TeamMembers WHERE Id = @Id", new { Id = id });
    }

    public async Task<TeamMember?> UpdateTeamMemberMoodAsync(long id, string mood)
    {
        using var connection = GetConnection();
        await connection.ExecuteAsync(
            "UPDATE TeamMembers SET CurrentMood = @Mood WHERE Id = @Id",
            new { Id = id, Mood = mood });
        return await GetTeamMemberByIdAsync(id);
    }

    // Goal queries
    public async Task<IEnumerable<Goal>> GetGoalsByTeamMemberIdAsync(long teamMemberId)
    {
        using var connection = GetConnection();
        return await connection.QueryAsync<Goal>(
            "SELECT Id, TeamMemberId, Description, IsCompleted FROM Goals WHERE TeamMemberId = @TeamMemberId",
            new { TeamMemberId = teamMemberId });
    }

    public async Task<IEnumerable<Goal>> GetAllGoalsAsync()
    {
        using var connection = GetConnection();
        return await connection.QueryAsync<Goal>("SELECT Id, TeamMemberId, Description, IsCompleted FROM Goals");
    }

    public async Task<Goal?> GetGoalByIdAsync(long id)
    {
        using var connection = GetConnection();
        return await connection.QueryFirstOrDefaultAsync<Goal>(
            "SELECT Id, TeamMemberId, Description, IsCompleted FROM Goals WHERE Id = @Id",
            new { Id = id });
    }

    public async Task<Goal> CreateGoalAsync(long teamMemberId, string description)
    {
        using var connection = GetConnection();
        var id = await connection.ExecuteScalarAsync<long>(@"
            INSERT INTO Goals (TeamMemberId, Description, IsCompleted)
            VALUES (@TeamMemberId, @Description, 0);
            SELECT last_insert_rowid();",
            new { TeamMemberId = teamMemberId, Description = description });

        return new Goal
        {
            Id = id,
            TeamMemberId = teamMemberId,
            Description = description,
            IsCompleted = false
        };
    }

    public async Task<Goal?> CompleteGoalAsync(long id)
    {
        using var connection = GetConnection();
        await connection.ExecuteAsync(
            "UPDATE Goals SET IsCompleted = 1 WHERE Id = @Id",
            new { Id = id });
        return await GetGoalByIdAsync(id);
    }

    // Stats queries
    public async Task<TeamStatsDto> GetTeamStatsAsync()
    {
        using var connection = GetConnection();

        var goals = (await GetAllGoalsAsync()).ToList();
        var totalGoals = goals.Count;
        var totalCompleted = goals.Count(g => g.IsCompleted);
        var completionPercentage = totalGoals > 0 ? (int)Math.Round((double)totalCompleted / totalGoals * 100) : 0;

        var members = await GetAllTeamMembersAsync();
        var moodDistribution = members
            .GroupBy(m => m.CurrentMood)
            .ToDictionary(g => g.Key, g => g.Count());

        // Ensure all moods are represented
        foreach (var mood in Enum.GetNames<Mood>())
        {
            if (!moodDistribution.ContainsKey(mood))
                moodDistribution[mood] = 0;
        }

        return new TeamStatsDto(totalGoals, totalCompleted, completionPercentage, moodDistribution);
    }
}
