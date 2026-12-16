using FootballResultsWeb.Pages;
using FootballResultsWeb.Models;
using FootballResultsWeb.Services;

namespace FootballResultsWeb.Tests;

// written by Copilot
/// <summary>
/// Unit tests for the IndexModel page
/// </summary>
public class IndexModelTests
{
    [Fact]
    public void OnGet_PopulatesMatchesList()
    {
        // Arrange
        var pageModel = new IndexModel();

        // Act
        pageModel.OnGet();

        // Assert
        Assert.NotNull(pageModel.Matches);
        Assert.NotEmpty(pageModel.Matches);
    }

    [Fact]
    public void OnGet_ReturnsCorrectNumberOfMatches()
    {
        // Arrange
        var pageModel = new IndexModel();

        // Act
        pageModel.OnGet();

        // Assert
        Assert.Equal(17, pageModel.Matches.Count);
    }

    [Fact]
    public void OnGet_AllMatchesHaveRequiredProperties()
    {
        // Arrange
        var pageModel = new IndexModel();

        // Act
        pageModel.OnGet();

        // Assert
        foreach (var match in pageModel.Matches)
        {
            Assert.NotEmpty(match.HomeTeam);
            Assert.NotEmpty(match.AwayTeam);
            Assert.NotEmpty(match.Competition);
            Assert.True(match.HomeScore >= 0);
            Assert.True(match.AwayScore >= 0);
            Assert.NotEqual(default(DateTime), match.MatchDate);
        }
    }

    [Fact]
    public void OnGet_MatchDatesAreInThePast()
    {
        // Arrange
        var pageModel = new IndexModel();

        // Act
        pageModel.OnGet();

        // Assert
        foreach (var match in pageModel.Matches)
        {
            Assert.True(match.MatchDate <= DateTime.Now);
        }
    }

    [Fact]
    public void OnGet_ContainsPremierLeagueMatches()
    {
        // Arrange
        var pageModel = new IndexModel();

        // Act
        pageModel.OnGet();

        // Assert
        var premierLeagueMatches = pageModel.Matches.Where(m => m.Competition == "Premier League").ToList();
        Assert.NotEmpty(premierLeagueMatches);
    }

    [Fact]
    public void OnGet_MatchScoresAreNonNegative()
    {
        // Arrange
        var pageModel = new IndexModel();

        // Act
        pageModel.OnGet();

        // Assert
        foreach (var match in pageModel.Matches)
        {
            Assert.True(match.HomeScore >= 0, "Home score should be non-negative");
            Assert.True(match.AwayScore >= 0, "Away score should be non-negative");
        }
    }
}

// written by Copilot
/// <summary>
/// Unit tests for the football match service
/// </summary>
public class FootballMatchServiceTests
{
    [Fact]
    public void GetMatches_ReturnsSeventeenValidPastMatches()
    {
        var timeProvider = new FixedTimeProvider(
            new DateTimeOffset(2026, 12, 1, 14, 0, 0, TimeSpan.Zero));
        var service = new FootballMatchService(timeProvider);

        var matches = service.GetMatches();

        Assert.Equal(17, matches.Count);
        Assert.All(matches, match =>
        {
            Assert.NotEmpty(match.HomeTeam);
            Assert.NotEmpty(match.AwayTeam);
            Assert.NotEmpty(match.Competition);
            Assert.True(match.HomeScore >= 0);
            Assert.True(match.AwayScore >= 0);
            Assert.True(match.MatchDate <= timeProvider.GetLocalNow().DateTime);
        });
    }

    private sealed class FixedTimeProvider(DateTimeOffset localNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return localNow;
        }
    }
}
