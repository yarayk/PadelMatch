using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Activity;
using PadelMatch.Services;

namespace PadelMatch;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
    ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        var navigation = IPlatformApplication.Current!.Services.GetRequiredService<AppNavigation>();
        OnBackPressedDispatcher.AddCallback(this, new BackCallback(this, navigation));
    }

    private sealed class BackCallback(MainActivity activity, AppNavigation navigation)
        : OnBackPressedCallback(true)
    {
        public override void HandleOnBackPressed()
        {
            if (!navigation.Back()) activity.MoveTaskToBack(true);
        }
    }
}
