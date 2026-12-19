using TVETLicensing.WinForms.Forms;

namespace TVETLicensing.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Show unexpected UI-thread exceptions to the user instead of crashing silently.
        System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        System.Windows.Forms.Application.ThreadException += (_, args) =>
        {
            MessageBox.Show(
                $"حدث خطأ غير متوقع:\n{args.Exception.Message}",
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                MessageBox.Show($"خطأ فادح:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };

        System.Windows.Forms.Application.Run(new frmLogin());
    }
}
