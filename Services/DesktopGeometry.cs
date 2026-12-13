using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Forms = System.Windows.Forms;

namespace PinoDesktop.Services;

public static class DesktopGeometry
{
    private const uint NoSize = 0x0001;
    private const uint NoZOrder = 0x0004;
    private const uint NoActivate = 0x0010;

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(nint handle, out NativeRect rect);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(
        nint handle,
        nint insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags
    );

    public static Forms.Screen GetScreen(Window window)
    {
        var handle = new WindowInteropHelper(window).Handle;

        return Forms.Screen.FromHandle(handle);
    }

    public static Forms.Screen GetScreen(int x, int y)
    {
        return Forms.Screen.FromPoint(new System.Drawing.Point(x, y));
    }

    public static bool TryGetBounds(Window window, out Rectangle bounds)
    {
        var handle = new WindowInteropHelper(window).Handle;

        bounds = Rectangle.Empty;

        if (handle == nint.Zero || !GetWindowRect(handle, out var rect))
        {
            return false;
        }

        bounds = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);

        return true;
    }

    public static bool TryMove(Window window, int x, int y)
    {
        var handle = new WindowInteropHelper(window).Handle;

        if (handle == nint.Zero)
        {
            return false;
        }

        return SetWindowPos(
            handle,
            nint.Zero,
            x,
            y,
            0,
            0,
            NoSize | NoZOrder | NoActivate
        );
    }

    public static bool TryMoveWithin(Window window, Rectangle workArea, int x, int y)
    {
        if (!TryGetBounds(window, out var bounds))
        {
            return false;
        }

        int maximumX = Math.Max(workArea.Left, workArea.Right - bounds.Width);
        int maximumY = Math.Max(workArea.Top, workArea.Bottom - bounds.Height);

        x = Math.Clamp(x, workArea.Left, maximumX);
        y = Math.Clamp(y, workArea.Top, maximumY);

        return TryMove(window, x, y);
    }
}
