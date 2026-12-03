using Microsoft.Win32;
using System.Windows;

namespace Metro.Extensions;

internal static class ThemeManager
{
    private static bool IsSystemThemeLight()
    {
        var useLightTheme = Registry.GetValue(RegPersonalizeKeyPath,
            "AppsUseLightTheme", null) as int?;

        if (useLightTheme == null)
        {
            useLightTheme = Registry.GetValue(RegPersonalizeKeyPath,
                "SystemUsesLightTheme", null) as int?;
        }

        return useLightTheme != null && useLightTheme != 0;
    }

    private static ResourceDictionary GetThemeDictionary(ApplicationTheme themeMode)
    {
        if (SystemParameters.HighContrast)
        {
            return new ResourceDictionary() { Source = new Uri(MetroThemeResourceDictionaryUri + "Metro.HC.xaml", UriKind.Absolute) };
        }

        bool useLightColors = themeMode == ApplicationTheme.System ? IsSystemThemeLight() : themeMode == ApplicationTheme.Light;
        var themeFileName = useLightColors ? "Metro.Light.xaml" : "Metro.Dark.xaml";
        return new ResourceDictionary() { Source = new Uri(MetroThemeResourceDictionaryUri + themeFileName, UriKind.Absolute) };
    }

    private static void AddOrUpdateThemeResources(ResourceDictionary rd, ResourceDictionary newDictionary)
    {
        if (rd == null)
            return;

        ArgumentNullException.ThrowIfNull(newDictionary);

        int index = LastIndexOfMetroThemeDictionary(rd);


        if (index >= 0)
        {
            rd.MergedDictionaries[index] = newDictionary;
        }
        else
        {
            rd.MergedDictionaries.Insert(0, newDictionary);
        }

    }
    private static int LastIndexOfMetroThemeDictionary(ResourceDictionary rd)
    {
        // Throwing here because, here we are passing application or window resources,
        // and even though when the field is null, a new RD is created and returned.
        ArgumentNullException.ThrowIfNull(rd);

        for (int i = rd.MergedDictionaries.Count - 1; i >= 0; i--)
        {
            if (rd.MergedDictionaries[i].Source != null)
            {
                if (rd.MergedDictionaries[i].Source.ToString().StartsWith(MetroThemeResourceDictionaryUri,
                                                                            StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
        }
        return -1;
    }


    public static void RefershMetroTheme(Application application)
    {
        AccentColors colors;
        if (application.CustomAccentColor.HasValue)
        {
            colors = AccentColorGenerator.Generate(application.CustomAccentColor!.Value);
        }
        else if (!WinRTSystemColors.TryGetAccentColors(out colors))
        {
            colors = AccentColorGenerator.Generate(SystemColorsCompat.DefaultAccentColor);
        }
        ResourceDictionary resources = GetThemeDictionary(application.RequestedTheme);
        resources[SystemColorsCompat.AccentColorKey] = colors.AccentColor;
        resources[SystemColorsCompat.AccentColorLight1Key] = colors.AccentColorLight1;
        resources[SystemColorsCompat.AccentColorLight2Key] = colors.AccentColorLight2;
        resources[SystemColorsCompat.AccentColorLight3Key] = colors.AccentColorLight3;
        resources[SystemColorsCompat.AccentColorDark1Key] = colors.AccentColorDark1;
        resources[SystemColorsCompat.AccentColorDark2Key] = colors.AccentColorDark2;
        resources[SystemColorsCompat.AccentColorDark3Key] = colors.AccentColorDark3;

        AddOrUpdateThemeResources(application.Resources, resources);
    }

    private const string MetroThemeResourceDictionaryUri = "pack://application:,,,/Community.PresentationFramework.Metro;component/Themes/";
    private const string RegPersonalizeKeyPath = "HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize";
}
