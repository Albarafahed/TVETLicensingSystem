using System.Globalization;

namespace TVETLicensing.WinForms.Forms.Certificates;

public partial class frmIssueCertificate : ThemedForm
{
    /// <summary>Same value as the API (LicenseRules.MinAttendanceRatio): a "Passed" result needs this share of the program hours.</summary>
    private const decimal MinAttendanceRatio = 0.90m;

    private int _traineeId = -1;
    private int _editingId;                                  // 0 = issuing a new certificate
    private List<EnrollmentDto> _enrollments = [];
    private List<CertificateDto> _certificates = [];
    private Dictionary<int, decimal> _programHours = new();
    private bool _updating;

    public frmIssueCertificate()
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
        cmsCertificates.Enabled = session.CanWrite;
    }

    private async void frmIssueCertificate_Load(object? sender, EventArgs e)
    {
        cbResult.SelectedIndex = -1;
        dtpAccreditation.Enabled = false;
        btnIssue.Enabled = false;

        try
        {
            var programs = await AppServices.Programs.GetAllAsync();
            _programHours = programs.ToDictionary(x => x.ProgramId, x => x.DurationHours);
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل البرامج: {ex.Message}");
        }

        UpdateState();
    }

    private async void CtrlTraineeCardWithFilter1_OnTraineeSelected(int traineeId)
    {
        _traineeId = traineeId;
        _enrollments = [];
        _certificates = [];

        if (traineeId > 0)
        {
            try
            {
                _enrollments = await AppServices.Enrollments.GetAllAsync(traineeId: traineeId);
                _certificates = await AppServices.Certificates.GetAllAsync(traineeId: traineeId);
            }
            catch (Exception ex)
            {
                Msg.Error($"تعذر تحميل بيانات المتدرب: {ex.Message}");
            }
        }

        ResetEditor();
        ShowCertificates();

        if (traineeId > 0 && cbEnrollment.Items.Count == 0)
            Msg.Warn("لا توجد تسجيلات مكتملة بدون شهادة لهذا المتدرب. تُصدر الشهادة فقط للتسجيل الذي حالته Completed.");
    }

    private void ShowCertificates()
    {
        dgvCertificates.DataSource = _certificates;
        lblRecords.Text = $"عدد الشهادات: {_certificates.Count}";
    }

    /// <summary>Lists completed enrollments that have no certificate yet (plus the one being edited).</summary>
    private void BindEnrollments(int? includeEnrollmentId)
    {
        var withCertificate = _certificates.Select(x => x.EnrollmentId).ToHashSet();
        var items = _enrollments
            .Where(x => x.EnrollmentId == includeEnrollmentId || (x.Status == "Completed" && !withCertificate.Contains(x.EnrollmentId)))
            .Select(x => new ListItem(x.EnrollmentId, $"{x.ProgramName} - {x.InstituteName} ({x.AttendedHours} ساعة)"))
            .ToList();

        cbEnrollment.DisplayMember = nameof(ListItem.Text);
        cbEnrollment.ValueMember = nameof(ListItem.Id);
        cbEnrollment.DataSource = items;
        UpdateState();
    }

    private void ResetEditor()
    {
        _editingId = 0;
        btnIssue.Text = "إصدار الشهادة";
        btnCancelEdit.Visible = false;
        cbEnrollment.Enabled = true;
        BindEnrollments(null);

        txtCertNumber.Clear();
        txtScore.Clear();
        txtGrade.Clear();
        cbResult.SelectedIndex = -1;
        dtpIssueDate.Value = DateTime.Today;
        dtpAccreditation.Value = DateTime.Today;
        chkAccredited.Checked = false;
        UpdateState();
    }

    private void cbEnrollment_SelectedIndexChanged(object? sender, EventArgs e) => UpdateState();
    private void txtCertNumber_TextChanged(object? sender, EventArgs e) => UpdateState();
    private void txtScore_TextChanged(object? sender, EventArgs e) => UpdateState();
    private void dtpIssueDate_ValueChanged(object? sender, EventArgs e) => UpdateState();
    private void dtpAccreditation_ValueChanged(object? sender, EventArgs e) => UpdateState();

    private void chkAccredited_CheckedChanged(object? sender, EventArgs e)
    {
        dtpAccreditation.Enabled = chkAccredited.Checked;
        UpdateState();
    }

    private const decimal PassMark = 60m;

    private static string GradeFor(decimal score) =>
        score >= 90 ? "ممتاز" : score >= 80 ? "جيد جداً" : score >= 70 ? "جيد" : score >= 60 ? "مقبول" : "راسب";

    private EnrollmentDto? SelectedEnrollment() =>
        cbEnrollment.SelectedValue is int id ? _enrollments.FirstOrDefault(x => x.EnrollmentId == id) : null;

    private bool HasEnoughAttendance(EnrollmentDto enrollment) =>
        !_programHours.TryGetValue(enrollment.ProgramId, out var hours) || enrollment.AttendedHours >= hours * MinAttendanceRatio;

    /// <summary>
    /// Keeps the screen consistent in one place: derives the grade and the result from the score,
    /// explains what is still missing, and enables the issue button only when everything is valid.
    /// </summary>
    private void UpdateState()
    {
        if (_updating) return;
        _updating = true;
        try
        {
            var problems = new List<string>();
            var enrollment = SelectedEnrollment();

            if (_traineeId <= 0) problems.Add("اختر المتدرب");
            else if (enrollment is null) problems.Add("اختر التسجيل المكتمل");

            if (string.IsNullOrWhiteSpace(txtCertNumber.Text)) problems.Add("أدخل رقم الشهادة");

            decimal score = 0;
            var scoreValid = false;
            if (string.IsNullOrWhiteSpace(txtScore.Text)) problems.Add("أدخل الدرجة");
            else if (!TryParseScore(txtScore.Text, out score) || score < 0 || score > 100) problems.Add("الدرجة يجب أن تكون بين 0 و 100");
            else scoreValid = true;

            lblAttendanceHint.ForeColor = UiTheme.Muted;
            if (enrollment is null)
                lblAttendanceHint.Text = _traineeId > 0 ? "لا يوجد تسجيل مكتمل متاح." : "اختر المتدرب ثم التسجيل المكتمل.";
            else if (_programHours.TryGetValue(enrollment.ProgramId, out var hours))
                lblAttendanceHint.Text = $"الحد الأدنى للحضور لنتيجة Passed: {hours * MinAttendanceRatio:0.##} ساعة، وحضر المتدرب: {enrollment.AttendedHours} ساعة.";
            else
                lblAttendanceHint.Text = $"ساعات الحضور: {enrollment.AttendedHours}";

            if (scoreValid)
            {
                txtGrade.Text = GradeFor(score);
                var enoughAttendance = enrollment is null || HasEnoughAttendance(enrollment);
                var result = score >= PassMark && enoughAttendance ? "Passed" : "Failed";
                if (cbResult.Text != result) cbResult.SelectedItem = result;

                if (score >= PassMark && !enoughAttendance)
                {
                    lblAttendanceHint.Text += " النتيجة Failed لأن الحضور أقل من الحد الأدنى.";
                    lblAttendanceHint.ForeColor = UiTheme.Danger;
                }
            }
            else
            {
                txtGrade.Clear();
                cbResult.SelectedIndex = -1;
            }

            if (chkAccredited.Checked && dtpAccreditation.Value.Date < dtpIssueDate.Value.Date)
                problems.Add("تاريخ الاعتماد لا يسبق تاريخ الإصدار");

            var ok = problems.Count == 0;
            lblValidation.Text = ok ? "البيانات مكتملة وصحيحة." : "المطلوب: " + string.Join("، ", problems);
            lblValidation.ForeColor = ok ? UiTheme.Success : UiTheme.Danger;
            btnIssue.Enabled = ok && AppServices.Session.CanWrite;
        }
        finally
        {
            _updating = false;
        }
    }

    private static bool TryParseScore(string text, out decimal score) =>
        decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out score) ||
        decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out score);

    private async void btnIssue_Click(object? sender, EventArgs e)
    {
        if (cbEnrollment.SelectedValue is not int enrollmentId)
        {
            Msg.Warn("اختر التسجيل المكتمل.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtCertNumber.Text) || string.IsNullOrWhiteSpace(txtGrade.Text))
        {
            Msg.Warn("أدخل رقم الشهادة والتقدير.");
            return;
        }

        if (!TryParseScore(txtScore.Text, out var score) || score < 0 || score > 100)
        {
            Msg.Warn("أدخل درجة صحيحة بين 0 و 100.");
            txtScore.Focus();
            return;
        }

        if (chkAccredited.Checked && dtpAccreditation.Value.Date < dtpIssueDate.Value.Date)
        {
            Msg.Warn("تاريخ الاعتماد لا يمكن أن يسبق تاريخ الإصدار.");
            return;
        }

        var request = new SaveCertificateRequest
        {
            CertificateNumber = txtCertNumber.Text.Trim(),
            EnrollmentId = enrollmentId,
            Score = score,
            GradeValuation = txtGrade.Text.Trim(),
            ResultStatus = cbResult.Text,
            IssueDate = Fmt.ToDateOnly(dtpIssueDate.Value),
            IsAccredited = chkAccredited.Checked,
            AccreditationDate = chkAccredited.Checked ? Fmt.ToDateOnly(dtpAccreditation.Value) : null
        };

        btnIssue.Enabled = false;
        try
        {
            var wasEditing = _editingId > 0;
            var saved = await AppServices.Certificates.SaveAsync(_editingId, request);
            _certificates = await AppServices.Certificates.GetAllAsync(traineeId: _traineeId);
            ResetEditor();
            ShowCertificates();
            Msg.Info(wasEditing ? $"تم تعديل الشهادة رقم [{saved.CertificateNumber}] بنجاح."
                                : $"تم إصدار الشهادة رقم [{saved.CertificateNumber}] بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"خطأ أثناء الحفظ: {ex.Message}");
            btnIssue.Enabled = true;
        }
    }

    private void btnCancelEdit_Click(object? sender, EventArgs e) => ResetEditor();

    private void StartEdit()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<CertificateDto>(dgvCertificates) is not { } item) return;

        _editingId = item.CertificateId;
        BindEnrollments(item.EnrollmentId);
        cbEnrollment.SelectedValue = item.EnrollmentId;

        txtCertNumber.Text = item.CertificateNumber;
        txtScore.Text = item.Score?.ToString("0.##", CultureInfo.InvariantCulture) ?? string.Empty;
        txtGrade.Text = item.GradeValuation;
        cbResult.SelectedItem = item.ResultStatus;
        dtpIssueDate.Value = Fmt.ToDateTime(item.IssueDate);
        chkAccredited.Checked = item.IsAccredited;
        if (item.AccreditationDate.HasValue) dtpAccreditation.Value = Fmt.ToDateTime(item.AccreditationDate.Value);

        btnIssue.Text = "حفظ التعديل";
        btnCancelEdit.Visible = true;
        UpdateState();
    }

    private void editToolStripMenuItem_Click(object? sender, EventArgs e) => StartEdit();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<CertificateDto>(dgvCertificates) is not { } item) return;
        if (!Msg.Confirm($"هل أنت متأكد من حذف الشهادة رقم [{item.CertificateNumber}]؟", "تأكيد الحذف")) return;

        try
        {
            await AppServices.Certificates.DeleteAsync(item.CertificateId);
            _certificates = await AppServices.Certificates.GetAllAsync(traineeId: _traineeId);
            ResetEditor();
            ShowCertificates();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }
    }

    private void dgvCertificates_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvCertificates, e);

    private void dgvCertificates_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) StartEdit();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
