using System.ComponentModel;

namespace TVETLicensing.WinForms.Forms.Trainers;

public partial class frmAddUpdateTrainer : ThemedForm
{
    private enum enMode { AddNew = 0, Update = 1 }

    private readonly enMode _mode;
    private readonly int _trainerId;

    public frmAddUpdateTrainer()
    {
        InitializeComponent();
        _mode = enMode.AddNew;
    }

    public frmAddUpdateTrainer(int trainerId)
    {
        InitializeComponent();
        _mode = enMode.Update;
        _trainerId = trainerId;
    }

    private async void frmAddUpdateTrainer_Load(object? sender, EventArgs e)
    {
        try
        {
            var institutes = await AppServices.Institutes.GetAllAsync();
            cbInstitute.DisplayMember = nameof(InstituteDto.Name);
            cbInstitute.ValueMember = nameof(InstituteDto.InstituteId);
            cbInstitute.DataSource = institutes;

            // The graduation date is optional: its check box turns it on.
            dtpGradDate.Checked = false;

            if (_mode == enMode.AddNew)
            {
                lblTitle.Text = "إضافة مدرب جديد";
                chkActive.Checked = true;
                return;
            }

            lblTitle.Text = "تعديل بيانات المدرب";
            var found = await AppServices.Trainers.GetByIdAsync(_trainerId);
            if (found is null)
            {
                Msg.Error("المدرب غير موجود.");
                Close();
                return;
            }

            lblTrainerId.Text = found.TrainerId.ToString();
            cbInstitute.SelectedValue = found.InstituteId;
            txtFullName.Text = found.FullName;
            txtQualification.Text = found.Qualification;
            txtPhone.Text = found.Phone ?? string.Empty;
            dtpGradDate.Checked = found.GraduationDate.HasValue;
            if (found.GraduationDate.HasValue)
                dtpGradDate.Value = Fmt.ToDateTime(found.GraduationDate.Value);
            chkActive.Checked = found.IsActive;
        }
        catch (Exception ex)
        {
            Msg.Error($"فشل تحميل البيانات: {ex.Message}");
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

        if (cbInstitute.SelectedValue is not int instituteId)
        {
            Msg.Warn("اختر المعهد التابع له المدرب.");
            return;
        }

        var request = new SaveTrainerRequest
        {
            InstituteId = instituteId,
            FullName = txtFullName.Text.Trim(),
            Qualification = txtQualification.Text.Trim(),
            Phone = Fmt.NullIfBlank(txtPhone.Text),
            GraduationDate = dtpGradDate.Checked ? Fmt.ToDateOnly(dtpGradDate.Value) : null,
            IsActive = chkActive.Checked
        };

        btnSave.Enabled = false;
        try
        {
            await AppServices.Trainers.SaveAsync(_mode == enMode.Update ? _trainerId : 0, request);
            Msg.Info("تم حفظ بيانات المدرب بنجاح.");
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
