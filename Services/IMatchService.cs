using PadelMatch.Models;

namespace PadelMatch.Services;

public interface IMatchService
{
    IReadOnlyList<Club> Clubs { get; }
    IEnumerable<Match> Search(bool budget = false, PlayerLevel? level = null);
    IEnumerable<Match> Upcoming { get; }
    IEnumerable<Match> History { get; }
    bool Joined(Match match);
    string? JoinError(Match match);
    string? Join(Match match);
    string? Create(Booking booking, out Match? match);
    string? Cancel(Match match);
}
