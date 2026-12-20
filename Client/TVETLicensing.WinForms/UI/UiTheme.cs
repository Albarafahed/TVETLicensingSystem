using System.Drawing;

namespace TVETLicensing.WinForms.UI;

/// <summary>
/// Palette used by code-behind (for example to color a status label).
/// The Designer files hold the same values as literals because they cannot call helpers.
/// </summary>
public static class UiTheme
{
    public static readonly Color Navy = Color.FromArgb(23, 63, 115);
    public static readonly Color Primary = Color.FromArgb(29, 78, 216);
    public static readonly Color Danger = Color.FromArgb(185, 28, 28);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Ink = Color.FromArgb(51, 65, 85);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
}
