#nullable enable
namespace TVETLicensing.WinForms.Forms.Institutes;

partial class frmAddUpdateInstitute
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Panel pnlContent = null!;
    private TableLayoutPanel tlpFields = null!;
    private Label lblInstituteIdCaption = null!;
    private Label lblInstituteId = null!;
    private Label lblLicenseNoCaption = null!;
    private TextBox txtLicenseNo = null!;
    private Label lblNameCaption = null!;
    private TextBox txtName = null!;
    private Label lblManagerCaption = null!;
    private TextBox txtManager = null!;
    private Label lblPhoneCaption = null!;
    private TextBox txtPhone = null!;
    private Label lblAddressCaption = null!;
    private TextBox txtAddress = null!;
    private Label lblIssueCaption = null!;
    private DateTimePicker dtpIssue = null!;
    private Label lblExpiryCaption = null!;
    private DateTimePicker dtpExpiry = null!;
    private Label lblNotesCaption = null!;
    private TextBox txtNotes = null!;
    private Label lblActiveCaption = null!;
    private CheckBox chkActive = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Button btnSave = null!;
    private Button btnClose = null!;
    private ErrorProvider errorProvider1 = null!;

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
        components = new System.ComponentModel.Container();
        tlpMain = new TableLayoutPanel();
        pnlHeader = new Panel();
        tlpHeader = new TableLayoutPanel();
        lblTitle = new Label();
        pnlContent = new Panel();
        tlpFields = new TableLayoutPanel();
        lblInstituteIdCaption = new Label();
        lblInstituteId = new Label();
        lblLicenseNoCaption = new Label();
        txtLicenseNo = new TextBox();
        lblNameCaption = new Label();
        txtName = new TextBox();
        lblManagerCaption = new Label();
        txtManager = new TextBox();
        lblPhoneCaption = new Label();
        txtPhone = new TextBox();
        lblAddressCaption = new Label();
        txtAddress = new TextBox();
        lblIssueCaption = new Label();
        dtpIssue = new DateTimePicker();
        lblExpiryCaption = new Label();
        dtpExpiry = new DateTimePicker();
        lblNotesCaption = new Label();
        txtNotes = new TextBox();
        lblActiveCaption = new Label();
        chkActive = new CheckBox();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        btnSave = new Button();
        btnClose = new Button();
        errorProvider1 = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        tlpFields.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpFooter.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 3;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        tlpMain.BackColor = Color.FromArgb(248, 250, 252);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Margin = new Padding(0, 0, 0, 0);
        tlpMain.TabIndex = 0;
        tlpMain.Controls.Add(pnlHeader, 0, 0);
        tlpMain.Controls.Add(pnlContent, 0, 1);
        tlpMain.Controls.Add(pnlFooter, 0, 2);
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(23, 63, 115);
        pnlHeader.Dock = DockStyle.Fill;
        pnlHeader.Margin = new Padding(0, 0, 0, 0);
        pnlHeader.Padding = new Padding(24, 0, 24, 0);
        pnlHeader.TabIndex = 0;
        pnlHeader.Controls.Add(tlpHeader);
        // 
        // tlpHeader
        // 
        tlpHeader.ColumnCount = 1;
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHeader.RowCount = 1;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHeader.ColumnCount = 1;
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.TabIndex = 0;
        tlpHeader.Controls.Add(lblTitle, 0, 0);
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = false;
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Text = "إضافة معهد تدريبي جديد";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.AutoScroll = true;
        pnlContent.BackColor = Color.White;
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Margin = new Padding(0, 0, 0, 0);
        pnlContent.Padding = new Padding(28, 16, 28, 8);
        pnlContent.TabIndex = 1;
        pnlContent.Controls.Add(tlpFields);
        // 
        // tlpFields
        // 
        tlpFields.ColumnCount = 2;
        tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFields.RowCount = 10;
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.AutoSize = true;
        tlpFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpFields.Dock = DockStyle.Top;
        tlpFields.TabIndex = 0;
        tlpFields.Controls.Add(lblInstituteIdCaption, 0, 0);
        tlpFields.Controls.Add(lblInstituteId, 1, 0);
        tlpFields.Controls.Add(lblLicenseNoCaption, 0, 1);
        tlpFields.Controls.Add(txtLicenseNo, 1, 1);
        tlpFields.Controls.Add(lblNameCaption, 0, 2);
        tlpFields.Controls.Add(txtName, 1, 2);
        tlpFields.Controls.Add(lblManagerCaption, 0, 3);
        tlpFields.Controls.Add(txtManager, 1, 3);
        tlpFields.Controls.Add(lblPhoneCaption, 0, 4);
        tlpFields.Controls.Add(txtPhone, 1, 4);
        tlpFields.Controls.Add(lblAddressCaption, 0, 5);
        tlpFields.Controls.Add(txtAddress, 1, 5);
        tlpFields.Controls.Add(lblIssueCaption, 0, 6);
        tlpFields.Controls.Add(dtpIssue, 1, 6);
        tlpFields.Controls.Add(lblExpiryCaption, 0, 7);
        tlpFields.Controls.Add(dtpExpiry, 1, 7);
        tlpFields.Controls.Add(lblNotesCaption, 0, 8);
        tlpFields.Controls.Add(txtNotes, 1, 8);
        tlpFields.Controls.Add(lblActiveCaption, 0, 9);
        tlpFields.Controls.Add(chkActive, 1, 9);
        // 
        // lblInstituteIdCaption
        // 
        lblInstituteIdCaption.AutoSize = false;
        lblInstituteIdCaption.Dock = DockStyle.Fill;
        lblInstituteIdCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblInstituteIdCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblInstituteIdCaption.Text = "رقم المعهد";
        lblInstituteIdCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblInstituteIdCaption.TabIndex = 0;
        // 
        // lblInstituteId
        // 
        lblInstituteId.AutoSize = false;
        lblInstituteId.Dock = DockStyle.Fill;
        lblInstituteId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblInstituteId.ForeColor = Color.FromArgb(23, 63, 115);
        lblInstituteId.Text = "N/A";
        lblInstituteId.TextAlign = ContentAlignment.MiddleLeft;
        lblInstituteId.TabIndex = 1;
        // 
        // lblLicenseNoCaption
        // 
        lblLicenseNoCaption.AutoSize = false;
        lblLicenseNoCaption.Dock = DockStyle.Fill;
        lblLicenseNoCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLicenseNoCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblLicenseNoCaption.Text = "رقم الترخيص *";
        lblLicenseNoCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblLicenseNoCaption.TabIndex = 2;
        // 
        // txtLicenseNo
        // 
        txtLicenseNo.BackColor = Color.White;
        txtLicenseNo.BorderStyle = BorderStyle.FixedSingle;
        txtLicenseNo.Font = new Font("Segoe UI", 10F);
        txtLicenseNo.ForeColor = Color.FromArgb(30, 41, 59);
        txtLicenseNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtLicenseNo.Margin = new Padding(3, 3, 3, 3);
        txtLicenseNo.MaxLength = 50;
        txtLicenseNo.PlaceholderText = "أدخل رقم الترخيص";
        txtLicenseNo.RightToLeft = RightToLeft.Yes;
        txtLicenseNo.TextAlign = HorizontalAlignment.Center;
        txtLicenseNo.TabIndex = 3;
        txtLicenseNo.Validating += ValidateRequired;
        // 
        // lblNameCaption
        // 
        lblNameCaption.AutoSize = false;
        lblNameCaption.Dock = DockStyle.Fill;
        lblNameCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNameCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblNameCaption.Text = "اسم المعهد *";
        lblNameCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblNameCaption.TabIndex = 4;
        // 
        // txtName
        // 
        txtName.BackColor = Color.White;
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 10F);
        txtName.ForeColor = Color.FromArgb(30, 41, 59);
        txtName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtName.Margin = new Padding(3, 3, 3, 3);
        txtName.MaxLength = 150;
        txtName.PlaceholderText = "أدخل اسم المعهد";
        txtName.RightToLeft = RightToLeft.Yes;
        txtName.TextAlign = HorizontalAlignment.Center;
        txtName.TabIndex = 5;
        txtName.Validating += ValidateRequired;
        // 
        // lblManagerCaption
        // 
        lblManagerCaption.AutoSize = false;
        lblManagerCaption.Dock = DockStyle.Fill;
        lblManagerCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblManagerCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblManagerCaption.Text = "اسم المدير *";
        lblManagerCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblManagerCaption.TabIndex = 6;
        // 
        // txtManager
        // 
        txtManager.BackColor = Color.White;
        txtManager.BorderStyle = BorderStyle.FixedSingle;
        txtManager.Font = new Font("Segoe UI", 10F);
        txtManager.ForeColor = Color.FromArgb(30, 41, 59);
        txtManager.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtManager.Margin = new Padding(3, 3, 3, 3);
        txtManager.MaxLength = 100;
        txtManager.PlaceholderText = "أدخل اسم المدير";
        txtManager.RightToLeft = RightToLeft.Yes;
        txtManager.TextAlign = HorizontalAlignment.Center;
        txtManager.TabIndex = 7;
        txtManager.Validating += ValidateRequired;
        // 
        // lblPhoneCaption
        // 
        lblPhoneCaption.AutoSize = false;
        lblPhoneCaption.Dock = DockStyle.Fill;
        lblPhoneCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPhoneCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblPhoneCaption.Text = "رقم الهاتف";
        lblPhoneCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblPhoneCaption.TabIndex = 8;
        // 
        // txtPhone
        // 
        txtPhone.BackColor = Color.White;
        txtPhone.BorderStyle = BorderStyle.FixedSingle;
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.ForeColor = Color.FromArgb(30, 41, 59);
        txtPhone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPhone.Margin = new Padding(3, 3, 3, 3);
        txtPhone.MaxLength = 30;
        txtPhone.PlaceholderText = "أدخل رقم الهاتف";
        txtPhone.RightToLeft = RightToLeft.Yes;
        txtPhone.TextAlign = HorizontalAlignment.Center;
        txtPhone.TabIndex = 9;
        // 
        // lblAddressCaption
        // 
        lblAddressCaption.AutoSize = false;
        lblAddressCaption.Dock = DockStyle.Fill;
        lblAddressCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAddressCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblAddressCaption.Text = "العنوان";
        lblAddressCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblAddressCaption.TabIndex = 10;
        // 
        // txtAddress
        // 
        txtAddress.BackColor = Color.White;
        txtAddress.BorderStyle = BorderStyle.FixedSingle;
        txtAddress.Font = new Font("Segoe UI", 10F);
        txtAddress.ForeColor = Color.FromArgb(30, 41, 59);
        txtAddress.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtAddress.Margin = new Padding(3, 3, 3, 3);
        txtAddress.MaxLength = 250;
        txtAddress.PlaceholderText = "أدخل عنوان المعهد";
        txtAddress.RightToLeft = RightToLeft.Yes;
        txtAddress.TextAlign = HorizontalAlignment.Center;
        txtAddress.TabIndex = 11;
        // 
        // lblIssueCaption
        // 
        lblIssueCaption.AutoSize = false;
        lblIssueCaption.Dock = DockStyle.Fill;
        lblIssueCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblIssueCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblIssueCaption.Text = "تاريخ إصدار الترخيص *";
        lblIssueCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblIssueCaption.TabIndex = 12;
        // 
        // dtpIssue
        // 
        dtpIssue.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpIssue.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpIssue.CalendarTitleForeColor = Color.White;
        dtpIssue.Font = new Font("Segoe UI", 10F);
        dtpIssue.Format = DateTimePickerFormat.Short;
        dtpIssue.Margin = new Padding(3, 3, 3, 3);
        dtpIssue.TabIndex = 13;
        // 
        // lblExpiryCaption
        // 
        lblExpiryCaption.AutoSize = false;
        lblExpiryCaption.Dock = DockStyle.Fill;
        lblExpiryCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblExpiryCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblExpiryCaption.Text = "تاريخ انتهاء الترخيص *";
        lblExpiryCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblExpiryCaption.TabIndex = 14;
        // 
        // dtpExpiry
        // 
        dtpExpiry.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpExpiry.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpExpiry.CalendarTitleForeColor = Color.White;
        dtpExpiry.Font = new Font("Segoe UI", 10F);
        dtpExpiry.Format = DateTimePickerFormat.Short;
        dtpExpiry.Margin = new Padding(3, 3, 3, 3);
        dtpExpiry.TabIndex = 15;
        dtpExpiry.Validating += ValidateExpiryDate;
        dtpExpiry.ValueChanged += dtpExpiry_ValueChanged;
        // 
        // lblNotesCaption
        // 
        lblNotesCaption.AutoSize = false;
        lblNotesCaption.Dock = DockStyle.Fill;
        lblNotesCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNotesCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblNotesCaption.Text = "ملاحظات";
        lblNotesCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblNotesCaption.TabIndex = 16;
        // 
        // txtNotes
        // 
        txtNotes.BackColor = Color.White;
        txtNotes.BorderStyle = BorderStyle.FixedSingle;
        txtNotes.Font = new Font("Segoe UI", 10F);
        txtNotes.ForeColor = Color.FromArgb(30, 41, 59);
        txtNotes.Dock = DockStyle.Fill;
        txtNotes.Margin = new Padding(3, 5, 3, 5);
        txtNotes.Multiline = true;
        txtNotes.ScrollBars = ScrollBars.Vertical;
        txtNotes.MaxLength = 500;
        txtNotes.PlaceholderText = "ملاحظات إضافية";
        txtNotes.RightToLeft = RightToLeft.Yes;
        txtNotes.TextAlign = HorizontalAlignment.Center;
        txtNotes.TabIndex = 17;
        // 
        // lblActiveCaption
        // 
        lblActiveCaption.AutoSize = false;
        lblActiveCaption.Dock = DockStyle.Fill;
        lblActiveCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblActiveCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblActiveCaption.Text = "الحالة";
        lblActiveCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblActiveCaption.TabIndex = 18;
        // 
        // chkActive
        // 
        chkActive.AutoSize = false;
        chkActive.Dock = DockStyle.Fill;
        chkActive.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        chkActive.ForeColor = Color.FromArgb(51, 65, 85);
        chkActive.Text = "ترخيص ساري / نشط";
        chkActive.UseVisualStyleBackColor = true;
        chkActive.TabIndex = 19;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(241, 245, 249);
        pnlFooter.Dock = DockStyle.Fill;
        pnlFooter.Margin = new Padding(0, 0, 0, 0);
        pnlFooter.Padding = new Padding(24, 0, 24, 0);
        pnlFooter.TabIndex = 2;
        pnlFooter.Controls.Add(tlpFooter);
        // 
        // tlpFooter
        // 
        tlpFooter.ColumnCount = 3;
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpFooter.RowCount = 1;
        tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFooter.Dock = DockStyle.Fill;
        tlpFooter.TabIndex = 0;
        tlpFooter.Controls.Add(btnSave, 1, 0);
        tlpFooter.Controls.Add(btnClose, 2, 0);
        // 
        // btnSave
        // 
        btnSave.Dock = DockStyle.Fill;
        btnSave.Margin = new Padding(6, 12, 6, 12);
        btnSave.BackColor = Color.FromArgb(29, 78, 216);
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnSave.ForeColor = Color.White;
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Text = "حفظ";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.TabIndex = 0;
        btnSave.Click += btnSave_Click;
        // 
        // btnClose
        // 
        btnClose.Dock = DockStyle.Fill;
        btnClose.Margin = new Padding(6, 12, 6, 12);
        btnClose.BackColor = Color.White;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.FlatAppearance.BorderSize = 1;
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        btnClose.ForeColor = Color.FromArgb(51, 65, 85);
        btnClose.CausesValidation = false;
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnClose.Text = "إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.TabIndex = 1;
        btnClose.Click += btnClose_Click;
        // 
        // errorProvider1
        // 
        errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider1.ContainerControl = this;
        errorProvider1.SetIconAlignment(txtLicenseNo, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtName, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtManager, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtPhone, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtAddress, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(dtpIssue, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(dtpExpiry, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtNotes, ErrorIconAlignment.MiddleLeft);
        // 
        // frmAddUpdateInstitute
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(640, 728);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimumSize = new Size(560, 560);
        Name = "frmAddUpdateInstitute";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterParent;
        Text = "بيانات المعهد";
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        CancelButton = btnClose;
        Controls.Add(tlpMain);
        Load += frmAddUpdateInstitute_Load;
        tlpFooter.ResumeLayout(false);
        tlpFooter.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        tlpFields.ResumeLayout(false);
        tlpFields.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        tlpHeader.ResumeLayout(false);
        tlpHeader.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
