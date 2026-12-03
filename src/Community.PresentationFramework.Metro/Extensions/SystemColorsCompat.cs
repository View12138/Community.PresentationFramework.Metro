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

    public static ResourceKey AccentColorBrushKey => SystemColors.AccentColorBrushKey;
    public static ResourceKey AccentColorLight1BrushKey => SystemColors.AccentColorLight1BrushKey;
    public static ResourceKey AccentColorLight2BrushKey => SystemColors.AccentColorLight2BrushKey;
    public static ResourceKey AccentColorLight3BrushKey => SystemColors.AccentColorLight3BrushKey;
    public static ResourceKey AccentColorDark1BrushKey => SystemColors.AccentColorDark1BrushKey;
    public static ResourceKey AccentColorDark2BrushKey => SystemColors.AccentColorDark2BrushKey;
    public static ResourceKey AccentColorDark3BrushKey => SystemColors.AccentColorDark3BrushKey;
#else
    public static ResourceKey AccentColorKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorKey));
    public static ResourceKey AccentColorLight1Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight1Key));
    public static ResourceKey AccentColorLight2Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight2Key));
    public static ResourceKey AccentColorLight3Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight3Key));
    public static ResourceKey AccentColorDark1Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark1Key));
    public static ResourceKey AccentColorDark2Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark2Key));
    public static ResourceKey AccentColorDark3Key => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark3Key));

    public static ResourceKey AccentColorBrushKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorBrushKey));
    public static ResourceKey AccentColorLight1BrushKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight1BrushKey));
    public static ResourceKey AccentColorLight2BrushKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight2BrushKey));
    public static ResourceKey AccentColorLight3BrushKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorLight3BrushKey));
    public static ResourceKey AccentColorDark1BrushKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark1BrushKey));
    public static ResourceKey AccentColorDark2BrushKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark2BrushKey));
    public static ResourceKey AccentColorDark3BrushKey => new ComponentResourceKey(typeof(SystemColorsCompat), nameof(AccentColorDark3BrushKey));
#endif
}
