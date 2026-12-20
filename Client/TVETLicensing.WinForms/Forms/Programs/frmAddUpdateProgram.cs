using System.ComponentModel;

namespace TVETLicensing.WinForms.Forms.Programs;

public partial class frmAddUpdateProgram : ThemedForm
{
    private enum enMode { AddNew = 0, Update = 1 }

    private readonly enMode _mode;
    private readonly int _programId;

    public frmAddUpdateProgram()
    {
        InitializeComponent();
        _mode = enMode.AddNew;
    }

    public frmAddUpdateProgram(int programId)
    {
        InitializeComponent();
        _mode = enMode.Update;
        _programId = programId;
    }

    private async void frmAddUpdateProgram_Load(object? sender, EventArgs e)
    {
        // Start and end dates are optional: each date has a check box that turns it on.
        dtpStart.Checked = false;
        dtpEnd.Checked = false;
        cbType.SelectedIndex = 0;

        if (_mode == enMode.AddNew)
        {
            lblTitle.Text = "إضافة برنامج تدريبي جديد";
            nudHours.Value = 40;
            chkActive.Checked = true;
            UpdateActiveState();
            return;
        }

        lblTitle.Text = "تعديل البرنامج التدريبي";

        try
        {
            var found = await AppServices.Programs.GetByIdAsync(_programId);
            if (found is null)
            {
                Msg.Error("البرنامج غير موجود.");
                Close();
                return;
            }

            lblProgramId.Text = found.ProgramId.ToString();
            txtName.Text = found.Name;
            cbType.Text = found.ProgramType;
            nudHours.Value = Math.Min(nudHours.Maximum, Math.Max(nudHours.Minimum, found.DurationHours));
            dtpStart.Checked = found.StartDate.HasValue;
            if (found.StartDate.HasValue) dtpStart.Value = Fmt.ToDateTime(found.StartDate.Value);
            dtpEnd.Checked = found.EndDate.HasValue;
            if (found.EndDate.HasValue) dtpEnd.Value = Fmt.ToDateTime(found.EndDate.Value);
            chkActive.Checked = found.IsActive;
            UpdateActiveState();
        }
        catch (Exception ex)
        {
            Msg.Error($"فشل تحميل البرنامج: {ex.Message}");
            Close();
        }
    }

    private void dtpEnd_ValueChanged(object? sender, EventArgs e) => UpdateActiveState();

    /// <summary>A program whose end date has passed cannot be active. Without an end date it can be.</summary>
    private void UpdateActiveState()
    {
        var allowed = !dtpEnd.Checked || dtpEnd.Value.Date >= DateTime.Today;
        if (!allowed) chkActive.Checked = false;
        chkActive.Enabled = allowed;
        chkActive.Text = allowed ? "برنامج نشط" : "غير نشط (تاريخ الانتهاء قد مضى)";
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (!ValidateChildren())
        {
            Msg.Warn("يرجى تصحيح الحقول الموضحة بعلامة الخطأ.");
            return;
        }

        if (string.IsNullOrWhiteSpace(cbType.Text))
        {
            Msg.Warn("أدخل نوع البرنامج.");
            return;
        }

        if (dtpStart.Checked && dtpEnd.Checked && dtpEnd.Value.Date < dtpStart.Value.Date)
        {
            Msg.Warn("تاريخ الانتهاء يجب أن يكون بعد تاريخ البدء.");
            return;
        }

        var request = new SaveProgramRequest
        {
            Name = txtName.Text.Trim(),
            ProgramType = cbType.Text.Trim(),
            DurationHours = nudHours.Value,
            StartDate = dtpStart.Checked ? Fmt.ToDateOnly(dtpStart.Value) : null,
            EndDate = dtpEnd.Checked ? Fmt.ToDateOnly(dtpEnd.Value) : null,
            IsActive = chkActive.Checked
        };

        btnSave.Enabled = false;
        try
        {
            await AppServices.Programs.SaveAsync(_mode == enMode.Update ? _programId : 0, request);
            Msg.Info("تم حفظ البرنامج بنجاح.");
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
