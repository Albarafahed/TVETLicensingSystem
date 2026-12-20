namespace TVETLicensing.WinForms.Forms.FeeBonds;

public partial class frmManageFeeBonds : ThemedForm
{
    private int _instituteId = -1;
    private int _editingId;                      // 0 = registering a new bond
    private List<FeeBondDto> _bonds = [];

    public frmManageFeeBonds()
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
        cmsBonds.Enabled = session.CanWrite;
    }

    private void frmManageFeeBonds_Load(object? sender, EventArgs e) => btnAddBond.Enabled = false;

    private async void CtrlInstituteCardWithFilter1_OnInstituteSelected(int instituteId)
    {
        _instituteId = instituteId;
        _editingId = 0;
        cbPrograms.DataSource = null;
        btnAddBond.Enabled = false;

        if (instituteId <= 0)
        {
            dgvBonds.DataSource = null;
            ShowSummary(new List<FeeBondDto>());
            return;
        }

        try
        {
            var programs = await AppServices.InstitutePrograms.GetAllAsync(instituteId);
            var items = programs.Select(x => new ListItem(x.InstituteProgramId, x.ProgramName)).ToList();
            cbPrograms.DisplayMember = nameof(ListItem.Text);
            cbPrograms.ValueMember = nameof(ListItem.Id);
            cbPrograms.DataSource = items;
            btnAddBond.Enabled = items.Count > 0;

            ResetEditor();
            await LoadBondsAsync();

            if (items.Count == 0)
                Msg.Warn("لا توجد برامج مرخصة لهذا المعهد. رخّص برنامجاً أولاً من شاشة تراخيص البرامج.");
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل بيانات المعهد: {ex.Message}");
        }
    }

    private async Task LoadBondsAsync()
    {
        if (_instituteId <= 0) return;

        _bonds = await AppServices.FeeBonds.GetAllAsync(_instituteId);
        dgvBonds.DataSource = _bonds;
        ShowSummary(_bonds);
    }

    private void ShowSummary(List<FeeBondDto> bonds) =>
        lblRecords.Text = $"عدد السندات: {bonds.Count}   |   إجمالي التحصيل: {bonds.Sum(x => x.Amount):N2}";

    private void ResetEditor()
    {
        _editingId = 0;
        btnAddBond.Text = "تسجيل السند";
        btnCancelEdit.Visible = false;
        txtBondNo.Clear();
        txtDescription.Clear();
        nudAmount.Value = nudAmount.Minimum;
        dtpBondDate.Value = DateTime.Today;
        btnAddBond.Enabled = _instituteId > 0 && cbPrograms.Items.Count > 0;
    }

    private async void btnAddBond_Click(object? sender, EventArgs e)
    {
        if (cbPrograms.SelectedValue is not int instituteProgramId)
        {
            Msg.Warn("اختر البرنامج المرخص.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBondNo.Text) || nudAmount.Value <= 0)
        {
            Msg.Warn("أدخل رقم السند ومبلغاً أكبر من صفر.");
            return;
        }

        var request = new SaveFeeBondRequest
        {
            BondNumber = txtBondNo.Text.Trim(),
            InstituteProgramId = instituteProgramId,
            BondDate = Fmt.ToDateOnly(dtpBondDate.Value),
            Amount = nudAmount.Value,
            Description = Fmt.NullIfBlank(txtDescription.Text)
        };

        btnAddBond.Enabled = false;
        try
        {
            var wasEditing = _editingId > 0;
            await AppServices.FeeBonds.SaveAsync(_editingId, request);
            ResetEditor();
            await LoadBondsAsync();
            Msg.Info(wasEditing ? "تم تعديل سند التحصيل بنجاح." : "تم تسجيل سند التحصيل بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"خطأ: {ex.Message}");
            btnAddBond.Enabled = true;
        }
    }

    private void btnCancelEdit_Click(object? sender, EventArgs e) => ResetEditor();

    private void StartEdit()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<FeeBondDto>(dgvBonds) is not { } item) return;

        _editingId = item.FeeBondId;
        cbPrograms.SelectedValue = item.InstituteProgramId;
        txtBondNo.Text = item.BondNumber;
        dtpBondDate.Value = Fmt.ToDateTime(item.BondDate);
        nudAmount.Value = Math.Min(nudAmount.Maximum, Math.Max(nudAmount.Minimum, item.Amount));
        txtDescription.Text = item.Description ?? string.Empty;

        btnAddBond.Text = "حفظ التعديل";
        btnAddBond.Enabled = true;
        btnCancelEdit.Visible = true;
    }

    private void editToolStripMenuItem_Click(object? sender, EventArgs e) => StartEdit();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<FeeBondDto>(dgvBonds) is not { } item) return;
        if (!Msg.Confirm($"هل أنت متأكد من حذف السند رقم [{item.BondNumber}]؟", "تأكيد الحذف")) return;

        try
        {
            await AppServices.FeeBonds.DeleteAsync(item.FeeBondId);
            ResetEditor();
            await LoadBondsAsync();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }
    }

    private void dgvBonds_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvBonds, e);

    private void dgvBonds_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) StartEdit();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
