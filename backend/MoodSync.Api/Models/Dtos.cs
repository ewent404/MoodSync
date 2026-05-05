namespace MoodSync.Api.Models;

public record GoalDto(long Id, string Description, bool IsCompleted);

public record TeamMemberDto(
    long Id,
    string Name,
    string CurrentMood,
    List<GoalDto> Goals,
    int GoalCount,
    int CompletedGoalCount
);

public record TeamStatsDto(
    int TotalGoals,
    int TotalCompleted,
    int CompletionPercentage,
    Dictionary<string, int> MoodDistribution
);

public record CreateGoalRequest(long TeamMemberId, string Description);

public record UpdateMoodRequest(long TeamMemberId, string Mood);
