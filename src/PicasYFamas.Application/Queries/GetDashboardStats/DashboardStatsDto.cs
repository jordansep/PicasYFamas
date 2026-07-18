namespace PicasYFamas.Application.Queries.GetDashboardStats;

public record LeaderboardEntryDto(string Name, int Wins, double Avg);

public record DashboardStatsDto(
    int TotalGames,
    int TotalPlayers,
    int BestStreak,
    List<LeaderboardEntryDto> Leaderboard,
    List<int> RecentAttempts
);
