using System.ComponentModel;
using TVETLicensing.WinForms.Forms.Institutes;

namespace TVETLicensing.WinForms.Controls;

/// <summary>Institute card with a search box (by id or license number) and a "new" button.</summary>
public partial class ctrlInstituteCardWithFilter : UserControl
{
    /// <summary>Raised after a search with the institute id, or -1 when nothing was found.</summary>
    public event Action<int>? OnInstituteSelected;

    public ctrlInstituteCardWithFilter()
    {
        InitializeComponent();
        cbFilterBy.SelectedIndex = 0;
        btnAddNew.Visible = AppServices.Session.CanWrite;
    }

    public int InstituteId => ctrlInstituteCard1.InstituteId;
    public InstituteDto? SelectedInstituteInfo => ctrlInstituteCard1.SelectedInstituteInfo;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool FilterEnabled
    {
        get => pnlFilters.Enabled;
        set => pnlFilters.Enabled = value;
    }

    public async Task LoadInstituteInfoAsync(int instituteId)
    {
        cbFilterBy.SelectedIndex = 0;
        txtFilterValue.Text = instituteId.ToString();
        await ctrlInstituteCard1.LoadInstituteInfoAsync(instituteId);

        if (pnlFilters.Enabled)
            OnInstituteSelected?.Invoke(ctrlInstituteCard1.InstituteId);
    }

    private async void btnFind_Click(object? sender, EventArgs e)
    {
        var text = txtFilterValue.Text.Trim();
        if (string.IsNullOrEmpty(text))
        {
            Msg.Warn("أدخل قيمة البحث.");
            txtFilterValue.Focus();
            return;
        }

        int id;
        if (cbFilterBy.SelectedIndex == 0)
        {
            if (!int.TryParse(text, out id) || id <= 0)
            {
                Msg.Warn("أدخل رقم معهد صحيح.");
                txtFilterValue.Focus();
                return;
            }
        }
        else
        {
            try
            {
                var all = await AppServices.Institutes.GetAllAsync();
                var found = all.FirstOrDefault(x => string.Equals(x.LicenseNumber, text, StringComparison.OrdinalIgnoreCase));
                if (found is null)
                {
                    ctrlInstituteCard1.ResetInstituteInfo();
                    Msg.Error($"لا يوجد معهد برقم الترخيص: {text}");
                    if (pnlFilters.Enabled) OnInstituteSelected?.Invoke(-1);
                    return;
                }

                id = found.InstituteId;
            }
            catch (Exception ex)
            {
                Msg.Error($"تعذر البحث: {ex.Message}");
                return;
            }
        }

        await ctrlInstituteCard1.LoadInstituteInfoAsync(id);

        if (pnlFilters.Enabled)
            OnInstituteSelected?.Invoke(ctrlInstituteCard1.InstituteId);
    }

    private void txtFilterValue_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (cbFilterBy.SelectedIndex == 0)
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        if (e.KeyChar == (char)Keys.Enter)
        {
            e.Handled = true;
            btnFind.PerformClick();
        }
    }

    private void btnAddNew_Click(object? sender, EventArgs e)
    {
        using var frm = new frmAddUpdateInstitute();
        frm.DataBack += async (_, newId) => await LoadInstituteInfoAsync(newId);
        frm.ShowDialog(FindForm());
    }
}
