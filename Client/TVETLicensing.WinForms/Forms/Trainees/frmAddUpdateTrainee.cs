using System.ComponentModel;

namespace TVETLicensing.WinForms.Forms.Trainees;

public partial class frmAddUpdateTrainee : ThemedForm
{
    public delegate void DataBackEventHandler(object sender, int traineeId);
    public event DataBackEventHandler? DataBack;

    private enum enMode { AddNew = 0, Update = 1 }

    private readonly enMode _mode;
    private readonly int _traineeId;

    public frmAddUpdateTrainee()
    {
        InitializeComponent();
        _mode = enMode.AddNew;
    }

    public frmAddUpdateTrainee(int traineeId)
    {
        InitializeComponent();
        _mode = enMode.Update;
        _traineeId = traineeId;
    }

    private async void frmAddUpdateTrainee_Load(object? sender, EventArgs e)
    {
        if (_mode == enMode.AddNew)
        {
            lblTitle.Text = "إضافة متدرب جديد";
            return;
        }

        lblTitle.Text = "تعديل بيانات المتدرب";

        try
        {
            var found = await AppServices.Trainees.GetByIdAsync(_traineeId);
            if (found is null)
            {
                Msg.Error("المتدرب غير موجود.");
                Close();
                return;
            }

            lblTraineeId.Text = found.TraineeId.ToString();
            txtNationalNo.Text = found.NationalNo ?? string.Empty;
            txtFullName.Text = found.FullName;
            txtPhone.Text = found.Phone ?? string.Empty;
            txtAddress.Text = found.Address ?? string.Empty;
        }
        catch (Exception ex)
        {
            Msg.Error($"فشل تحميل بيانات المتدرب: {ex.Message}");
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

        var request = new SaveTraineeRequest
        {
            NationalNo = Fmt.NullIfBlank(txtNationalNo.Text),
            FullName = txtFullName.Text.Trim(),
            Phone = Fmt.NullIfBlank(txtPhone.Text),
            Address = Fmt.NullIfBlank(txtAddress.Text)
        };

        btnSave.Enabled = false;
        try
        {
            var saved = await AppServices.Trainees.SaveAsync(_mode == enMode.Update ? _traineeId : 0, request);
            lblTraineeId.Text = saved.TraineeId.ToString();
            Msg.Info("تم حفظ بيانات المتدرب بنجاح.");
            DataBack?.Invoke(this, saved.TraineeId);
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
