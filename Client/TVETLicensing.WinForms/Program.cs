using TVETLicensing.WinForms.Forms;

namespace TVETLicensing.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Show unexpected UI-thread exceptions to the user instead of crashing silently.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) =>
            Msg.Error($"حدث خطأ غير متوقع:\n{args.Exception.Message}");
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                Msg.Error($"خطأ فادح:\n{ex.Message}");
        };

        Application.Run(new frmLogin());
    }
}
