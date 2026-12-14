using PadelMatch.Models;
using PadelMatch.Data;

namespace PadelMatch.Services;

public class FakeMatchService(IUserService user) : IMatchService
{
    private readonly List<Match> games = MockData.Create(user.Me, DateTime.Now);
    public IReadOnlyList<Club> Clubs => MockData.Clubs;
    public bool Joined(Match match) => match.Players.Contains(user.Me);

    public IEnumerable<Match> Search(bool budget = false, PlayerLevel? level = null) =>
        games.Where(m => m.Start > DateTime.Now && (!budget || m.Price <= 1000)
            && (level == null || m.Level == level)).OrderBy(m => m.Start);

    public IEnumerable<Match> Upcoming => games.Where(m => Joined(m) && m.End > DateTime.Now)
        .OrderBy(m => m.Start);
    public IEnumerable<Match> History => games.Where(m => Joined(m) && m.End <= DateTime.Now)
        .OrderByDescending(m => m.Start);

    private bool Overlaps(DateTime start) =>
        Upcoming.Any(m => start < m.End && start.AddMinutes(Match.Minutes) > m.Start);

    public string? JoinError(Match match)
    {
        if (!games.Contains(match)) return "Игра отменена.";
        if (Joined(match)) return "Вы уже в составе.";
        if (match.Start <= DateTime.Now) return "Игра уже началась.";
        if (match.Free == 0) return "Нет свободных мест.";
        return Overlaps(match.Start) ? "Время совпадает с вашей игрой." : null;
    }

    public string? Join(Match match)
    {
        var error = JoinError(match);
        if (error == null) match.Roster.Add(user.Me);
        return error;
    }

    public string? Create(Booking booking, out Match? match)
    {
        match = null;
        if (booking.Club == null || !Clubs.Contains(booking.Club)) return "Выберите клуб.";
        if (booking.Date == null) return "Выберите дату.";
        if (booking.Time == null) return "Укажите время начала.";
        var start = booking.Date.Value.ToDateTime(booking.Time.Value);
        if (start <= DateTime.Now) return "Выберите будущую дату и время.";
        if (!int.TryParse(booking.Price, out int price) || price <= 0)
            return "Укажите стоимость в целых рублях больше нуля.";
        if (Overlaps(start)) return "Время совпадает с вашей игрой.";
        match = new(booking.Club, start, booking.Level, price, user.Me, new[] { user.Me });
        games.Add(match);
        return null;
    }

    public string? Cancel(Match match)
    {
        if (!games.Contains(match) || !Joined(match)) return "Вы не участвуете в игре.";
        if (match.Start <= DateTime.Now) return "Игра уже началась.";
        if (match.Organizer == user.Me) games.Remove(match);
        else match.Roster.Remove(user.Me);
        return null;
    }
}
