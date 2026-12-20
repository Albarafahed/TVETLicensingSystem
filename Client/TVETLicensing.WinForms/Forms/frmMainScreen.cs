using TVETLicensing.WinForms.Forms.Audit;
using TVETLicensing.WinForms.Forms.Certificates;
using TVETLicensing.WinForms.Forms.Enrollments;
using TVETLicensing.WinForms.Forms.FeeBonds;
using TVETLicensing.WinForms.Forms.Inquiries;
using TVETLicensing.WinForms.Forms.Institutes;
using TVETLicensing.WinForms.Forms.Programs;
using TVETLicensing.WinForms.Forms.Trainees;
using TVETLicensing.WinForms.Forms.Trainers;
using TVETLicensing.WinForms.Forms.Users;

namespace TVETLicensing.WinForms.Forms;

public partial class frmMainScreen : ThemedForm
{
    private readonly frmLogin _loginForm;
    private bool _signingOut;

    public frmMainScreen(frmLogin loginForm)
    {
        InitializeComponent();
        _loginForm = loginForm;
    }

    private void frmMainScreen_Load(object? sender, EventArgs e)
    {
        var session = AppServices.Session;
        var user = session.CurrentUser;
        lblLoggedInUser.Text = user is null ? "ضيف" : $"المستخدم: {user.FullName} ({user.Role})";

        // Only a convenience: the API enforces every permission.
        // Viewers can open every screen, but the screens hide their write actions.
        mnuAuditLogs.Visible = session.IsAdmin;
        mnuUsers.Text = session.IsAdmin ? "المستخدمين" : "حسابي";
    }

    private void frmMainScreen_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_signingOut) return;

        // Closing the window without signing out still revokes this session's refresh token.
        // Run on the thread pool so the UI thread cannot deadlock. A bounded wait keeps shutdown responsive.
        try
        {
            Task.Run(() => AppServices.Auth.LogoutAsync()).Wait(TimeSpan.FromSeconds(3));
        }
        catch (Exception)
        {
            // Best effort: the refresh token expires on its own.
        }
    }

    private void institutesToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmListInstitutes();
        frm.ShowDialog(this);
    }

    private void trainersToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmListTrainers();
        frm.ShowDialog(this);
    }

    private void programsToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmListPrograms();
        frm.ShowDialog(this);
    }

    private void instituteProgramsToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmInstitutePrograms();
        frm.ShowDialog(this);
    }

    private void traineesToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmListTrainees();
        frm.ShowDialog(this);
    }

    private void enrollmentsToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmManageEnrollments();
        frm.ShowDialog(this);
    }

    private void certificatesToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmIssueCertificate();
        frm.ShowDialog(this);
    }

    private void feeBondsToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmManageFeeBonds();
        frm.ShowDialog(this);
    }

    private void inquiriesToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmInquiriesAndReports();
        frm.ShowDialog(this);
    }

    private void usersToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        var session = AppServices.Session;

        // Non-admin users can only edit their own account.
        if (!session.IsAdmin && session.CurrentUser is { } user)
        {
            using var selfFrm = new frmAddUpdateUser(user.UserId);
            selfFrm.ShowDialog(this);
            return;
        }

        using var frm = new frmListUsers();
        frm.ShowDialog(this);
    }

    private void auditLogsToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var frm = new frmAuditLogs();
        frm.ShowDialog(this);
    }

    private async void signOutToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        _signingOut = true;
        try
        {
            await AppServices.Auth.LogoutAsync();
        }
        catch (Exception ex)
        {
            // The local sign-out still happens even if the server cannot be reached.
            AppServices.Session.Clear();
            Msg.Warn($"تعذر إبلاغ الخادم بتسجيل الخروج: {ex.Message}");
        }

        _loginForm.Show();
        Close();
    }
}
