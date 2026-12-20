namespace TVETLicensing.WinForms.Forms;

public partial class frmLogin : ThemedForm
{
    public frmLogin()
    {
        InitializeComponent();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e) =>
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            Msg.Warn("أدخل اسم المستخدم وكلمة المرور.");
            return;
        }

        btnLogin.Enabled = false;
        UseWaitCursor = true;
        try
        {
            await AppServices.Auth.LoginAsync(txtUsername.Text.Trim(), txtPassword.Text);
            txtPassword.Clear();
            OpenMainScreen();
        }
        catch (Exception ex)
        {
            Msg.Error($"فشل تسجيل الدخول: {ex.Message}");
        }
        finally
        {
            if (!IsDisposed)
            {
                UseWaitCursor = false;
                btnLogin.Enabled = true;
            }
        }
    }

    private void llRegisterAdmin_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var frm = new frmRegisterAdmin();
        if (frm.ShowDialog(this) != DialogResult.OK) return;

        txtPassword.Clear();
        OpenMainScreen();
    }

    /// <summary>
    /// Shows the main screen. Returns here when the main screen closes.
    /// If the user signed out, this form is shown again. Otherwise the application is closing.
    /// </summary>
    private void OpenMainScreen()
    {
        Hide();
        using (var main = new frmMainScreen(this))
        {
            main.ShowDialog();
        }

        if (IsDisposed) return;
        if (!Visible)
            Close(); // the main window closed without signing out: end the application
    }
}
