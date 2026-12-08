using Metro.Extensions;
using WPFGallery.Navigation;
using WPFGallery.Views;

namespace WPFGallery.ViewModels
{
    public partial class SettingsPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _pageTitle = "Settings";

        [ObservableProperty]
        private ObservableCollection<AccentColor> _accentBrushes;

        public SettingsPageViewModel()
        {
            _accentBrushes = new ObservableCollection<AccentColor>(AccentColors.AllColors.Select(c => new AccentColor(c.Name, new SolidColorBrush(c.Color), false)));
        }
    }

    public partial class AccentColor : ObservableObject
    {
        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private SolidColorBrush _color;

        [ObservableProperty]
        private bool _isCheck;

        public AccentColor(string name, SolidColorBrush color, bool isCheck)
        {
            _color = color;
            _isCheck = isCheck;
            _name = name;
        }
    }

}
