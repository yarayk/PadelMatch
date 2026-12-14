using System.Globalization;

namespace PadelMatch.Models;

public record Club(string Name, int Price);
public record MatchResult(bool Won, string Score);
public record Booking(Club? Club, DateOnly? Date, TimeOnly? Time, PlayerLevel Level, string Price);

public class Match(Club club, DateTime start, PlayerLevel level, int price, Player organizer,
                   IEnumerable<Player> participants, MatchResult? result = null)
{
    public const int Capacity = 4;
    public const int Minutes = 90;
    public Club Club { get; } = club;
    public DateTime Start { get; } = start;
    public DateTime End => Start.AddMinutes(Minutes);
    public PlayerLevel Level { get; } = level;
    public int Price { get; } = price;
    public Player Organizer { get; } = organizer;
    public MatchResult? Result { get; } = result;
    internal List<Player> Roster { get; } = participants.ToList();
    public IReadOnlyList<Player> Players => Roster;
    public int Free => Capacity - Players.Count;
    public string Time => Start.ToString("HH:mm");
    public string Cost => Price.ToString("#,0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";
    public string Date => Start.ToString("d MMMM", CultureInfo.GetCultureInfo("ru-RU"));
    public string Day => Start.Date == DateTime.Today ? "Сегодня" :
        Start.Date == DateTime.Today.AddDays(1) ? "Завтра" : Date;
    public string Places => Free switch
    {
        0 => "Нет свободных мест",
        1 => "1 свободное место",
        _ => $"{Free} свободных места"
    };
}
