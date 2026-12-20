#nullable enable
namespace TVETLicensing.WinForms.Controls;

partial class ctrlInstituteCard
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpInfo = null!;
    private Label lblCapInstituteId = null!;
    private Label lblInstituteId = null!;
    private Label lblCapLicenseNo = null!;
    private Label lblLicenseNo = null!;
    private Label lblCapName = null!;
    private Label lblName = null!;
    private Label lblCapManager = null!;
    private Label lblManager = null!;
    private Label lblCapPhone = null!;
    private Label lblPhone = null!;
    private Label lblCapAddress = null!;
    private Label lblAddress = null!;
    private Label lblCapIssueDate = null!;
    private Label lblIssueDate = null!;
    private Label lblCapExpiryDate = null!;
    private Label lblExpiryDate = null!;
    private Label lblCapStatus = null!;
    private Label lblStatus = null!;
    private LinkLabel llEditInstitute = null!;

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
        tlpInfo = new TableLayoutPanel();
        lblCapInstituteId = new Label();
        lblInstituteId = new Label();
        lblCapLicenseNo = new Label();
        lblLicenseNo = new Label();
        lblCapName = new Label();
        lblName = new Label();
        lblCapManager = new Label();
        lblManager = new Label();
        lblCapPhone = new Label();
        lblPhone = new Label();
        lblCapAddress = new Label();
        lblAddress = new Label();
        lblCapIssueDate = new Label();
        lblIssueDate = new Label();
        lblCapExpiryDate = new Label();
        lblExpiryDate = new Label();
        lblCapStatus = new Label();
        lblStatus = new Label();
        llEditInstitute = new LinkLabel();
        tlpInfo.SuspendLayout();
        SuspendLayout();
        // 
        // tlpInfo
        // 
        tlpInfo.ColumnCount = 4;
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        tlpInfo.RowCount = 5;
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.Dock = DockStyle.Fill;
        tlpInfo.Padding = new Padding(8, 6, 8, 6);
        tlpInfo.TabIndex = 0;
        tlpInfo.Controls.Add(lblCapInstituteId, 0, 0);
        tlpInfo.Controls.Add(lblInstituteId, 1, 0);
        tlpInfo.Controls.Add(lblCapLicenseNo, 2, 0);
        tlpInfo.Controls.Add(lblLicenseNo, 3, 0);
        tlpInfo.Controls.Add(lblCapName, 0, 1);
        tlpInfo.Controls.Add(lblName, 1, 1);
        tlpInfo.Controls.Add(lblCapManager, 2, 1);
        tlpInfo.Controls.Add(lblManager, 3, 1);
        tlpInfo.Controls.Add(lblCapPhone, 0, 2);
        tlpInfo.Controls.Add(lblPhone, 1, 2);
        tlpInfo.Controls.Add(lblCapAddress, 2, 2);
        tlpInfo.Controls.Add(lblAddress, 3, 2);
        tlpInfo.Controls.Add(lblCapIssueDate, 0, 3);
        tlpInfo.Controls.Add(lblIssueDate, 1, 3);
        tlpInfo.Controls.Add(lblCapExpiryDate, 2, 3);
        tlpInfo.Controls.Add(lblExpiryDate, 3, 3);
        tlpInfo.Controls.Add(lblCapStatus, 0, 4);
        tlpInfo.Controls.Add(lblStatus, 1, 4);
        tlpInfo.Controls.Add(llEditInstitute, 3, 4);
        // 
        // lblCapInstituteId
        // 
        lblCapInstituteId.AutoSize = false;
        lblCapInstituteId.Dock = DockStyle.Fill;
        lblCapInstituteId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapInstituteId.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapInstituteId.Text = "رقم المعهد";
        lblCapInstituteId.TextAlign = ContentAlignment.MiddleLeft;
        lblCapInstituteId.TabIndex = 0;
        // 
        // lblInstituteId
        // 
        lblInstituteId.AutoSize = false;
        lblInstituteId.Dock = DockStyle.Fill;
        lblInstituteId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblInstituteId.ForeColor = Color.FromArgb(30, 41, 59);
        lblInstituteId.Text = "[????]";
        lblInstituteId.TextAlign = ContentAlignment.MiddleLeft;
        lblInstituteId.TabIndex = 1;
        // 
        // lblCapLicenseNo
        // 
        lblCapLicenseNo.AutoSize = false;
        lblCapLicenseNo.Dock = DockStyle.Fill;
        lblCapLicenseNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapLicenseNo.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapLicenseNo.Text = "رقم الترخيص";
        lblCapLicenseNo.TextAlign = ContentAlignment.MiddleLeft;
        lblCapLicenseNo.TabIndex = 2;
        // 
        // lblLicenseNo
        // 
        lblLicenseNo.AutoSize = false;
        lblLicenseNo.Dock = DockStyle.Fill;
        lblLicenseNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLicenseNo.ForeColor = Color.FromArgb(30, 41, 59);
        lblLicenseNo.Text = "[????]";
        lblLicenseNo.TextAlign = ContentAlignment.MiddleLeft;
        lblLicenseNo.TabIndex = 3;
        // 
        // lblCapName
        // 
        lblCapName.AutoSize = false;
        lblCapName.Dock = DockStyle.Fill;
        lblCapName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapName.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapName.Text = "اسم المعهد";
        lblCapName.TextAlign = ContentAlignment.MiddleLeft;
        lblCapName.TabIndex = 4;
        // 
        // lblName
        // 
        lblName.AutoSize = false;
        lblName.Dock = DockStyle.Fill;
        lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(30, 41, 59);
        lblName.Text = "[????]";
        lblName.TextAlign = ContentAlignment.MiddleLeft;
        lblName.TabIndex = 5;
        // 
        // lblCapManager
        // 
        lblCapManager.AutoSize = false;
        lblCapManager.Dock = DockStyle.Fill;
        lblCapManager.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapManager.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapManager.Text = "المدير";
        lblCapManager.TextAlign = ContentAlignment.MiddleLeft;
        lblCapManager.TabIndex = 6;
        // 
        // lblManager
        // 
        lblManager.AutoSize = false;
        lblManager.Dock = DockStyle.Fill;
        lblManager.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblManager.ForeColor = Color.FromArgb(30, 41, 59);
        lblManager.Text = "[????]";
        lblManager.TextAlign = ContentAlignment.MiddleLeft;
        lblManager.TabIndex = 7;
        // 
        // lblCapPhone
        // 
        lblCapPhone.AutoSize = false;
        lblCapPhone.Dock = DockStyle.Fill;
        lblCapPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapPhone.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapPhone.Text = "الهاتف";
        lblCapPhone.TextAlign = ContentAlignment.MiddleLeft;
        lblCapPhone.TabIndex = 8;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = false;
        lblPhone.Dock = DockStyle.Fill;
        lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPhone.ForeColor = Color.FromArgb(30, 41, 59);
        lblPhone.Text = "[????]";
        lblPhone.TextAlign = ContentAlignment.MiddleLeft;
        lblPhone.TabIndex = 9;
        // 
        // lblCapAddress
        // 
        lblCapAddress.AutoSize = false;
        lblCapAddress.Dock = DockStyle.Fill;
        lblCapAddress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapAddress.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapAddress.Text = "العنوان";
        lblCapAddress.TextAlign = ContentAlignment.MiddleLeft;
        lblCapAddress.TabIndex = 10;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = false;
        lblAddress.Dock = DockStyle.Fill;
        lblAddress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAddress.ForeColor = Color.FromArgb(30, 41, 59);
        lblAddress.Text = "[????]";
        lblAddress.TextAlign = ContentAlignment.MiddleLeft;
        lblAddress.TabIndex = 11;
        // 
        // lblCapIssueDate
        // 
        lblCapIssueDate.AutoSize = false;
        lblCapIssueDate.Dock = DockStyle.Fill;
        lblCapIssueDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapIssueDate.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapIssueDate.Text = "تاريخ الإصدار";
        lblCapIssueDate.TextAlign = ContentAlignment.MiddleLeft;
        lblCapIssueDate.TabIndex = 12;
        // 
        // lblIssueDate
        // 
        lblIssueDate.AutoSize = false;
        lblIssueDate.Dock = DockStyle.Fill;
        lblIssueDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblIssueDate.ForeColor = Color.FromArgb(30, 41, 59);
        lblIssueDate.Text = "[????]";
        lblIssueDate.TextAlign = ContentAlignment.MiddleLeft;
        lblIssueDate.TabIndex = 13;
        // 
        // lblCapExpiryDate
        // 
        lblCapExpiryDate.AutoSize = false;
        lblCapExpiryDate.Dock = DockStyle.Fill;
        lblCapExpiryDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapExpiryDate.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapExpiryDate.Text = "تاريخ الانتهاء";
        lblCapExpiryDate.TextAlign = ContentAlignment.MiddleLeft;
        lblCapExpiryDate.TabIndex = 14;
        // 
        // lblExpiryDate
        // 
        lblExpiryDate.AutoSize = false;
        lblExpiryDate.Dock = DockStyle.Fill;
        lblExpiryDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblExpiryDate.ForeColor = Color.FromArgb(30, 41, 59);
        lblExpiryDate.Text = "[????]";
        lblExpiryDate.TextAlign = ContentAlignment.MiddleLeft;
        lblExpiryDate.TabIndex = 15;
        // 
        // lblCapStatus
        // 
        lblCapStatus.AutoSize = false;
        lblCapStatus.Dock = DockStyle.Fill;
        lblCapStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapStatus.Text = "الحالة";
        lblCapStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblCapStatus.TabIndex = 16;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = false;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(30, 41, 59);
        lblStatus.Text = "[????]";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.TabIndex = 17;
        // 
        // llEditInstitute
        // 
        llEditInstitute.ActiveLinkColor = Color.FromArgb(30, 64, 175);
        llEditInstitute.Anchor = AnchorStyles.Left;
        llEditInstitute.AutoSize = true;
        llEditInstitute.Enabled = false;
        llEditInstitute.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        llEditInstitute.LinkColor = Color.FromArgb(29, 78, 216);
        llEditInstitute.TabStop = true;
        llEditInstitute.Text = "تعديل بيانات المعهد";
        llEditInstitute.TabIndex = 18;
        llEditInstitute.LinkClicked += llEditInstitute_LinkClicked;
        // 
        // ctrlInstituteCard
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        MinimumSize = new Size(640, 214);
        Name = "ctrlInstituteCard";
        RightToLeft = RightToLeft.Yes;
        Size = new Size(900, 214);
        Controls.Add(tlpInfo);
        tlpInfo.ResumeLayout(false);
        tlpInfo.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
