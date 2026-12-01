using FootballResultsWeb.Models;

namespace FootballResultsWeb.Services;

public interface IFootballMatchService
{
    IReadOnlyList<FootballMatch> GetMatches();
}
