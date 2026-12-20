using System.ComponentModel;

namespace TVETLicensing.WinForms.Forms.Institutes;

public partial class frmAddUpdateInstitute : ThemedForm
{
    public delegate void DataBackEventHandler(object sender, int instituteId);
    public event DataBackEventHandler? DataBack;

    private enum enMode { AddNew = 0, Update = 1 }

    private readonly enMode _mode;
    private readonly int _instituteId;

    public frmAddUpdateInstitute()
    {
        InitializeComponent();
        _mode = enMode.AddNew;
    }

    public frmAddUpdateInstitute(int instituteId)
    {
        InitializeComponent();
        _mode = enMode.Update;
        _instituteId = instituteId;
    }

    private async void frmAddUpdateInstitute_Load(object? sender, EventArgs e)
    {
        if (_mode == enMode.AddNew)
        {
            lblTitle.Text = "إضافة معهد تدريبي جديد";
            dtpIssue.Value = DateTime.Today;
            dtpExpiry.Value = DateTime.Today.AddYears(1);
            chkActive.Checked = true;
            UpdateActiveState();
            return;
        }

        lblTitle.Text = "تعديل بيانات المعهد";

        try
        {
            var found = await AppServices.Institutes.GetByIdAsync(_instituteId);
            if (found is null)
            {
                Msg.Error("المعهد غير موجود.");
                Close();
                return;
            }

            lblInstituteId.Text = found.InstituteId.ToString();
            txtLicenseNo.Text = found.LicenseNumber;
            txtName.Text = found.Name;
            txtManager.Text = found.ManagerName;
            txtPhone.Text = found.Phone ?? string.Empty;
            txtAddress.Text = found.Address ?? string.Empty;
            txtNotes.Text = found.Notes ?? string.Empty;
            dtpIssue.Value = Fmt.ToDateTime(found.LicenseIssueDate);
            dtpExpiry.Value = Fmt.ToDateTime(found.LicenseExpiryDate);
            chkActive.Checked = found.IsActive;
            UpdateActiveState();
        }
        catch (Exception ex)
        {
            Msg.Error($"فشل تحميل بيانات المعهد: {ex.Message}");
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

        var request = new SaveInstituteRequest
        {
            LicenseNumber = txtLicenseNo.Text.Trim(),
            Name = txtName.Text.Trim(),
            ManagerName = txtManager.Text.Trim(),
            Phone = Fmt.NullIfBlank(txtPhone.Text),
            Address = Fmt.NullIfBlank(txtAddress.Text),
            Notes = Fmt.NullIfBlank(txtNotes.Text),
            LicenseIssueDate = Fmt.ToDateOnly(dtpIssue.Value),
            LicenseExpiryDate = Fmt.ToDateOnly(dtpExpiry.Value),
            IsActive = chkActive.Checked
        };

        btnSave.Enabled = false;
        try
        {
            var saved = await AppServices.Institutes.SaveAsync(_mode == enMode.Update ? _instituteId : 0, request);
            lblInstituteId.Text = saved.InstituteId.ToString();
            Msg.Info("تم حفظ بيانات المعهد بنجاح.");
            DataBack?.Invoke(this, saved.InstituteId);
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

    private void dtpExpiry_ValueChanged(object? sender, EventArgs e) => UpdateActiveState();

    /// <summary>A license that has expired cannot be active: the box unchecks and locks until the date is today or later.</summary>
    private void UpdateActiveState()
    {
        var allowed = dtpExpiry.Value.Date >= DateTime.Today;
        if (!allowed) chkActive.Checked = false;
        chkActive.Enabled = allowed;
        chkActive.Text = allowed ? "ترخيص ساري / نشط" : "غير نشط (الترخيص منتهي)";
    }

    private void ValidateExpiryDate(object? sender, CancelEventArgs e)
    {
        if (dtpExpiry.Value.Date < dtpIssue.Value.Date)
        {
            e.Cancel = true;
            errorProvider1.SetError(dtpExpiry, "تاريخ انتهاء الترخيص يجب أن يكون بعد تاريخ الإصدار أو مساوياً له.");
            return;
        }

        errorProvider1.SetError(dtpExpiry, string.Empty);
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
