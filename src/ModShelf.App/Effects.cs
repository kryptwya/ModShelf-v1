using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ModShelf.App;

/// <summary>Glass backdrop and short animations. Nothing runs while the app is idle.</summary>
public static class Effects
{
    // Documented DWM attribute, available from Windows 11 22H2.
    private const int SystemBackdropType = 38;
    private const int Mica = 2;
    private const int Acrylic = 3;

    [StructLayout(LayoutKind.Sequential)]
    private struct Margins { public int Left, Right, Top, Bottom; }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("dwmapi.dll")]
    private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref Margins margins);

    /// <summary>Real blurred glass behind the window. Older Windows keeps a solid background.</summary>
    public static void ApplyBackdrop(Window window, bool glass)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22621) || SystemParameters.HighContrast) return;
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero || HwndSource.FromHwnd(handle)?.CompositionTarget is not { } target) return;

        window.Background = Brushes.Transparent;
        target.BackgroundColor = Colors.Transparent;
        var margins = new Margins { Left = -1, Right = -1, Top = -1, Bottom = -1 };
        _ = DwmExtendFrameIntoClientArea(handle, ref margins);
        var type = glass ? Acrylic : Mica;
        _ = DwmSetWindowAttribute(handle, SystemBackdropType, ref type, sizeof(int));
    }

    // Respects the Windows setting "Animation effects".
    private static bool Animate => SystemParameters.ClientAreaAnimation;

    private static DoubleAnimation To(double value, int milliseconds) =>
        new(value, TimeSpan.FromMilliseconds(milliseconds)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };

    /// <summary>Fades and slides a new page in.</summary>
    public static void Enter(UIElement element)
    {
        if (!Animate) return;
        var move = new TranslateTransform(0, 18);
        element.RenderTransform = move;
        element.Opacity = 0;
        element.BeginAnimation(UIElement.OpacityProperty, To(1, 260));
        move.BeginAnimation(TranslateTransform.YProperty, To(0, 320));
    }

    /// <summary>Lets an element grow slightly under the mouse.</summary>
    public static void Hover(FrameworkElement element, double factor)
    {
        var scale = new ScaleTransform(1, 1);
        element.RenderTransform = scale;
        element.RenderTransformOrigin = new Point(0.5, 0.5);

        void Grow(double value)
        {
            if (!Animate) return;
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, To(value, 160));
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, To(value, 160));
        }

        element.MouseEnter += (_, _) => Grow(factor);
        element.MouseLeave += (_, _) => Grow(1);
    }
}
