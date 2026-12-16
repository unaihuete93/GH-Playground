using FootballResultsWeb.Models;

namespace FootballResultsWeb.Services;

public class FootballMatchService : IFootballMatchService
{
    private readonly TimeProvider _timeProvider;

    public FootballMatchService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public IReadOnlyList<FootballMatch> GetMatches()
    {
        var now = _timeProvider.GetLocalNow().DateTime;
        return new List<FootballMatch>
        {
            new() { HomeTeam = "Manchester United", AwayTeam = "Liverpool", HomeScore = 2, AwayScore = 1, MatchDate = now.AddDays(-1), Competition = "Premier League" },
            new() { HomeTeam = "Barcelona", AwayTeam = "Real Madrid", HomeScore = 3, AwayScore = 3, MatchDate = now.AddDays(-2), Competition = "La Liga" },
            new() { HomeTeam = "Bayern Munich", AwayTeam = "Borussia Dortmund", HomeScore = 4, AwayScore = 2, MatchDate = now.AddDays(-3), Competition = "Bundesliga" },
            new() { HomeTeam = "Paris Saint-Germain", AwayTeam = "Marseille", HomeScore = 1, AwayScore = 0, MatchDate = now.AddDays(-1), Competition = "Ligue 1" },
            new() { HomeTeam = "Juventus", AwayTeam = "AC Milan", HomeScore = 2, AwayScore = 2, MatchDate = now.AddDays(-4), Competition = "Serie A" },
            new() { HomeTeam = "Chelsea", AwayTeam = "Arsenal", HomeScore = 0, AwayScore = 3, MatchDate = now.AddHours(-6), Competition = "Premier League" },
            new() { HomeTeam = "Inter Milan", AwayTeam = "Napoli", HomeScore = 1, AwayScore = 1, MatchDate = now.AddDays(-5), Competition = "Serie A" },
            new() { HomeTeam = "Atletico Madrid", AwayTeam = "Sevilla", HomeScore = 2, AwayScore = 0, MatchDate = now.AddDays(-3), Competition = "La Liga" },
            new() { HomeTeam = "Tottenham Hotspur", AwayTeam = "Manchester City", HomeScore = 1, AwayScore = 4, MatchDate = now.AddHours(-12), Competition = "Premier League" },
            new() { HomeTeam = "RB Leipzig", AwayTeam = "Bayer Leverkusen", HomeScore = 3, AwayScore = 2, MatchDate = now.AddDays(-2), Competition = "Bundesliga" },
            new() { HomeTeam = "Lyon", AwayTeam = "Monaco", HomeScore = 2, AwayScore = 1, MatchDate = now.AddDays(-6), Competition = "Ligue 1" },
            new() { HomeTeam = "Porto", AwayTeam = "Benfica", HomeScore = 0, AwayScore = 2, MatchDate = now.AddDays(-1), Competition = "Primeira Liga" },
            new() { HomeTeam = "Argentina", AwayTeam = "France", HomeScore = 3, AwayScore = 3, MatchDate = now.AddDays(-7), Competition = "FIFA World Cup" },
            new() { HomeTeam = "Morocco", AwayTeam = "Portugal", HomeScore = 1, AwayScore = 0, MatchDate = now.AddDays(-8), Competition = "FIFA World Cup" },
            new() { HomeTeam = "Brazil", AwayTeam = "Croatia", HomeScore = 1, AwayScore = 1, MatchDate = now.AddDays(-9), Competition = "FIFA World Cup" },
            new() { HomeTeam = "England", AwayTeam = "Senegal", HomeScore = 3, AwayScore = 0, MatchDate = now.AddDays(-10), Competition = "FIFA World Cup" },
            new() { HomeTeam = "Netherlands", AwayTeam = "United States", HomeScore = 3, AwayScore = 1, MatchDate = now.AddDays(-11), Competition = "FIFA World Cup" }
        };
    }
}
