using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Media;

namespace Metro.Extensions;

public static class ApplicationExtension
{
    private static readonly ConcurrentDictionary<Application, ApplicationTheme?> requestThemes = [];
    private static readonly ConcurrentDictionary<Application, Color?> requestColors = [];

    extension(Application application)
    {
        public ApplicationTheme? RequestedTheme
        {
            get => requestThemes.GetOrAdd(application, (ApplicationTheme?)null);
            set
            {
                if (requestThemes.TryGetValue(application, out var current) && value == current)
                { return; }
                requestThemes.AddOrUpdate(application, value, (app, oldTheme) => value);
                ThemeManager.RefershMetroTheme(application);
            }
        }

        public Color? CustomAccentColor
        {
            get => requestColors.GetOrAdd(application, (Color?)null);
            set
            {
                if (requestColors.TryGetValue(application, out var current) && value == current)
                { return; }
                else if (value == null)
                { return; }
                requestColors.AddOrUpdate(application, value, (app, oldTheme) => value);
                ThemeManager.RefershMetroTheme(application);
            }
        }

        public void InitializeMetroTheme(ApplicationTheme requestedTheme = ApplicationTheme.System, Color? customAccentColor = null)
        {
            application.RequestedTheme = requestedTheme;
            application.CustomAccentColor = customAccentColor;
        }
    }

}