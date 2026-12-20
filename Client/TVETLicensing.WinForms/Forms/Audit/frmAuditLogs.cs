namespace TVETLicensing.WinForms.Forms.Audit;

/// <summary>Administrator screen showing the latest audit entries written by the API.</summary>
public partial class frmAuditLogs : ThemedForm
{
    private static readonly int[] Counts = [50, 100, 200, 500];

    private List<AuditLogDto> _all = [];

    public frmAuditLogs()
    {
        InitializeComponent();
    }

    private void frmAuditLogs_Load(object? sender, EventArgs e)
    {
        // Selecting an item raises SelectedIndexChanged, which loads the list.
        cbFilterBy.SelectedIndex = 1;
    }

    private async Task LoadAsync()
    {
        try
        {
            _all = await AppServices.AuditLogs.GetLatestAsync(Counts[Math.Max(0, cbFilterBy.SelectedIndex)]);
            ApplyFilter();
        }
        catch (Exception ex)
        {
            Msg.Warn($"تعذر تحميل سجل التدقيق (يتطلب صلاحية Admin): {ex.Message}");
            Close();
        }
    }

    private void ApplyFilter()
    {
        var q = txtFilterValue.Text.Trim();
        IEnumerable<AuditLogDto> filtered = _all;

        if (!string.IsNullOrEmpty(q))
        {
            filtered = _all.Where(x =>
                x.Action.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                x.EntityName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                x.Outcome.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                (x.Details ?? string.Empty).Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        var list = filtered.ToList();
        dgvAuditLogs.DataSource = list;
        lblRecords.Text = $"عدد السجلات: {list.Count}";
    }

    private async void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cbFilterBy.SelectedIndex >= 0) await LoadAsync();
    }

    private void txtFilterValue_TextChanged(object? sender, EventArgs e) => ApplyFilter();

    private async void btnRefresh_Click(object? sender, EventArgs e) => await LoadAsync();

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
