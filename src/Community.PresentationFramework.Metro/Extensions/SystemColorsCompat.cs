using System.Windows;
using System.Windows.Media;

namespace Metro.Extensions;

public static class SystemColorsCompat
{
    public static readonly Color DefaultAccentColor = Color.FromRgb(0x00, 0x78, 0xD4);

#if NET9_0_OR_GREATER
    public static ResourceKey AccentColorKey => SystemColors.AccentColorKey;
    public static ResourceKey AccentColorLight1Key => SystemColors.AccentColorLight1Key;
    public static ResourceKey AccentColorLight2Key => SystemColors.AccentColorLight2Key;
    public static ResourceKey AccentColorLight3Key => SystemColors.AccentColorLight3Key;
    public static ResourceKey AccentColorDark1Key => SystemColors.AccentColorDark1Key;
    public static ResourceKey AccentColorDark2Key => SystemColors.AccentColorDark2Key;
    public static ResourceKey AccentColorDark3Key => SystemColors.AccentColorDark3Key;
#else
    public static ResourceKey AccentColorKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorKey));
    public static ResourceKey AccentColorLight1Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight1Key));
    public static ResourceKey AccentColorLight2Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight2Key));
    public static ResourceKey AccentColorLight3Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight3Key));
    public static ResourceKey AccentColorDark1Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark1Key));
    public static ResourceKey AccentColorDark2Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark2Key));
    public static ResourceKey AccentColorDark3Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark3Key));
#endif
}
