using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace Metro.Extensions;

internal class AccentColorGenerator
{
    public static AccentColors Generate(Color accent)
    {
        ToHsl(accent, out double h, out double s, out double l);

        return new AccentColors
        {
            AccentColor = accent,
            AccentColorLight1 = FromHsl(h, s, l + (1 - l) * 0.25, accent.A),
            AccentColorLight2 = FromHsl(h, s, l + (1 - l) * 0.50, accent.A),
            AccentColorLight3 = FromHsl(h, s, l + (1 - l) * 0.75, accent.A),
            AccentColorDark1 = FromHsl(h, s, l * 0.80, accent.A),
            AccentColorDark2 = FromHsl(h, s, l * 0.60, accent.A),
            AccentColorDark3 = FromHsl(h, s, l * 0.40, accent.A)
        };
    }

    private static void ToHsl(Color color, out double h, out double s, out double l)
    {
        double r = color.R / 255.0;
        double g = color.G / 255.0;
        double b = color.B / 255.0;

        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));

        double delta = max - min;

        l = (max + min) / 2.0;

        if (delta == 0)
        {
            h = 0;
            s = 0;
            return;
        }

        s = delta / (1 - Math.Abs(2 * l - 1));

        if (max == r)
        { h = 60 * ((g - b) / delta % 6); }
        else if (max == g)
        { h = 60 * ((b - r) / delta + 2); }
        else
        { h = 60 * ((r - g) / delta + 4); }

        if (h < 0)
        { h += 360; }
    }

    private static Color FromHsl(double h, double s, double l, byte alpha)
    {
        h = ((h % 360) + 360) % 360;
        s = Clamp(s);
        l = Clamp(l);

        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        double m = l - c / 2;

        double r, g, b;

        if (h < 60)
        { (r, g, b) = (c, x, 0); }
        else if (h < 120)
        { (r, g, b) = (x, c, 0); }
        else if (h < 180)
        { (r, g, b) = (0, c, x); }
        else if (h < 240)
        { (r, g, b) = (0, x, c); }
        else if (h < 300)
        { (r, g, b) = (x, 0, c); }
        else
        { (r, g, b) = (c, 0, x); }

        return Color.FromArgb(alpha, ToByte(r + m), ToByte(g + m), ToByte(b + m));
    }

    private static double Clamp(double value) => Math.Max(0, Math.Min(1, value));

    private static byte ToByte(double value)
        => (byte)Math.Round(Clamp(value) * 255, MidpointRounding.AwayFromZero);
}
