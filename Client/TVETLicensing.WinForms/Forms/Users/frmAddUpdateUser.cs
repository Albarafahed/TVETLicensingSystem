using System.ComponentModel;

namespace TVETLicensing.WinForms.Forms.Users;

public partial class frmAddUpdateUser : ThemedForm
{
    private enum enMode { AddNew = 0, Update = 1 }

    private readonly enMode _mode;
    private readonly int _userId;
    private readonly bool _isAdmin = AppServices.Session.IsAdmin;

    public frmAddUpdateUser()
    {
        InitializeComponent();
        _mode = enMode.AddNew;
    }

    public frmAddUpdateUser(int userId)
    {
        InitializeComponent();
        _mode = enMode.Update;
        _userId = userId;
    }

    private async void frmAddUpdateUser_Load(object? sender, EventArgs e)
    {
        cbRole.SelectedItem = "Staff";

        if (_mode == enMode.AddNew)
        {
            if (!_isAdmin)
            {
                Msg.Warn("إضافة المستخدمين متاحة لمدير النظام (Admin) فقط.", "صلاحية غير كافية");
                Close();
                return;
            }

            lblTitle.Text = "إضافة مستخدم جديد";
            chkActive.Checked = true;
            return;
        }

        lblTitle.Text = _userId == AppServices.Session.CurrentUser?.UserId ? "حسابي" : "تعديل بيانات المستخدم";

        try
        {
            var found = await AppServices.Users.GetByIdAsync(_userId);
            if (found is null)
            {
                Msg.Error("المستخدم غير موجود.");
                Close();
                return;
            }

            lblUserId.Text = found.UserId.ToString();
            txtFullName.Text = found.FullName;
            txtUsername.Text = found.Username;
            txtEmail.Text = found.Email;
            cbRole.SelectedItem = found.Role;
            chkActive.Checked = found.IsActive;
            txtPassword.PlaceholderText = "اتركه فارغاً للإبقاء على كلمة المرور";

            // Only an administrator can change a role or deactivate an account.
            cbRole.Enabled = _isAdmin;
            chkActive.Enabled = _isAdmin;
        }
        catch (Exception ex)
        {
            Msg.Error($"فشل تحميل بيانات المستخدم: {ex.Message}");
            Close();
        }
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (!ValidateChildren())
        {
            Msg.Warn("يرجى تصحيح الحقول الموضحة بعلامة الخطأ.");
            return;
        }

        var newPassword = string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text;
        if (_mode == enMode.AddNew && newPassword is null)
        {
            Msg.Warn("أدخل كلمة المرور.");
            return;
        }

        if (newPassword is not null && newPassword.Length < 8)
        {
            Msg.Warn("كلمة المرور يجب أن تكون 8 أحرف على الأقل.");
            return;
        }

        if (cbRole.SelectedItem is not string role)
        {
            Msg.Warn("اختر دور المستخدم.");
            return;
        }

        // Changing your own password requires the current one (checked by the server).
        string? currentPassword = null;
        var isSelf = _mode == enMode.Update && AppServices.Session.CurrentUser?.UserId == _userId;
        if (isSelf && newPassword is not null)
        {
            using var prompt = new frmPasswordPrompt("أدخل كلمة المرور الحالية لتغييرها:");
            if (prompt.ShowDialog(this) != DialogResult.OK) return;
            currentPassword = prompt.Password;
        }

        var request = new SaveUserRequest
        {
            FullName = txtFullName.Text.Trim(),
            Username = txtUsername.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            Password = newPassword,
            CurrentPassword = currentPassword,
            Role = role,
            IsActive = chkActive.Checked
        };

        btnSave.Enabled = false;
        try
        {
            var saved = await AppServices.Users.SaveAsync(_mode == enMode.Update ? _userId : 0, request);
            if (isSelf) AppServices.Session.UpdateCurrentUser(saved);
            Msg.Info("تم حفظ بيانات المستخدم بنجاح.");
            Close();
        }
        catch (Exception ex)
        {
            Msg.Error($"فشل الحفظ: {ex.Message}");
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
