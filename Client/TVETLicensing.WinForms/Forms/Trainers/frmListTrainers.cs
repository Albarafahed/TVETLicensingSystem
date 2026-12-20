using TVETLicensing.WinForms.Forms.Trainers;

namespace TVETLicensing.WinForms.Forms.Trainers;

public partial class frmListTrainers : ThemedForm
{
    private List<TrainerDto> _all = [];

    public frmListTrainers()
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
        cmsTrainers.Enabled = session.CanWrite;
    }

    private async void frmListTrainers_Load(object? sender, EventArgs e)
    {
        cbFilterBy.SelectedIndex = 0;
        await RefreshListAsync();
    }

    private async Task RefreshListAsync()
    {
        try
        {
            _all = await AppServices.Trainers.GetAllAsync();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل المدربين: {ex.Message}");
        }
    }

    private void ApplyFilter()
    {
        var q = txtFilterValue.Text.Trim();
        IEnumerable<TrainerDto> filtered = _all;

        if (!string.IsNullOrEmpty(q) && cbFilterBy.SelectedIndex > 0)
        {
            filtered = cbFilterBy.SelectedIndex switch
            {
                1 => _all.Where(x => x.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)),
                2 => _all.Where(x => x.InstituteName.Contains(q, StringComparison.OrdinalIgnoreCase)),
                3 => _all.Where(x => x.Qualification.Contains(q, StringComparison.OrdinalIgnoreCase)),
                _ => _all
            };
        }

        var list = filtered.ToList();
        dgvTrainers.DataSource = list;
        lblRecords.Text = $"عدد المدربين: {list.Count}";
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
        using var frm = new frmAddUpdateTrainer();
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async Task EditSelectedAsync()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<TrainerDto>(dgvTrainers) is not { } item) return;

        using var frm = new frmAddUpdateTrainer(item.TrainerId);
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async void editToolStripMenuItem_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<TrainerDto>(dgvTrainers) is not { } item) return;
        if (!Msg.Confirm($"هل أنت متأكد من حذف المدرب [{item.FullName}]؟", "تأكيد الحذف")) return;

        try
        {
            if (await AppServices.Trainers.DeleteAsync(item.TrainerId))
                Msg.Info("تم حذف المدرب بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }

        await RefreshListAsync();
    }

    private void dgvTrainers_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvTrainers, e);

    private async void dgvTrainers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditSelectedAsync();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
