namespace MoodSync.Api.Models;

public class TeamMember
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CurrentMood { get; set; } = string.Empty;
}
