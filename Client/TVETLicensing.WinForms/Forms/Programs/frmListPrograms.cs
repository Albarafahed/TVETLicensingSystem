using TVETLicensing.WinForms.Forms.Programs;

namespace TVETLicensing.WinForms.Forms.Programs;

public partial class frmListPrograms : ThemedForm
{
    private List<TrainingProgramDto> _all = [];

    public frmListPrograms()
    {
        InitializeComponent();
        ApplyPermissions();
    }

    /// <summary>The API enforces every permission; this only hides what the signed-in role cannot use.</summary>
    private void ApplyPermissions()
    {
        var session = AppServices.Session;
        btnAddNew.Visible = session.CanWrite;
        editToolStripMenuItem.Visible = session.CanWrite;
        deleteToolStripMenuItem.Visible = session.CanDelete;
        cmsPrograms.Enabled = session.CanWrite;
    }

    private async void frmListPrograms_Load(object? sender, EventArgs e)
    {
        cbFilterBy.SelectedIndex = 0;
        await RefreshListAsync();
    }

    private async Task RefreshListAsync()
    {
        try
        {
            _all = await AppServices.Programs.GetAllAsync();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل البرامج: {ex.Message}");
        }
    }

    private void ApplyFilter()
    {
        var q = txtFilterValue.Text.Trim();
        IEnumerable<TrainingProgramDto> filtered = _all;

        if (!string.IsNullOrEmpty(q) && cbFilterBy.SelectedIndex > 0)
        {
            filtered = cbFilterBy.SelectedIndex switch
            {
                1 => _all.Where(x => x.Name.Contains(q, StringComparison.OrdinalIgnoreCase)),
                2 => _all.Where(x => x.ProgramType.Contains(q, StringComparison.OrdinalIgnoreCase)),
                _ => _all
            };
        }

        var list = filtered.ToList();
        dgvPrograms.DataSource = list;
        lblRecords.Text = $"عدد البرامج: {list.Count}";
    }

    private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
    {
        txtFilterValue.Visible = cbFilterBy.SelectedIndex > 0;
        txtFilterValue.Text = string.Empty;
        if (txtFilterValue.Visible) txtFilterValue.Focus();
        ApplyFilter();
    }

    private void txtFilterValue_TextChanged(object? sender, EventArgs e) => ApplyFilter();

    private async void btnAddNew_Click(object? sender, EventArgs e)
    {
        using var frm = new frmAddUpdateProgram();
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async Task EditSelectedAsync()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<TrainingProgramDto>(dgvPrograms) is not { } item) return;

        using var frm = new frmAddUpdateProgram(item.ProgramId);
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async void editToolStripMenuItem_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<TrainingProgramDto>(dgvPrograms) is not { } item) return;
        if (!Msg.Confirm($"هل أنت متأكد من حذف البرنامج [{item.Name}]؟", "تأكيد الحذف")) return;

        try
        {
            if (await AppServices.Programs.DeleteAsync(item.ProgramId))
                Msg.Info("تم حذف البرنامج بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }

        await RefreshListAsync();
    }

    private void dgvPrograms_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvPrograms, e);

    private async void dgvPrograms_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditSelectedAsync();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
