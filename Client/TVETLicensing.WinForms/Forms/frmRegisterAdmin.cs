using System.ComponentModel;

namespace TVETLicensing.WinForms.Forms;

/// <summary>
/// Creates the first account. The API only allows this while no users exist,
/// and the new account becomes the administrator.
/// </summary>
public partial class frmRegisterAdmin : ThemedForm
{
    public frmRegisterAdmin()
    {
        InitializeComponent();
    }

    private void frmRegisterAdmin_Load(object? sender, EventArgs e)
    {
        lblTitle.Text = "إنشاء حساب المدير الأول";
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (!ValidateChildren())
        {
            Msg.Warn("يرجى تصحيح الحقول الموضحة بعلامة الخطأ.");
            return;
        }

        if (txtPassword.Text.Length < 8)
        {
            Msg.Warn("كلمة المرور يجب أن تكون 8 أحرف على الأقل.");
            return;
        }

        if (txtPassword.Text != txtConfirm.Text)
        {
            Msg.Warn("كلمة المرور وتأكيدها غير متطابقين.");
            return;
        }

        var request = new RegisterRequest
        {
            FullName = txtFullName.Text.Trim(),
            Username = txtUsername.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            Password = txtPassword.Text,
            ConfirmPassword = txtConfirm.Text
        };

        btnSave.Enabled = false;
        try
        {
            await AppServices.Auth.RegisterAsync(request);
            Msg.Info("تم إنشاء حساب المدير وتسجيل الدخول بنجاح.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر إنشاء الحساب: {ex.Message}");
        }
        finally
        {
            if (!IsDisposed) btnSave.Enabled = true;
        }
    }

    private void ValidateRequired(object? sender, CancelEventArgs e)
    {
        if (sender is not TextBox textBox) return;

        if (string.IsNullOrWhiteSpace(textBox.Text))
        {
            e.Cancel = true;
            errorProvider1.SetError(textBox, "هذا الحقل مطلوب، يرجى إدخال قيمة.");
        }
        else
        {
            errorProvider1.SetError(textBox, string.Empty);
        }
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
