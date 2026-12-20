namespace TVETLicensing.WinForms.Forms.Users;

/// <summary>Administrator screen: list accounts, change roles and activate or deactivate them.</summary>
public partial class frmListUsers : ThemedForm
{
    private List<UserDto> _all = [];

    public frmListUsers()
    {
        InitializeComponent();
        btnAddNew.Visible = AppServices.Session.IsAdmin;
    }

    private async void frmListUsers_Load(object? sender, EventArgs e)
    {
        cbFilterBy.SelectedIndex = 0;
        await RefreshListAsync();
    }

    private async Task RefreshListAsync()
    {
        try
        {
            _all = await AppServices.Users.GetAllAsync();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            Msg.Warn($"تعذر تحميل المستخدمين (تأكد أنك بصلاحية Admin): {ex.Message}");
            Close();
        }
    }

    private void ApplyFilter()
    {
        var q = txtFilterValue.Text.Trim();
        IEnumerable<UserDto> filtered = _all;

        if (!string.IsNullOrEmpty(q) && cbFilterBy.SelectedIndex > 0)
        {
            filtered = cbFilterBy.SelectedIndex switch
            {
                1 => _all.Where(x => x.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)),
                2 => _all.Where(x => x.Username.Contains(q, StringComparison.OrdinalIgnoreCase)),
                3 => _all.Where(x => x.Role.Contains(q, StringComparison.OrdinalIgnoreCase)),
                _ => _all
            };
        }

        var list = filtered.ToList();
        dgvUsers.DataSource = list;
        lblRecords.Text = $"عدد المستخدمين: {list.Count}";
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
        using var frm = new frmAddUpdateUser();
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async Task EditSelectedAsync()
    {
        if (GridUtil.Selected<UserDto>(dgvUsers) is not { } user) return;
        using var frm = new frmAddUpdateUser(user.UserId);
        frm.ShowDialog(this);
        await RefreshListAsync();
    }

    private async void editToolStripMenuItem_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void toggleActiveToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (GridUtil.Selected<UserDto>(dgvUsers) is not { } user) return;
        await RunActionAsync(() => AppServices.Users.ToggleActiveAsync(user.UserId));
    }

    private async void setAdminToolStripMenuItem_Click(object? sender, EventArgs e) => await ChangeRoleAsync("Admin");
    private async void setStaffToolStripMenuItem_Click(object? sender, EventArgs e) => await ChangeRoleAsync("Staff");
    private async void setViewerToolStripMenuItem_Click(object? sender, EventArgs e) => await ChangeRoleAsync("Viewer");

    private async Task ChangeRoleAsync(string role)
    {
        if (GridUtil.Selected<UserDto>(dgvUsers) is not { } user) return;
        await RunActionAsync(() => AppServices.Users.UpdateRoleAsync(user.UserId, role));
    }

    /// <summary>Runs a change, shows any server error (for example the last-admin guard), then refreshes the list.</summary>
    private async Task RunActionAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تنفيذ العملية: {ex.Message}");
        }

        await RefreshListAsync();
    }

    private void dgvUsers_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e) =>
        GridUtil.SelectRowOnRightClick(dgvUsers, e);

    private async void dgvUsers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditSelectedAsync();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
