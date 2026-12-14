using PadelMatch.Models;

namespace PadelMatch.Services;

public enum Screen { Home, Search, Create, Mine, History, Profile, Notifications, Details, Success, Confirm }

public class AppNavigation
{
    private readonly Stack<Screen> stack = new();
    public Screen Current => stack.Count == 0 ? Screen.Home : stack.Peek();
    public Match Selected { get; private set; } = null!;
    public event Action? Changed;
    public bool Budget { get; set; }
    public PlayerLevel? Level { get; set; }

    public void Go(Screen screen)
    {
        if (screen == Screen.Home || Current == Screen.Success) stack.Clear();
        if (screen != Current) stack.Push(screen);
        Changed?.Invoke();
    }

    public void Open(Match match, Screen screen = Screen.Details)
    {
        Selected = match;
        Go(screen);
    }

    public void Tab(Screen screen)
    {
        stack.Clear();
        Go(screen);
    }

    public bool Back()
    {
        if (stack.Count == 0) return false;
        if (Current == Screen.Success) Tab(Screen.Mine);
        else
        {
            stack.Pop();
            Changed?.Invoke();
        }
        return true;
    }
}
