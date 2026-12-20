#nullable enable
namespace TVETLicensing.WinForms.Forms;

partial class frmMainScreen
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private TableLayoutPanel tlpTitles = null!;
    private Label lblSystemTitle = null!;
    private Label lblSystemSubtitle = null!;
    private PictureBox pbLogo = null!;
    private MenuStrip msMainMenu = null!;
    private ToolStripMenuItem mnuInstitutes = null!;
    private ToolStripMenuItem mnuTrainers = null!;
    private ToolStripMenuItem mnuPrograms = null!;
    private ToolStripMenuItem mnuInstPrograms = null!;
    private ToolStripMenuItem mnuTrainees = null!;
    private ToolStripMenuItem mnuEnrollments = null!;
    private ToolStripMenuItem mnuCertificates = null!;
    private ToolStripMenuItem mnuFeeBonds = null!;
    private ToolStripMenuItem mnuInquiries = null!;
    private ToolStripMenuItem mnuUsers = null!;
    private ToolStripMenuItem mnuAuditLogs = null!;
    private ToolStripMenuItem mnuSignOut = null!;
    private Panel pnlMain = null!;
    private PictureBox pbBanner = null!;
    private Panel pnlFooter = null!;
    private Label lblLoggedInUser = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tlpMain = new TableLayoutPanel();
        pnlHeader = new Panel();
        tlpHeader = new TableLayoutPanel();
        tlpTitles = new TableLayoutPanel();
        lblSystemTitle = new Label();
        lblSystemSubtitle = new Label();
        pbLogo = new PictureBox();
        msMainMenu = new MenuStrip();
        mnuInstitutes = new ToolStripMenuItem();
        mnuTrainers = new ToolStripMenuItem();
        mnuPrograms = new ToolStripMenuItem();
        mnuInstPrograms = new ToolStripMenuItem();
        mnuTrainees = new ToolStripMenuItem();
        mnuEnrollments = new ToolStripMenuItem();
        mnuCertificates = new ToolStripMenuItem();
        mnuFeeBonds = new ToolStripMenuItem();
        mnuInquiries = new ToolStripMenuItem();
        mnuUsers = new ToolStripMenuItem();
        mnuAuditLogs = new ToolStripMenuItem();
        mnuSignOut = new ToolStripMenuItem();
        pnlMain = new Panel();
        pbBanner = new PictureBox();
        pnlFooter = new Panel();
        lblLoggedInUser = new Label();
        ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbBanner).BeginInit();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        tlpTitles.SuspendLayout();
        msMainMenu.SuspendLayout();
        pnlMain.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 4;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Margin = new Padding(0, 0, 0, 0);
        tlpMain.TabIndex = 0;
        tlpMain.Controls.Add(pnlHeader, 0, 0);
        tlpMain.Controls.Add(msMainMenu, 0, 1);
        tlpMain.Controls.Add(pnlMain, 0, 2);
        tlpMain.Controls.Add(pnlFooter, 0, 3);
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(23, 63, 115);
        pnlHeader.Dock = DockStyle.Fill;
        pnlHeader.Margin = new Padding(0, 0, 0, 0);
        pnlHeader.Padding = new Padding(25, 8, 25, 8);
        pnlHeader.TabIndex = 0;
        pnlHeader.Controls.Add(tlpHeader);
        // 
        // tlpHeader
        // 
        tlpHeader.ColumnCount = 2;
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        tlpHeader.RowCount = 1;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.TabIndex = 0;
        tlpHeader.Controls.Add(tlpTitles, 0, 0);
        tlpHeader.Controls.Add(pbLogo, 1, 0);
        // 
        // tlpTitles
        // 
        tlpTitles.ColumnCount = 1;
        tlpTitles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpTitles.RowCount = 2;
        tlpTitles.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        tlpTitles.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        tlpTitles.Dock = DockStyle.Fill;
        tlpTitles.TabIndex = 0;
        tlpTitles.Controls.Add(lblSystemTitle, 0, 0);
        tlpTitles.Controls.Add(lblSystemSubtitle, 0, 1);
        // 
        // lblSystemTitle
        // 
        lblSystemTitle.AutoSize = false;
        lblSystemTitle.Dock = DockStyle.Fill;
        lblSystemTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblSystemTitle.ForeColor = Color.White;
        lblSystemTitle.Text = "نظام التعليم الفني والتدريب المهني";
        lblSystemTitle.TextAlign = ContentAlignment.BottomLeft;
        lblSystemTitle.TabIndex = 0;
        // 
        // lblSystemSubtitle
        // 
        lblSystemSubtitle.AutoSize = false;
        lblSystemSubtitle.Dock = DockStyle.Fill;
        lblSystemSubtitle.Font = new Font("Segoe UI", 10F);
        lblSystemSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSystemSubtitle.Text = "إدارة المعاهد والتراخيص والبرامج والشهادات";
        lblSystemSubtitle.TextAlign = ContentAlignment.TopLeft;
        lblSystemSubtitle.TabIndex = 1;
        // 
        // pbLogo
        // 
        pbLogo.BackColor = Color.Transparent;
        pbLogo.Dock = DockStyle.Fill;
        pbLogo.Image = Properties.Resources.banner;
        pbLogo.Margin = new Padding(8, 8, 8, 8);
        pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
        pbLogo.TabStop = false;
        pbLogo.TabIndex = 1;
        // 
        // msMainMenu
        // 
        msMainMenu.AutoSize = false;
        msMainMenu.BackColor = Color.FromArgb(248, 250, 252);
        msMainMenu.CanOverflow = true;
        msMainMenu.Dock = DockStyle.Fill;
        msMainMenu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        msMainMenu.ForeColor = Color.FromArgb(51, 65, 85);
        msMainMenu.ImageScalingSize = new Size(24, 24);
        msMainMenu.Margin = new Padding(0, 0, 0, 0);
        msMainMenu.Padding = new Padding(12, 6, 12, 6);
        msMainMenu.RenderMode = ToolStripRenderMode.System;
        msMainMenu.RightToLeft = RightToLeft.Yes;
        msMainMenu.TabIndex = 1;
        msMainMenu.Items.AddRange(new ToolStripItem[] { mnuInstitutes, mnuTrainers, mnuPrograms, mnuInstPrograms, mnuTrainees, mnuEnrollments, mnuCertificates, mnuFeeBonds, mnuInquiries, mnuUsers, mnuAuditLogs, mnuSignOut });
        // 
        // mnuInstitutes
        // 
        mnuInstitutes.Image = Properties.Resources.institutes;
        mnuInstitutes.Margin = new Padding(3, 2, 3, 2);
        mnuInstitutes.Padding = new Padding(8, 6, 8, 6);
        mnuInstitutes.Text = "المعاهد التدريبية";
        mnuInstitutes.Click += institutesToolStripMenuItem_Click;
        // 
        // mnuTrainers
        // 
        mnuTrainers.Image = Properties.Resources.trainers;
        mnuTrainers.Margin = new Padding(3, 2, 3, 2);
        mnuTrainers.Padding = new Padding(8, 6, 8, 6);
        mnuTrainers.Text = "المدربين";
        mnuTrainers.Click += trainersToolStripMenuItem_Click;
        // 
        // mnuPrograms
        // 
        mnuPrograms.Image = Properties.Resources.programs;
        mnuPrograms.Margin = new Padding(3, 2, 3, 2);
        mnuPrograms.Padding = new Padding(8, 6, 8, 6);
        mnuPrograms.Text = "البرامج والدبلومات";
        mnuPrograms.Click += programsToolStripMenuItem_Click;
        // 
        // mnuInstPrograms
        // 
        mnuInstPrograms.Image = Properties.Resources.licenses1;
        mnuInstPrograms.Margin = new Padding(3, 2, 3, 2);
        mnuInstPrograms.Padding = new Padding(8, 6, 8, 6);
        mnuInstPrograms.Text = "تراخيص البرامج";
        mnuInstPrograms.Click += instituteProgramsToolStripMenuItem_Click;
        // 
        // mnuTrainees
        // 
        mnuTrainees.Image = Properties.Resources.trainees;
        mnuTrainees.Margin = new Padding(3, 2, 3, 2);
        mnuTrainees.Padding = new Padding(8, 6, 8, 6);
        mnuTrainees.Text = "المتدربين";
        mnuTrainees.Click += traineesToolStripMenuItem_Click;
        // 
        // mnuEnrollments
        // 
        mnuEnrollments.Image = Properties.Resources.enrollments;
        mnuEnrollments.Margin = new Padding(3, 2, 3, 2);
        mnuEnrollments.Padding = new Padding(8, 6, 8, 6);
        mnuEnrollments.Text = "التسجيل في البرامج";
        mnuEnrollments.Click += enrollmentsToolStripMenuItem_Click;
        // 
        // mnuCertificates
        // 
        mnuCertificates.Image = Properties.Resources.certificates;
        mnuCertificates.Margin = new Padding(3, 2, 3, 2);
        mnuCertificates.Padding = new Padding(8, 6, 8, 6);
        mnuCertificates.Text = "إصدار الشهادات";
        mnuCertificates.Click += certificatesToolStripMenuItem_Click;
        // 
        // mnuFeeBonds
        // 
        mnuFeeBonds.Image = Properties.Resources.feebonds;
        mnuFeeBonds.Margin = new Padding(3, 2, 3, 2);
        mnuFeeBonds.Padding = new Padding(8, 6, 8, 6);
        mnuFeeBonds.Text = "سجل التحصيل";
        mnuFeeBonds.Click += feeBondsToolStripMenuItem_Click;
        // 
        // mnuInquiries
        // 
        mnuInquiries.Image = Properties.Resources.reports;
        mnuInquiries.Margin = new Padding(3, 2, 3, 2);
        mnuInquiries.Padding = new Padding(8, 6, 8, 6);
        mnuInquiries.Text = "الاستعلامات والتقارير";
        mnuInquiries.Click += inquiriesToolStripMenuItem_Click;
        // 
        // mnuUsers
        // 
        mnuUsers.Image = Properties.Resources.users;
        mnuUsers.Margin = new Padding(3, 2, 3, 2);
        mnuUsers.Padding = new Padding(8, 6, 8, 6);
        mnuUsers.Text = "المستخدمين";
        mnuUsers.Click += usersToolStripMenuItem_Click;
        // 
        // mnuAuditLogs
        // 
        mnuAuditLogs.Image = Properties.Resources.reports;
        mnuAuditLogs.Margin = new Padding(3, 2, 3, 2);
        mnuAuditLogs.Padding = new Padding(8, 6, 8, 6);
        mnuAuditLogs.Text = "سجل التدقيق";
        mnuAuditLogs.Click += auditLogsToolStripMenuItem_Click;
        // 
        // mnuSignOut
        // 
        mnuSignOut.Image = Properties.Resources.logout;
        mnuSignOut.Margin = new Padding(3, 2, 3, 2);
        mnuSignOut.Padding = new Padding(8, 6, 8, 6);
        mnuSignOut.Text = "تسجيل الخروج";
        mnuSignOut.ForeColor = Color.FromArgb(185, 28, 28);
        mnuSignOut.Click += signOutToolStripMenuItem_Click;
        // 
        // pnlMain
        // 
        pnlMain.BackColor = Color.FromArgb(248, 250, 252);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Margin = new Padding(0, 0, 0, 0);
        pnlMain.Padding = new Padding(30, 30, 30, 30);
        pnlMain.TabIndex = 2;
        pnlMain.Controls.Add(pbBanner);
        // 
        // pbBanner
        // 
        pbBanner.BackColor = Color.FromArgb(248, 250, 252);
        pbBanner.Dock = DockStyle.Fill;
        pbBanner.Image = Properties.Resources.banner;
        pbBanner.SizeMode = PictureBoxSizeMode.Zoom;
        pbBanner.TabStop = false;
        pbBanner.TabIndex = 0;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(241, 245, 249);
        pnlFooter.Dock = DockStyle.Fill;
        pnlFooter.Margin = new Padding(0, 0, 0, 0);
        pnlFooter.Padding = new Padding(25, 0, 25, 0);
        pnlFooter.TabIndex = 3;
        pnlFooter.Controls.Add(lblLoggedInUser);
        // 
        // lblLoggedInUser
        // 
        lblLoggedInUser.AutoSize = false;
        lblLoggedInUser.Dock = DockStyle.Fill;
        lblLoggedInUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLoggedInUser.ForeColor = Color.FromArgb(51, 65, 85);
        lblLoggedInUser.Text = "المستخدم: ---";
        lblLoggedInUser.TextAlign = ContentAlignment.MiddleLeft;
        lblLoggedInUser.TabIndex = 0;
        // 
        // frmMainScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1280, 760);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(1000, 640);
        Name = "frmMainScreen";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "نظام التعليم الفني والتدريب المهني - إدارة التراخيص والشهادات";
        MainMenuStrip = msMainMenu;
        WindowState = FormWindowState.Maximized;
        Controls.Add(tlpMain);
        Load += frmMainScreen_Load;
        FormClosing += frmMainScreen_FormClosing;
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        pnlMain.ResumeLayout(false);
        pnlMain.PerformLayout();
        msMainMenu.ResumeLayout(false);
        msMainMenu.PerformLayout();
        tlpTitles.ResumeLayout(false);
        tlpTitles.PerformLayout();
        tlpHeader.ResumeLayout(false);
        tlpHeader.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbBanner).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
