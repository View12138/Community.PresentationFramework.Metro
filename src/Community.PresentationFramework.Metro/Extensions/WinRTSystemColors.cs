using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Windows.Media;

namespace Metro.Extensions;

internal static partial class WinRTSystemColors
{
    private const string RuntimeClass = "Windows.UI.ViewManagement.UISettings";

    public static bool TryGetAccentColors(out AccentColors colors)
    {
        colors = default;
        IUISettings3? settings = null;
        IntPtr hstring = IntPtr.Zero;

        try
        {
            int hr = WindowsCreateString(RuntimeClass, RuntimeClass.Length, out hstring);
            Marshal.ThrowExceptionForHR(hr);
            hr = RoActivateInstance(hstring, out object instance);
            Marshal.ThrowExceptionForHR(hr);

            settings = instance as IUISettings3;

            if (settings == null)
            { return false; }

            colors = new AccentColors
            {
                AccentColor = GetColor(settings, UIColorType.Accent),
                AccentColorLight1 = GetColor(settings, UIColorType.AccentLight1),
                AccentColorLight2 = GetColor(settings, UIColorType.AccentLight2),
                AccentColorLight3 = GetColor(settings, UIColorType.AccentLight3),
                AccentColorDark1 = GetColor(settings, UIColorType.AccentDark1),
                AccentColorDark2 = GetColor(settings, UIColorType.AccentDark2),
                AccentColorDark3 = GetColor(settings, UIColorType.AccentDark3)
            };

            return true;
        }
        catch
        { return false; }
        finally
        {
            if (hstring != IntPtr.Zero)
            { _ = WindowsDeleteString(hstring); }

            if (settings != null && Marshal.IsComObject(settings))
            { Marshal.ReleaseComObject(settings); }
        }
    }

    private static Color GetColor(IUISettings3 settings, UIColorType type)
    {
        UIColor color = settings.GetColorValue(type);
        return Color.FromArgb(color.A, color.R, color.G, color.B);
    }

    [LibraryImport("api-ms-win-core-winrt-string-l1-1-0.dll", StringMarshalling = StringMarshalling.Utf16)]
    [UnmanagedCallConv(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static partial int WindowsCreateString(string source, int length, out IntPtr hstring);

    [LibraryImport("api-ms-win-core-winrt-string-l1-1-0.dll")]
    [UnmanagedCallConv(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static partial int WindowsDeleteString(IntPtr hstring);

    [LibraryImport("api-ms-win-core-winrt-l1-1-0.dll")]
    [UnmanagedCallConv(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static partial int RoActivateInstance(IntPtr activatableClassId, [MarshalAs(UnmanagedType.Interface)] out object instance);

}

[GeneratedComInterface]
[Guid("03021BE4-5254-4781-8194-5168F7D06D7B")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal partial interface IUISettings3
{
    void GetIids(out uint iidCount, out IntPtr iids);
    void GetRuntimeClassName(out IntPtr className);
    void GetTrustLevel(out int trustLevel);
    UIColor GetColorValue(UIColorType desiredColor);
}

internal enum UIColorType
{
    Background = 0,
    Foreground = 1,
    AccentDark3 = 2,
    AccentDark2 = 3,
    AccentDark1 = 4,
    Accent = 5,
    AccentLight1 = 6,
    AccentLight2 = 7,
    AccentLight3 = 8,
    Complement = 9
}

[StructLayout(LayoutKind.Sequential)]
internal struct UIColor
{
    public byte A;
    public byte R;
    public byte G;
    public byte B;
}
