using Microsoft.Data.Sqlite;
using Dapper;

namespace MoodSync.Api.Data;

public static class DbInitializer
{
    public static void Initialize(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        // Create TeamMembers table
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS TeamMembers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                CurrentMood TEXT NOT NULL DEFAULT 'Neutral'
            )
        ");

        // Create Goals table
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Goals (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TeamMemberId INTEGER NOT NULL,
                Description TEXT NOT NULL,
                IsCompleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (TeamMemberId) REFERENCES TeamMembers(Id)
            )
        ");

        // Create index for faster lookups
        connection.Execute(@"
            CREATE INDEX IF NOT EXISTS IX_Goals_TeamMemberId ON Goals(TeamMemberId)
        ");

        // Seed data if table is empty
        var count = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM TeamMembers");
        if (count == 0)
        {
            connection.Execute(@"
                INSERT INTO TeamMembers (Name, CurrentMood) VALUES
                ('Alice Chen', 'Neutral'),
                ('Bob Martinez', 'Neutral'),
                ('Carol Johnson', 'Neutral'),
                ('David Kim', 'Neutral'),
                ('Eva Patel', 'Neutral')
            ");
        }
    }
}
