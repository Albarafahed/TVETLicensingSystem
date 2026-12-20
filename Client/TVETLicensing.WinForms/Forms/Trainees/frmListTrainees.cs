using TVETLicensing.WinForms.Forms.Trainees;

namespace TVETLicensing.WinForms.Forms.Trainees;

public partial class frmListTrainees : ThemedForm
{
    private List<TraineeDto> _all = [];

    public frmListTrainees()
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
        cmsTrainees.Enabled = session.CanWrite;
    }

    private async void frmListTrainees_Load(object? sender, EventArgs e)
    {
        cbFilterBy.SelectedIndex = 0;
        await RefreshListAsync();
    }

    private async Task RefreshListAsync()
    {
        try
        {
            _all = await AppServices.Trainees.GetAllAsync();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل المتدربين: {ex.Message}");
        }
    }

    private void ApplyFilter()
    {
        var q = txtFilterValue.Text.Trim();
        IEnumerable<TraineeDto> filtered = _all;

        if (!string.IsNullOrEmpty(q) && cbFilterBy.SelectedIndex > 0)
        {
            filtered = cbFilterBy.SelectedIndex switch
            {
                1 => _all.Where(x => x.TraineeId.ToString().Contains(q)),
                2 => _all.Where(x => (x.NationalNo ?? string.Empty).Contains(q, StringComparison.OrdinalIgnoreCase)),
                3 => _all.Where(x => x.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)),
                _ => _all
            };
        }

        var list = filtered.ToList();
        dgvTrainees.DataSource = list;
        lblRecords.Text = $"عدد المتدربين: {list.Count}";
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
        using var frm = new frmAddUpdateTrainee();
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async Task EditSelectedAsync()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<TraineeDto>(dgvTrainees) is not { } item) return;

        using var frm = new frmAddUpdateTrainee(item.TraineeId);
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async void editToolStripMenuItem_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<TraineeDto>(dgvTrainees) is not { } item) return;
        if (!Msg.Confirm($"هل أنت متأكد من حذف المتدرب [{item.FullName}]؟", "تأكيد الحذف")) return;

        try
        {
            if (await AppServices.Trainees.DeleteAsync(item.TraineeId))
                Msg.Info("تم حذف المتدرب بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }

        await RefreshListAsync();
    }

    private void dgvTrainees_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvTrainees, e);

    private async void dgvTrainees_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditSelectedAsync();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
