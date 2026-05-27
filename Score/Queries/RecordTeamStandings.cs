namespace Score.Queries;

public record TeamStandingDto(
    int Rank,
    string TeamName,
    int GamesPlayed,
    int Wins,
    int Draws,
    int Losses,
    int GoalsFor,
    int GoalsAgainst,
    int GoalDifference,
    int Points,
    List<string> LastFiveMatches
);