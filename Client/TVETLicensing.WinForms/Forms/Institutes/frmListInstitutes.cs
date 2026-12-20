using TVETLicensing.WinForms.Forms.Institutes;

namespace TVETLicensing.WinForms.Forms.Institutes;

public partial class frmListInstitutes : ThemedForm
{
    private List<InstituteDto> _all = [];

    public frmListInstitutes()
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
        cmsInstitutes.Enabled = session.CanWrite;
    }

    private async void frmListInstitutes_Load(object? sender, EventArgs e)
    {
        cbFilterBy.SelectedIndex = 0;
        await RefreshListAsync();
    }

    private async Task RefreshListAsync()
    {
        try
        {
            _all = await AppServices.Institutes.GetAllAsync();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تحميل المعاهد: {ex.Message}");
        }
    }

    private void ApplyFilter()
    {
        var q = txtFilterValue.Text.Trim();
        IEnumerable<InstituteDto> filtered = _all;

        if (!string.IsNullOrEmpty(q) && cbFilterBy.SelectedIndex > 0)
        {
            filtered = cbFilterBy.SelectedIndex switch
            {
                1 => _all.Where(x => x.InstituteId.ToString().Contains(q)),
                2 => _all.Where(x => x.LicenseNumber.Contains(q, StringComparison.OrdinalIgnoreCase)),
                3 => _all.Where(x => x.Name.Contains(q, StringComparison.OrdinalIgnoreCase)),
                _ => _all
            };
        }

        var list = filtered.ToList();
        dgvInstitutes.DataSource = list;
        lblRecords.Text = $"عدد المعاهد: {list.Count}";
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
        using var frm = new frmAddUpdateInstitute();
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async Task EditSelectedAsync()
    {
        if (!AppServices.Session.CanWrite) return;
        if (GridUtil.Selected<InstituteDto>(dgvInstitutes) is not { } item) return;

        using var frm = new frmAddUpdateInstitute(item.InstituteId);
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async void editToolStripMenuItem_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void deleteToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<InstituteDto>(dgvInstitutes) is not { } item) return;
        if (!Msg.Confirm($"هل أنت متأكد من حذف المعهد [{item.Name}]؟", "تأكيد الحذف")) return;

        try
        {
            if (await AppServices.Institutes.DeleteAsync(item.InstituteId))
                Msg.Info("تم حذف المعهد بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر الحذف: {ex.Message}");
        }

        await RefreshListAsync();
    }

    private void dgvInstitutes_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvInstitutes, e);

    private async void dgvInstitutes_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditSelectedAsync();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
