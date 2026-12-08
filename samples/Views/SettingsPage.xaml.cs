using Metro.Extensions;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPFGallery.ViewModels;

namespace WPFGallery.Views
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        public SettingsPageViewModel ViewModel { get; }

        public SettingsPage(SettingsPageViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;
            InitializeComponent();
        }

        private void Services_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://go.microsoft.com/fwlink/?LinkId=822631") { UseShellExecute = true });
        }

        private void Privacy_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://go.microsoft.com/fwlink/?LinkId=521839") { UseShellExecute = true });
        }

        private void Open_Issues(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com/microsoft/WPF-Samples/issues/new") { UseShellExecute = true });
        }

        private void Open_ToolkitInformation(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.nuget.org/packages/CommunityToolkit.Mvvm/") { UseShellExecute = true });
        }

        private void Open_DIInformation(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection/") { UseShellExecute = true });
        }

        private void Open_HostingInformation(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.nuget.org/packages/Microsoft.Extensions.Hosting") { UseShellExecute = true });
        }

        private void ThemeMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Change_ThemeMode.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedValue = selectedItem.Content.ToString();

                switch (selectedValue)
                {
                    case "Light":
                        Application.Current.RequestedTheme = ApplicationTheme.Light;
                        break;
                    case "Dark":
                        Application.Current.RequestedTheme = ApplicationTheme.Dark;
                        break;
                    case "Use system setting":
                        Application.Current.RequestedTheme = ApplicationTheme.System;
                        break;
                    default:
                        break;
                }
            }
        }

        private void AccentColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(Change_AccentColor.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedValue = selectedItem.Content.ToString();
                switch (selectedValue)
                {
                    case "Use system setting":
                        Application.Current.CustomAccentColor = null;
                        foreach (var accentColor in ViewModel.AccentBrushes)
                        {
                            accentColor.IsCheck = false;
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        private void AccentColor_Checked(object sender, RoutedEventArgs e)
        {
            var button = (ToggleButton)sender;
            Change_AccentColor.SelectedIndex = 1;
            foreach (var accentColor in ViewModel.AccentBrushes)
            {
                if (accentColor.Color.Color == ((SolidColorBrush)button.Background).Color)
                {
                    Application.Current.CustomAccentColor = accentColor.Color.Color;
                }
                else accentColor.IsCheck = false;
            }
        }
    }
}
