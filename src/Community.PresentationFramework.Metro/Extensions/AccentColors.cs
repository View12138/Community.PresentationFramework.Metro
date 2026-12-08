using System.Windows.Media;

namespace Metro.Extensions;

public sealed class AccentColors
{
    internal Color AccentColor;
    internal Color AccentColorLight1;
    internal Color AccentColorLight2;
    internal Color AccentColorLight3;
    internal Color AccentColorDark1;
    internal Color AccentColorDark2;
    internal Color AccentColorDark3;

    public readonly static Color Amber = Color.FromArgb(0xFF, 0xF0, 0xA3, 0x0A);
    public readonly static Color Brown = Color.FromArgb(0xFF, 0x82, 0x5A, 0x2C);
    public readonly static Color Cobalt = Color.FromArgb(0xFF, 0x00, 0x50, 0xEF);
    public readonly static Color Crimson = Color.FromArgb(0xFF, 0xA2, 0x00, 0x25);
    public readonly static Color Cyan = Color.FromArgb(0xFF, 0x1B, 0xA1, 0xE2);
    public readonly static Color Emerald = Color.FromArgb(0xFF, 0x00, 0x8A, 0x00);
    public readonly static Color Green = Color.FromArgb(0xFF, 0x60, 0xA9, 0x17);
    public readonly static Color Indigo = Color.FromArgb(0xFF, 0x6A, 0x00, 0xFF);
    public readonly static Color Lime = Color.FromArgb(0xFF, 0xA4, 0xC4, 0x00);
    public readonly static Color Magenta = Color.FromArgb(0xFF, 0xD8, 0x00, 0x73);
    public readonly static Color Mauve = Color.FromArgb(0xFF, 0x76, 0x60, 0x8A);
    public readonly static Color Olive = Color.FromArgb(0xFF, 0x6D, 0x87, 0x64);
    public readonly static Color Orange = Color.FromArgb(0xFF, 0xFA, 0x68, 0x00);
    public readonly static Color Pink = Color.FromArgb(0xFF, 0xF4, 0x72, 0xD0);
    public readonly static Color Red = Color.FromArgb(0xFF, 0xE5, 0x14, 0x00);
    public readonly static Color Steel = Color.FromArgb(0xFF, 0x64, 0x76, 0x87);
    public readonly static Color Taupe = Color.FromArgb(0xFF, 0x87, 0x79, 0x4E);
    public readonly static Color Teal = Color.FromArgb(0xFF, 0x00, 0xAB, 0xA9);
    public readonly static Color Violet = Color.FromArgb(0xFF, 0xAA, 0x00, 0xFF);
    public readonly static Color Yellow = Color.FromArgb(0xFF, 0xE3, 0xC8, 0x00);

    public readonly static List<NamedColor> AllColors =
    [
        new NamedColor(nameof(Amber), Amber),
        new NamedColor(nameof(Brown), Brown),
        new NamedColor(nameof(Cobalt), Cobalt),
        new NamedColor(nameof(Crimson), Crimson),
        new NamedColor(nameof(Cyan), Cyan),
        new NamedColor(nameof(Emerald), Emerald),
        new NamedColor(nameof(Green), Green),
        new NamedColor(nameof(Indigo), Indigo),
        new NamedColor(nameof(Lime), Lime),
        new NamedColor(nameof(Magenta), Magenta),
        new NamedColor(nameof(Mauve), Mauve),
        new NamedColor(nameof(Olive), Olive),
        new NamedColor(nameof(Orange), Orange),
        new NamedColor(nameof(Pink), Pink),
        new NamedColor(nameof(Red), Red),
        new NamedColor(nameof(Steel), Steel),
        new NamedColor(nameof(Taupe), Taupe),
        new NamedColor(nameof(Teal), Teal),
        new NamedColor(nameof(Violet), Violet),
        new NamedColor(nameof(Yellow), Yellow)
    ];
}

public struct NamedColor(string name, Color color)
{
    public string Name { get; set; } = name;
    public Color Color { get; set; } = color;
}