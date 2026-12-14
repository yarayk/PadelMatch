using PadelMatch.Models;

namespace PadelMatch.Services;

public interface IUserService
{
    Player Me { get; }
    string City { get; }
    PlayerLevel Level { get; }
    Club Favorite { get; }
}

public class FakeUserService : IUserService
{
    public Player Me { get; } = new("Ярослав", "Богданов");
    public string City => "Екатеринбург";
    public PlayerLevel Level => PlayerLevel.Средний;
    public Club Favorite => Data.MockData.Clubs[0];
}
