using TVETLicensing.WinForms.Forms.Trainees;

namespace TVETLicensing.WinForms.Controls;

/// <summary>Read-only summary of one trainee with a link to edit them.</summary>
public partial class ctrlTraineeCard : UserControl
{
    private TraineeDto? _trainee;
    private int _traineeId = -1;

    public int TraineeId => _traineeId;
    public TraineeDto? SelectedTraineeInfo => _trainee;

    public ctrlTraineeCard()
    {
        InitializeComponent();
        ResetInfo();
    }

    public async Task LoadTraineeInfoAsync(int traineeId)
    {
        try
        {
            _trainee = await AppServices.Trainees.GetByIdAsync(traineeId);
        }
        catch (Exception ex)
        {
            ResetInfo();
            Msg.Error($"تعذر تحميل بيانات المتدرب: {ex.Message}");
            return;
        }

        if (_trainee is null)
        {
            ResetInfo();
            Msg.Error($"لا يوجد متدرب برقم: {traineeId}");
            return;
        }

        FillInfo();
    }

    public async Task LoadTraineeInfoAsync(string nationalNo)
    {
        try
        {
            _trainee = await AppServices.Trainees.GetByNationalNoAsync(nationalNo);
        }
        catch (Exception ex)
        {
            ResetInfo();
            Msg.Error($"تعذر تحميل بيانات المتدرب: {ex.Message}");
            return;
        }

        if (_trainee is null)
        {
            ResetInfo();
            Msg.Error($"لا يوجد متدرب بالرقم الوطني: {nationalNo}");
            return;
        }

        FillInfo();
    }

    private void FillInfo()
    {
        if (_trainee is null) return;

        _traineeId = _trainee.TraineeId;
        llEditTrainee.Enabled = true;
        llEditTrainee.Visible = AppServices.Session.CanWrite;

        lblTraineeId.Text = _trainee.TraineeId.ToString();
        lblNationalNo.Text = Fmt.Text(_trainee.NationalNo);
        lblFullName.Text = _trainee.FullName;
        lblPhone.Text = Fmt.Text(_trainee.Phone);
        lblAddress.Text = Fmt.Text(_trainee.Address);
    }

    public void ResetInfo()
    {
        _trainee = null;
        _traineeId = -1;
        llEditTrainee.Enabled = false;

        lblTraineeId.Text = "[????]";
        lblNationalNo.Text = "[????]";
        lblFullName.Text = "[????]";
        lblPhone.Text = "[????]";
        lblAddress.Text = "[????]";
    }

    private async void llEditTrainee_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (_traineeId <= 0) return;

        using var frm = new frmAddUpdateTrainee(_traineeId);
        frm.ShowDialog(FindForm());
        await LoadTraineeInfoAsync(_traineeId);
    }
}
