namespace TVETLicensing.WinForms.Forms.Enrollments;

public partial class frmManageEnrollments : ThemedForm
{
    private int _traineeId = -1;
    private int _editingId;                      // 0 = registering a new enrollment
    private List<InstituteProgramDto> _programs = [];

    public frmManageEnrollments()
    {
        InitializeComponent();
        ctrlTraineeCardWithFilter1.OnTraineeSelected += CtrlTraineeCardWithFilter1_OnTraineeSelected;
        ApplyPermissions();
    }

    /// <summary>The API enforces every permission; this hides what the signed-in role cannot use.</summary>
    private void ApplyPermissions()
    {
        var session = AppServices.Session;
        pnlAction.Visible = session.CanWrite;
        if (!session.CanWrite)
            tlpMain.RowStyles[2] = new RowStyle(SizeType.Absolute, 0F);

        editToolStripMenuItem.Visible = session.CanWrite;
        deleteToolStripMenuItem.Visible = session.CanDelete;
        cmsEnrollments.Enabled = session.CanWrite;
    }

    private async void frmManageEnrollments_Load(object? sender, EventArgs e)
    {
        cbStatus.SelectedIndex = 0;
        UpdateStatusFields();

        try
        {
            _programs = await AppServices.InstitutePrograms.GetAllAsync();
            BindPrograms(null);
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل البرامج المرخصة: {ex.Message}");
        }

        UpdateButtons();
    }

    /// <summary>Only active, unexpired licenses can take new enrollments (the API checks this too).</summary>
    private void BindPrograms(int? includeId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var items = _programs
            .Where(x => (x.IsActive && (x.ExpiryDate is null || x.ExpiryDate.Value >= today)) || x.InstituteProgramId == includeId)
            .Select(x => new ListItem(x.InstituteProgramId, $"{x.InstituteName} - {x.ProgramName}"))
            .ToList();

        cbInstituteProgram.DisplayMember = nameof(ListItem.Text);
        cbInstituteProgram.ValueMember = nameof(ListItem.Id);
        cbInstituteProgram.DataSource = items;
    }

    private async void CtrlTraineeCardWithFilter1_OnTraineeSelected(int traineeId)
    {
        _traineeId = traineeId;
        ResetEditor();
        await RefreshListAsync();
    }

    private async Task RefreshListAsync()
    {
        if (_traineeId <= 0)
        {
            dgvEnrollments.DataSource = null;
            lblRecords.Text = "عدد التسجيلات: 0";
            return;
        }

        try
        {
            var list = await AppServices.Enrollments.GetAllAsync(traineeId: _traineeId);
            dgvEnrollments.DataSource = list;
            lblRecords.Text = $"عدد التسجيلات: {list.Count}";
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل التسجيلات: {ex.Message}");
        }
    }

    private void UpdateButtons() =>
        btnEnroll.Enabled = _traineeId > 0 && cbInstituteProgram.Items.Count > 0;

    private void cbStatus_SelectedIndexChanged(object? sender, EventArgs e) => UpdateStatusFields();

    /// <summary>Completed needs a completion date; Withdrawn needs a withdrawal date and optional reason.</summary>
    private void UpdateStatusFields()
    {
        var status = cbStatus.Text;
        dtpCompletion.Enabled = status == "Completed";
        dtpWithdrawn.Enabled = status == "Withdrawn";
        txtWithdrawalReason.Enabled = status == "Withdrawn";
    }

    private void ResetEditor()
    {
        _editingId = 0;
        btnEnroll.Text = "تسجيل";
        btnCancelEdit.Visible = false;
        cbInstituteProgram.Enabled = true;
        BindPrograms(null);
        dtpEnrollDate.Value = DateTime.Today;
        dtpCompletion.Value = DateTime.Today;
        dtpWithdrawn.Value = DateTime.Today;
        nudHours.Value = 0;
        txtWithdrawalReason.Clear();
        cbStatus.SelectedIndex = 0;
        UpdateStatusFields();
        UpdateButtons();
    }

    private async void btnEnroll_Click(object? sender, EventArgs e)
    {
        if (_traineeId <= 0 || cbInstituteProgram.SelectedValue is not int instituteProgramId)
        {
            Msg.Warn("اختر المتدرب والبرنامج المرخص.");
            return;
        }

        var status = cbStatus.Text;
        if (string.IsNullOrWhiteSpace(status))
        {
            Msg.Warn("اختر حالة التسجيل.");
            return;
        }

        var enrollDate = dtpEnrollDate.Value.Date;
        if (status == "Completed" && dtpCompletion.Value.Date < enrollDate)
        {
            Msg.Warn("تاريخ الإكمال لا يمكن أن يسبق تاريخ التسجيل.");
            return;
        }

        if (status == "Withdrawn" && dtpWithdrawn.Value.Date < enrollDate)
        {
            Msg.Warn("تاريخ الانسحاب لا يمكن أن يسبق تاريخ التسجيل.");
            return;
        }

        var request = new SaveEnrollmentRequest
        {
            TraineeId = _traineeId,
            InstituteProgramId = instituteProgramId,
            EnrollmentDate = Fmt.ToDateOnly(enrollDate),
            CompletionDate = status == "Completed" ? Fmt.ToDateOnly(dtpCompletion.Value) : null,
            AttendedHours = (int)nudHours.Value,
            Status = status,
            WithdrawnDate = status == "Withdrawn" ? Fmt.ToDateOnly(dtpWithdrawn.Value) : null,
            WithdrawalReason = status == "Withdrawn" ? Fmt.NullIfBlank(txtWithdrawalReason.Text) : null
        };

        btnEnroll.Enabled = false;
        try
        {
            var wasEditing = _editingId > 0;
            await AppServices.Enrollments.SaveAsync(_editingId, request);
            ResetEditor();
            await RefreshListAsync();
            Msg.Info(wasEditing ? "تم تعديل التسجيل بنجاح." : "تم تسجيل المتدرب في البرنامج بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"خطأ: {ex.Message}");
            UpdateButtons();
        }
    }

    private void btnCancelEdit_Click(object? sender, EventArgs e) => ResetEditor();

    private void StartEdit()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<EnrollmentDto>(dgvEnrollments) is not { } item) return;

        _editingId = item.EnrollmentId;
        BindPrograms(item.InstituteProgramId);
        cbInstituteProgram.SelectedValue = item.InstituteProgramId;
        dtpEnrollDate.Value = Fmt.ToDateTime(item.EnrollmentDate);
        nudHours.Value = Math.Min(nudHours.Maximum, Math.Max(nudHours.Minimum, item.AttendedHours));
        cbStatus.SelectedItem = item.Status;
        if (item.CompletionDate.HasValue) dtpCompletion.Value = Fmt.ToDateTime(item.CompletionDate.Value);
        if (item.WithdrawnDate.HasValue) dtpWithdrawn.Value = Fmt.ToDateTime(item.WithdrawnDate.Value);
        txtWithdrawalReason.Text = item.WithdrawalReason ?? string.Empty;
        UpdateStatusFields();

        btnEnroll.Text = "حفظ التعديل";
        btnEnroll.Enabled = true;
        btnCancelEdit.Visible = true;
    }

    private void editToolStripMenuItem_Click(object? sender, EventArgs e) => StartEdit();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<EnrollmentDto>(dgvEnrollments) is not { } item) return;
        if (!Msg.Confirm($"هل أنت متأكد من حذف تسجيل المتدرب في برنامج [{item.ProgramName}]؟", "تأكيد الحذف")) return;

        try
        {
            await AppServices.Enrollments.DeleteAsync(item.EnrollmentId);
            if (_editingId == item.EnrollmentId) ResetEditor();
            await RefreshListAsync();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }
    }

    private void dgvEnrollments_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvEnrollments, e);

    private void dgvEnrollments_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) StartEdit();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
