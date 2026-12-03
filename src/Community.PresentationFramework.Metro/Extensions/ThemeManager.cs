using Microsoft.Win32;
using System.Windows;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Metro.Extensions;

internal static class ThemeManager
{
    internal static bool IsSystemThemeLight()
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

    internal static string ResolveEffectiveThemeColorsUri()
    {
        if (SystemParameters.HighContrast)
        {
            return ThemeColorsResourceDictionaryUri + "HC.xaml";
        }

        ApplicationTheme themeMode = Application.Current?.RequestedTheme ?? ApplicationTheme.System;
        bool useLightColors = themeMode == ApplicationTheme.System ? IsSystemThemeLight() : themeMode == ApplicationTheme.Light;
        return ThemeColorsResourceDictionaryUri + (useLightColors ? "Light.xaml" : "Dark.xaml");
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
        ResourceDictionary resources = GetThemeDictionary(application.RequestedTheme ?? ApplicationTheme.System);
        resources[SystemColorsCompat.AccentColorKey] = colors.AccentColor;
        resources[SystemColorsCompat.AccentColorLight1Key] = colors.AccentColorLight1;
        resources[SystemColorsCompat.AccentColorLight2Key] = colors.AccentColorLight2;
        resources[SystemColorsCompat.AccentColorLight3Key] = colors.AccentColorLight3;
        resources[SystemColorsCompat.AccentColorDark1Key] = colors.AccentColorDark1;
        resources[SystemColorsCompat.AccentColorDark2Key] = colors.AccentColorDark2;
        resources[SystemColorsCompat.AccentColorDark3Key] = colors.AccentColorDark3;

        resources[SystemColorsCompat.AccentColorBrushKey] = new SolidColorBrush(colors.AccentColor);
        resources[SystemColorsCompat.AccentColorLight1BrushKey] = new SolidColorBrush(colors.AccentColorLight1);
        resources[SystemColorsCompat.AccentColorLight2BrushKey] = new SolidColorBrush(colors.AccentColorLight2);
        resources[SystemColorsCompat.AccentColorLight3BrushKey] = new SolidColorBrush(colors.AccentColorLight3);
        resources[SystemColorsCompat.AccentColorDark1BrushKey] = new SolidColorBrush(colors.AccentColorDark1);
        resources[SystemColorsCompat.AccentColorDark2BrushKey] = new SolidColorBrush(colors.AccentColorDark2);
        resources[SystemColorsCompat.AccentColorDark3BrushKey] = new SolidColorBrush(colors.AccentColorDark3);

        AddOrUpdateThemeResources(application.Resources, resources);
        foreach (Window window in application.Windows)
        {
            AddOrUpdateThemeResources(window.Resources, resources);
            if (window.Style == null)
            {
                Type windowType = window is NavigationWindow
                    ? typeof(NavigationWindow) : typeof(Window);
                window.SetResourceReference(FrameworkElement.StyleProperty, windowType);
            }
        }
    }

    private const string MetroThemeResourceDictionaryUri = "pack://application:,,,/Community.PresentationFramework.Metro;component/Themes/";
    private const string ThemeColorsResourceDictionaryUri = "pack://application:,,,/Community.PresentationFramework.Metro;component/Resources/Theme/";
    private const string RegPersonalizeKeyPath = "HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize";
}
