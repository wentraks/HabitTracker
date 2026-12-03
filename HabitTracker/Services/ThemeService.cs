using Microsoft.Maui.Storage;

namespace HabitTracker.Services;

public interface IThemeService
{
    string CurrentKey { get; }
    void Apply(string key);
    void ApplySaved();
}

public sealed class ThemeService : IThemeService
{
    private const string PreferenceKey = "app_theme";

    public string CurrentKey => Preferences.Get(PreferenceKey, "system");

    public void Apply(string key)
    {
        Preferences.Set(PreferenceKey, key);
        SetAppTheme(key);
    }

    public void ApplySaved() => SetAppTheme(CurrentKey);

    private static void SetAppTheme(string key)
    {
        if (Application.Current is null) return;
        Application.Current.UserAppTheme = key switch
        {
            "light" => AppTheme.Light,
            "dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified,
        };
    }
}