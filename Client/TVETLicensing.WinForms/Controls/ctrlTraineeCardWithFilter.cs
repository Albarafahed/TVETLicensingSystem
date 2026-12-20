using System.ComponentModel;
using TVETLicensing.WinForms.Forms.Trainees;

namespace TVETLicensing.WinForms.Controls;

/// <summary>Trainee card with a search box (by national number or id) and a "new" button.</summary>
public partial class ctrlTraineeCardWithFilter : UserControl
{
    /// <summary>Raised after a search with the trainee id, or -1 when nothing was found.</summary>
    public event Action<int>? OnTraineeSelected;

    public ctrlTraineeCardWithFilter()
    {
        InitializeComponent();
        cbFilterBy.SelectedIndex = 0;
        btnAddNew.Visible = AppServices.Session.CanWrite;
    }

    public int TraineeId => ctrlTraineeCard1.TraineeId;
    public TraineeDto? SelectedTraineeInfo => ctrlTraineeCard1.SelectedTraineeInfo;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool FilterEnabled
    {
        get => pnlFilters.Enabled;
        set => pnlFilters.Enabled = value;
    }

    public async Task LoadTraineeInfoAsync(int traineeId)
    {
        cbFilterBy.SelectedIndex = 1;
        txtFilterValue.Text = traineeId.ToString();
        await ctrlTraineeCard1.LoadTraineeInfoAsync(traineeId);

        if (pnlFilters.Enabled)
            OnTraineeSelected?.Invoke(ctrlTraineeCard1.TraineeId);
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

        if (cbFilterBy.SelectedIndex == 0)
        {
            await ctrlTraineeCard1.LoadTraineeInfoAsync(text);
        }
        else
        {
            if (!int.TryParse(text, out var id) || id <= 0)
            {
                Msg.Warn("أدخل رقم متدرب صحيح.");
                txtFilterValue.Focus();
                return;
            }

            await ctrlTraineeCard1.LoadTraineeInfoAsync(id);
        }

        if (pnlFilters.Enabled)
            OnTraineeSelected?.Invoke(ctrlTraineeCard1.TraineeId);
    }

    private void txtFilterValue_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (cbFilterBy.SelectedIndex == 1)
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        if (e.KeyChar == (char)Keys.Enter)
        {
            e.Handled = true;
            btnFind.PerformClick();
        }
    }

    private void btnAddNew_Click(object? sender, EventArgs e)
    {
        using var frm = new frmAddUpdateTrainee();
        frm.DataBack += async (_, newId) => await LoadTraineeInfoAsync(newId);
        frm.ShowDialog(FindForm());
    }
}
