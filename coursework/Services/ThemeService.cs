using Microsoft.Maui.Storage;

namespace coursework.Services;

public static class ThemeService
{
    private const string ThemeKey = "IsDarkMode";

    public static bool IsDarkMode()
    {
        return Preferences.Default.Get(ThemeKey, false);
    }

    public static void SetDarkMode(bool enabled)
    {
        Preferences.Default.Set(ThemeKey, enabled);
    }
}
