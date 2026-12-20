namespace TVETLicensing.WinForms.Forms.Users;

/// <summary>Asks the user to type their current password.</summary>
public partial class frmPasswordPrompt : ThemedForm
{
    public string Password => txtPassword.Text;

    public frmPasswordPrompt(string prompt)
    {
        InitializeComponent();
        lblPrompt.Text = prompt;
    }

    private void btnOk_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtPassword.Text))
        {
            Msg.Warn("أدخل كلمة المرور.");
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
