namespace TVETLicensing.WinForms.UI;

/// <summary>Right-to-left message boxes with consistent titles.</summary>
public static class Msg
{
    private const MessageBoxOptions Rtl = MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign;

    public static void Info(string text, string title = "نجاح") =>
        MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, Rtl);

    public static void Warn(string text, string title = "تنبيه") =>
        MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, Rtl);

    public static void Error(string text, string title = "خطأ") =>
        MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, Rtl);

    /// <summary>Returns true when the user confirms.</summary>
    public static bool Confirm(string text, string title = "تأكيد") =>
        MessageBox.Show(text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, Rtl)
        == DialogResult.Yes;
}
