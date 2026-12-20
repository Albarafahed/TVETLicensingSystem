#nullable enable
namespace TVETLicensing.WinForms.Controls;

partial class ctrlTraineeCard
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpInfo = null!;
    private Label lblCapTraineeId = null!;
    private Label lblTraineeId = null!;
    private Label lblCapNationalNo = null!;
    private Label lblNationalNo = null!;
    private Label lblCapFullName = null!;
    private Label lblFullName = null!;
    private Label lblCapPhone = null!;
    private Label lblPhone = null!;
    private Label lblCapAddress = null!;
    private Label lblAddress = null!;
    private LinkLabel llEditTrainee = null!;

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
        lblCapTraineeId = new Label();
        lblTraineeId = new Label();
        lblCapNationalNo = new Label();
        lblNationalNo = new Label();
        lblCapFullName = new Label();
        lblFullName = new Label();
        lblCapPhone = new Label();
        lblPhone = new Label();
        lblCapAddress = new Label();
        lblAddress = new Label();
        llEditTrainee = new LinkLabel();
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
        tlpInfo.RowCount = 3;
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tlpInfo.Dock = DockStyle.Fill;
        tlpInfo.Padding = new Padding(8, 6, 8, 6);
        tlpInfo.TabIndex = 0;
        tlpInfo.Controls.Add(lblCapTraineeId, 0, 0);
        tlpInfo.Controls.Add(lblTraineeId, 1, 0);
        tlpInfo.Controls.Add(lblCapNationalNo, 2, 0);
        tlpInfo.Controls.Add(lblNationalNo, 3, 0);
        tlpInfo.Controls.Add(lblCapFullName, 0, 1);
        tlpInfo.Controls.Add(lblFullName, 1, 1);
        tlpInfo.Controls.Add(lblCapPhone, 2, 1);
        tlpInfo.Controls.Add(lblPhone, 3, 1);
        tlpInfo.Controls.Add(lblCapAddress, 0, 2);
        tlpInfo.Controls.Add(lblAddress, 1, 2);
        tlpInfo.Controls.Add(llEditTrainee, 3, 2);
        // 
        // lblCapTraineeId
        // 
        lblCapTraineeId.AutoSize = false;
        lblCapTraineeId.Dock = DockStyle.Fill;
        lblCapTraineeId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapTraineeId.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapTraineeId.Text = "رقم المتدرب";
        lblCapTraineeId.TextAlign = ContentAlignment.MiddleLeft;
        lblCapTraineeId.TabIndex = 0;
        // 
        // lblTraineeId
        // 
        lblTraineeId.AutoSize = false;
        lblTraineeId.Dock = DockStyle.Fill;
        lblTraineeId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTraineeId.ForeColor = Color.FromArgb(30, 41, 59);
        lblTraineeId.Text = "[????]";
        lblTraineeId.TextAlign = ContentAlignment.MiddleLeft;
        lblTraineeId.TabIndex = 1;
        // 
        // lblCapNationalNo
        // 
        lblCapNationalNo.AutoSize = false;
        lblCapNationalNo.Dock = DockStyle.Fill;
        lblCapNationalNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapNationalNo.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapNationalNo.Text = "الرقم الوطني";
        lblCapNationalNo.TextAlign = ContentAlignment.MiddleLeft;
        lblCapNationalNo.TabIndex = 2;
        // 
        // lblNationalNo
        // 
        lblNationalNo.AutoSize = false;
        lblNationalNo.Dock = DockStyle.Fill;
        lblNationalNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNationalNo.ForeColor = Color.FromArgb(30, 41, 59);
        lblNationalNo.Text = "[????]";
        lblNationalNo.TextAlign = ContentAlignment.MiddleLeft;
        lblNationalNo.TabIndex = 3;
        // 
        // lblCapFullName
        // 
        lblCapFullName.AutoSize = false;
        lblCapFullName.Dock = DockStyle.Fill;
        lblCapFullName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapFullName.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapFullName.Text = "الاسم الكامل";
        lblCapFullName.TextAlign = ContentAlignment.MiddleLeft;
        lblCapFullName.TabIndex = 4;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = false;
        lblFullName.Dock = DockStyle.Fill;
        lblFullName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFullName.ForeColor = Color.FromArgb(30, 41, 59);
        lblFullName.Text = "[????]";
        lblFullName.TextAlign = ContentAlignment.MiddleLeft;
        lblFullName.TabIndex = 5;
        // 
        // lblCapPhone
        // 
        lblCapPhone.AutoSize = false;
        lblCapPhone.Dock = DockStyle.Fill;
        lblCapPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapPhone.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapPhone.Text = "الهاتف";
        lblCapPhone.TextAlign = ContentAlignment.MiddleLeft;
        lblCapPhone.TabIndex = 6;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = false;
        lblPhone.Dock = DockStyle.Fill;
        lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPhone.ForeColor = Color.FromArgb(30, 41, 59);
        lblPhone.Text = "[????]";
        lblPhone.TextAlign = ContentAlignment.MiddleLeft;
        lblPhone.TabIndex = 7;
        // 
        // lblCapAddress
        // 
        lblCapAddress.AutoSize = false;
        lblCapAddress.Dock = DockStyle.Fill;
        lblCapAddress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapAddress.ForeColor = Color.FromArgb(100, 116, 139);
        lblCapAddress.Text = "العنوان";
        lblCapAddress.TextAlign = ContentAlignment.MiddleLeft;
        lblCapAddress.TabIndex = 8;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = false;
        lblAddress.Dock = DockStyle.Fill;
        lblAddress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAddress.ForeColor = Color.FromArgb(30, 41, 59);
        lblAddress.Text = "[????]";
        lblAddress.TextAlign = ContentAlignment.MiddleLeft;
        lblAddress.TabIndex = 9;
        // 
        // llEditTrainee
        // 
        llEditTrainee.ActiveLinkColor = Color.FromArgb(30, 64, 175);
        llEditTrainee.Anchor = AnchorStyles.Left;
        llEditTrainee.AutoSize = true;
        llEditTrainee.Enabled = false;
        llEditTrainee.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        llEditTrainee.LinkColor = Color.FromArgb(29, 78, 216);
        llEditTrainee.TabStop = true;
        llEditTrainee.Text = "تعديل بيانات المتدرب";
        llEditTrainee.TabIndex = 10;
        llEditTrainee.LinkClicked += llEditTrainee_LinkClicked;
        // 
        // ctrlTraineeCard
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        MinimumSize = new Size(640, 138);
        Name = "ctrlTraineeCard";
        RightToLeft = RightToLeft.Yes;
        Size = new Size(900, 138);
        Controls.Add(tlpInfo);
        tlpInfo.ResumeLayout(false);
        tlpInfo.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
