namespace PadelMatch.Models;

public enum PlayerLevel { Начальный, Средний, Продвинутый }

public record Player(string FirstName, string LastName)
{
    public string Initials => $"{FirstName[0]}{LastName[0]}";
}
