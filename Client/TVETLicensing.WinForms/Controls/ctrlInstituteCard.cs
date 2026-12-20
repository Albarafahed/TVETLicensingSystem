using TVETLicensing.WinForms.Forms.Institutes;

namespace TVETLicensing.WinForms.Controls;

/// <summary>Read-only summary of one institute with a link to edit it.</summary>
public partial class ctrlInstituteCard : UserControl
{
    private InstituteDto? _institute;
    private int _instituteId = -1;

    public int InstituteId => _instituteId;
    public InstituteDto? SelectedInstituteInfo => _institute;

    public ctrlInstituteCard()
    {
        InitializeComponent();
        ResetInstituteInfo();
    }

    public async Task LoadInstituteInfoAsync(int instituteId)
    {
        try
        {
            _institute = await AppServices.Institutes.GetByIdAsync(instituteId);
        }
        catch (Exception ex)
        {
            ResetInstituteInfo();
            Msg.Error($"تعذر تحميل بيانات المعهد: {ex.Message}");
            return;
        }

        if (_institute is null)
        {
            ResetInstituteInfo();
            Msg.Error($"لا يوجد معهد برقم: {instituteId}");
            return;
        }

        FillInfo();
    }

    private void FillInfo()
    {
        if (_institute is null) return;

        _instituteId = _institute.InstituteId;
        llEditInstitute.Enabled = true;
        llEditInstitute.Visible = AppServices.Session.CanWrite;

        lblInstituteId.Text = _institute.InstituteId.ToString();
        lblLicenseNo.Text = _institute.LicenseNumber;
        lblName.Text = _institute.Name;
        lblManager.Text = _institute.ManagerName;
        lblPhone.Text = Fmt.Text(_institute.Phone);
        lblAddress.Text = Fmt.Text(_institute.Address);
        lblIssueDate.Text = Fmt.Date(_institute.LicenseIssueDate);
        lblExpiryDate.Text = Fmt.Date(_institute.LicenseExpiryDate);

        var expired = _institute.LicenseExpiryDate < DateOnly.FromDateTime(DateTime.UtcNow);
        lblStatus.Text = !_institute.IsActive ? "غير نشط" : expired ? "الترخيص منتهي" : "ساري / نشط";
        lblStatus.ForeColor = _institute.IsActive && !expired ? UiTheme.Success : UiTheme.Danger;
    }

    public void ResetInstituteInfo()
    {
        _institute = null;
        _instituteId = -1;
        llEditInstitute.Enabled = false;

        foreach (var label in new[] { lblInstituteId, lblLicenseNo, lblName, lblManager, lblPhone, lblAddress, lblIssueDate, lblExpiryDate, lblStatus })
        {
            label.Text = "[????]";
            label.ForeColor = UiTheme.Ink;
        }
    }

    private async void llEditInstitute_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (_instituteId <= 0) return;

        using var frm = new frmAddUpdateInstitute(_instituteId);
        frm.ShowDialog(FindForm());
        await LoadInstituteInfoAsync(_instituteId);
    }
}
