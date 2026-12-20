namespace TVETLicensing.WinForms.Forms.Programs;

public partial class frmInstitutePrograms : ThemedForm
{
    private int _instituteId = -1;
    private int _editingId;                      // 0 = licensing a new program

    public frmInstitutePrograms()
    {
        InitializeComponent();
        ctrlInstituteCardWithFilter1.OnInstituteSelected += CtrlInstituteCardWithFilter1_OnInstituteSelected;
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
        cmsInstitutePrograms.Enabled = session.CanWrite;
    }

    private async void frmInstitutePrograms_Load(object? sender, EventArgs e)
    {
        dtpExpiryDate.Checked = false;
        chkActive.Checked = true;
        btnAssign.Enabled = false;

        try
        {
            var programs = await AppServices.Programs.GetAllAsync();
            var items = programs
                .Where(x => x.IsActive)
                .Select(x => new ListItem(x.ProgramId, $"{x.Name} ({x.ProgramType})"))
                .ToList();
            cbPrograms.DisplayMember = nameof(ListItem.Text);
            cbPrograms.ValueMember = nameof(ListItem.Id);
            cbPrograms.DataSource = items;
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل البرامج: {ex.Message}");
        }
    }

    private async void CtrlInstituteCardWithFilter1_OnInstituteSelected(int instituteId)
    {
        _instituteId = instituteId;
        ResetEditor();
        await RefreshListAsync();
    }

    private async Task RefreshListAsync()
    {
        if (_instituteId <= 0)
        {
            dgvInstitutePrograms.DataSource = null;
            lblRecords.Text = "عدد البرامج المرخصة: 0";
            return;
        }

        try
        {
            var list = await AppServices.InstitutePrograms.GetAllAsync(_instituteId);
            dgvInstitutePrograms.DataSource = list;
            lblRecords.Text = $"عدد البرامج المرخصة: {list.Count}";
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل البرامج المرخصة: {ex.Message}");
        }
    }

    private void ResetEditor()
    {
        _editingId = 0;
        btnAssign.Text = "ترخيص البرنامج للمعهد";
        btnCancelEdit.Visible = false;
        cbPrograms.Enabled = true;
        dtpLicenseDate.Value = DateTime.Today;
        dtpExpiryDate.Value = DateTime.Today.AddYears(1);
        dtpExpiryDate.Checked = false;
        chkActive.Checked = true;
        UpdateActiveState();
        btnAssign.Enabled = _instituteId > 0 && cbPrograms.Items.Count > 0;
    }

    private void dtpExpiryDate_ValueChanged(object? sender, EventArgs e) => UpdateActiveState();

    /// <summary>An expired license cannot be active. Without an expiry date it can be.</summary>
    private void UpdateActiveState()
    {
        var allowed = !dtpExpiryDate.Checked || dtpExpiryDate.Value.Date >= DateTime.Today;
        if (!allowed) chkActive.Checked = false;
        chkActive.Enabled = allowed;
        chkActive.Text = allowed ? "ترخيص نشط" : "غير نشط (تاريخ الانتهاء قد مضى)";
    }

    private async void btnAssign_Click(object? sender, EventArgs e)
    {
        if (_instituteId <= 0 || cbPrograms.SelectedValue is not int programId)
        {
            Msg.Warn("اختر المعهد والبرنامج.");
            return;
        }

        if (dtpExpiryDate.Checked && dtpExpiryDate.Value.Date < dtpLicenseDate.Value.Date)
        {
            Msg.Warn("تاريخ انتهاء الترخيص لا يمكن أن يسبق تاريخ الترخيص.");
            return;
        }

        var request = new SaveInstituteProgramRequest
        {
            InstituteId = _instituteId,
            ProgramId = programId,
            LicenseDate = Fmt.ToDateOnly(dtpLicenseDate.Value),
            ExpiryDate = dtpExpiryDate.Checked ? Fmt.ToDateOnly(dtpExpiryDate.Value) : null,
            IsActive = chkActive.Checked
        };

        btnAssign.Enabled = false;
        try
        {
            var wasEditing = _editingId > 0;
            await AppServices.InstitutePrograms.SaveAsync(_editingId, request);
            ResetEditor();
            await RefreshListAsync();
            Msg.Info(wasEditing ? "تم تعديل الترخيص بنجاح." : "تم ترخيص البرنامج للمعهد بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"خطأ: {ex.Message}");
            btnAssign.Enabled = true;
        }
    }

    private void btnCancelEdit_Click(object? sender, EventArgs e) => ResetEditor();

    private void StartEdit()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<InstituteProgramDto>(dgvInstitutePrograms) is not { } item) return;

        _editingId = item.InstituteProgramId;

        // The API only updates the dates and the active flag of an existing license.
        var items = new List<ListItem> { new(item.ProgramId, $"{item.ProgramName} ({item.ProgramType})") };
        cbPrograms.DataSource = items;
        cbPrograms.Enabled = false;

        dtpLicenseDate.Value = Fmt.ToDateTime(item.LicenseDate);
        dtpExpiryDate.Checked = item.ExpiryDate.HasValue;
        if (item.ExpiryDate.HasValue) dtpExpiryDate.Value = Fmt.ToDateTime(item.ExpiryDate.Value);
        chkActive.Checked = item.IsActive;
        UpdateActiveState();

        btnAssign.Text = "حفظ التعديل";
        btnAssign.Enabled = true;
        btnCancelEdit.Visible = true;
    }

    private void editToolStripMenuItem_Click(object? sender, EventArgs e) => StartEdit();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<InstituteProgramDto>(dgvInstitutePrograms) is not { } item) return;
        if (!Msg.Confirm($"إلغاء ترخيص برنامج [{item.ProgramName}] للمعهد؟", "تأكيد الحذف")) return;

        try
        {
            await AppServices.InstitutePrograms.DeleteAsync(item.InstituteProgramId);
            ResetEditor();
            await RefreshListAsync();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }
    }

    private void dgvInstitutePrograms_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvInstitutePrograms, e);

    private void dgvInstitutePrograms_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) StartEdit();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
