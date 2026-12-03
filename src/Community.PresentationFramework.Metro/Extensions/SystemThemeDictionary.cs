using System.Windows;

namespace Metro.Extensions;

internal sealed class SystemThemeDictionary : ResourceDictionary
{
    public SystemThemeDictionary()
    {
        Source = new Uri(ThemeManager.ResolveEffectiveThemeColorsUri(), UriKind.Absolute);
    }
}
