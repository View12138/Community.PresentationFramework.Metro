using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Media;

namespace Metro.Extensions;

public static class ApplicationExtension
{
    private static readonly ConcurrentDictionary<Application, ApplicationTheme> requestThemes = [];
    private static readonly ConcurrentDictionary<Application, Color?> requestColors = [];

    extension(Application application)
    {
        public ApplicationTheme RequestedTheme
        {
            get => requestThemes.GetValueOrDefault(application, ApplicationTheme.System);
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
            get => requestColors.GetValueOrDefault(application);
            set
            {
                if (requestColors.TryGetValue(application, out var current) && value == current)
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