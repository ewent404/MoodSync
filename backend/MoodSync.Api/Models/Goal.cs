namespace MoodSync.Api.Models;

public class Goal
{
    public long Id { get; set; }
    public long TeamMemberId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
