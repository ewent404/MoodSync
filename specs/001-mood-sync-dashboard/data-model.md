# Data Model: Team Daily Goal Tracker with Mood Sync

**Date**: 2025-12-02
**Branch**: `001-mood-sync-dashboard`

## Entity Relationship Diagram

```
┌─────────────────────┐
│    TeamMember       │
├─────────────────────┤
│ Id (PK)             │
│ Name                │
│ CurrentMood         │
└─────────┬───────────┘
          │
          │ 1:N
          │
┌─────────▼───────────┐
│       Goal          │
├─────────────────────┤
│ Id (PK)             │
│ TeamMemberId (FK)   │
│ Description         │
│ IsCompleted         │
└─────────────────────┘
```

## Entities

### TeamMember

Represents a person on the team.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | INTEGER | PRIMARY KEY, AUTO INCREMENT | Unique identifier |
| Name | TEXT | NOT NULL, MAX 100 chars | Display name |
| CurrentMood | TEXT | NOT NULL, DEFAULT 'Neutral' | Current mood state |

**Validation Rules**:
- Name must be 1-100 characters
- Name must not be empty or whitespace only
- CurrentMood must be one of: Happy, Content, Neutral, Sad, Stressed

**State Transitions**:
- Mood can change from any state to any other state
- No restrictions on mood transitions

### Goal

Represents a daily task for a team member.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | INTEGER | PRIMARY KEY, AUTO INCREMENT | Unique identifier |
| TeamMemberId | INTEGER | NOT NULL, FOREIGN KEY | Owner of the goal |
| Description | TEXT | NOT NULL, MAX 200 chars | Goal description |
| IsCompleted | INTEGER | NOT NULL, DEFAULT 0 | 0=incomplete, 1=complete |

**Validation Rules**:
- Description must be 1-200 characters
- Description must not be empty or whitespace only
- TeamMemberId must reference existing TeamMember
- IsCompleted is boolean (0 or 1 only)

**State Transitions**:
- Goal can transition from incomplete (0) to complete (1)
- Goals cannot be "uncompleted" (no transition from 1 to 0)
- Goals cannot be edited (description is immutable after creation)
- Goals cannot be deleted (per requirements: only add/complete)

### Mood (Enum)

Represents possible emotional states.

| Value | Display Emoji | Description |
|-------|---------------|-------------|
| Happy | 😀 | Positive, energetic |
| Content | 😊 | Good, satisfied |
| Neutral | 😐 | Neither good nor bad |
| Sad | 😞 | Down, disappointed |
| Stressed | 😤 | Frustrated, overwhelmed |

## SQLite Schema

```sql
-- Create TeamMembers table
CREATE TABLE IF NOT EXISTS TeamMembers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL CHECK(length(Name) <= 100),
    CurrentMood TEXT NOT NULL DEFAULT 'Neutral'
        CHECK(CurrentMood IN ('Happy', 'Content', 'Neutral', 'Sad', 'Stressed'))
);

-- Create Goals table
CREATE TABLE IF NOT EXISTS Goals (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TeamMemberId INTEGER NOT NULL,
    Description TEXT NOT NULL CHECK(length(Description) <= 200),
    IsCompleted INTEGER NOT NULL DEFAULT 0 CHECK(IsCompleted IN (0, 1)),
    FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id)
);

-- Create index for faster goal lookups by team member
CREATE INDEX IF NOT EXISTS IX_Goals_TeamMemberId ON Goals(TeamMemberId);
```

## Seed Data

```sql
-- Insert sample team members (all with Neutral mood)
INSERT INTO TeamMembers (Name, CurrentMood) VALUES
    ('Alice Chen', 'Neutral'),
    ('Bob Martinez', 'Neutral'),
    ('Carol Johnson', 'Neutral'),
    ('David Kim', 'Neutral'),
    ('Eva Patel', 'Neutral');
```

## Computed Values (Not Stored)

These values are calculated at query time, not stored in the database:

### Per Team Member
- **GoalCount**: Count of all goals for the member
- **CompletedGoalCount**: Count of completed goals for the member
- **CompletionDisplay**: String format "{CompletedGoalCount}/{GoalCount}"

### Team Aggregates
- **TotalGoals**: Sum of all goals across all members
- **TotalCompleted**: Sum of all completed goals
- **CompletionPercentage**: (TotalCompleted / TotalGoals) * 100, rounded to integer
- **MoodDistribution**: Count of members per mood category

## TypeScript Types

```typescript
// Mood enum
type Mood = 'Happy' | 'Content' | 'Neutral' | 'Sad' | 'Stressed';

// Core entities
interface TeamMember {
  id: number;
  name: string;
  currentMood: Mood;
}

interface Goal {
  id: number;
  teamMemberId: number;
  description: string;
  isCompleted: boolean;
}

// Extended view models
interface TeamMemberWithGoals extends TeamMember {
  goals: Goal[];
  goalCount: number;
  completedGoalCount: number;
}

interface TeamStats {
  totalGoals: number;
  totalCompleted: number;
  completionPercentage: number;
  moodDistribution: Record<Mood, number>;
}
```

## C# Models

```csharp
// Mood enum
public enum Mood
{
    Happy,
    Content,
    Neutral,
    Sad,
    Stressed
}

// Core entities
public record TeamMember(int Id, string Name, Mood CurrentMood);

public record Goal(int Id, int TeamMemberId, string Description, bool IsCompleted);

// DTOs for API responses
public record TeamMemberDto(
    int Id,
    string Name,
    string CurrentMood,
    List<GoalDto> Goals,
    int GoalCount,
    int CompletedGoalCount
);

public record GoalDto(int Id, string Description, bool IsCompleted);

public record TeamStatsDto(
    int TotalGoals,
    int TotalCompleted,
    int CompletionPercentage,
    Dictionary<string, int> MoodDistribution
);

// Request DTOs
public record CreateGoalRequest(int TeamMemberId, string Description);

public record UpdateMoodRequest(int TeamMemberId, string Mood);
```
