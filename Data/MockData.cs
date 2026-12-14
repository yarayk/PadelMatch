using PadelMatch.Models;

namespace PadelMatch.Data;

public static class MockData
{
    public static IReadOnlyList<Club> Clubs { get; } =
        (Club[])[new("Padel Arena", 1200), new("Ural Padel", 950), new("City Court", 1100)];

    public static List<Match> Create(Player me, DateTime now)
    {
        Player[] players = [new("Анна", "Соколова"), new("Иван", "Белов"),
                            new("Марк", "Орлов"), new("Ольга", "Петрова")];
        var games = new List<Match>();
        void Add(int day, int hour, int minute, int club, PlayerLevel level, int count)
        {
            var start = now.Date.AddDays(day).AddHours(hour).AddMinutes(minute);
            games.Add(new(Clubs[club], start, level, Clubs[club].Price, players[0], players.Take(count)));
        }

        // Повторяем вечернюю программу завтра, чтобы демонстрация работала и ночью.
        for (int day = 0; day <= 1; day++)
        {
            Add(day, 18, 30, 0, PlayerLevel.Средний, 3);
            Add(day, 19, 0, 1, PlayerLevel.Начальный, 2);
            Add(day, 21, 0, 2, PlayerLevel.Средний, 3);
        }
        Add(2, 11, 0, 2, PlayerLevel.Продвинутый, 4);
        Add(2, 14, 0, 0, PlayerLevel.Продвинутый, 1);
        Add(3, 17, 0, 1, PlayerLevel.Начальный, 3);

        MatchResult[] results = [new(true, "6:3 6:4"), new(false, "4:6 3:6"), new(true, "7:5 6:2")];
        for (int i = 0; i < results.Length; i++)
            games.Add(new(Clubs[i], now.Date.AddDays(-2 - 4 * i).AddHours(18), PlayerLevel.Средний,
                Clubs[i].Price, players[0], players.Take(3).Append(me), results[i]));
        return games;
    }
}
