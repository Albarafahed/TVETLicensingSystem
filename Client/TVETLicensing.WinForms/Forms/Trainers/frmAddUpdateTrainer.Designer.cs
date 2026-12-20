#nullable enable
namespace TVETLicensing.WinForms.Forms.Trainers;

partial class frmAddUpdateTrainer
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Panel pnlContent = null!;
    private TableLayoutPanel tlpFields = null!;
    private Label lblTrainerIdCaption = null!;
    private Label lblTrainerId = null!;
    private Label lblInstituteCaption = null!;
    private ComboBox cbInstitute = null!;
    private Label lblFullNameCaption = null!;
    private TextBox txtFullName = null!;
    private Label lblQualificationCaption = null!;
    private TextBox txtQualification = null!;
    private Label lblPhoneCaption = null!;
    private TextBox txtPhone = null!;
    private Label lblGradDateCaption = null!;
    private DateTimePicker dtpGradDate = null!;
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
        lblTrainerIdCaption = new Label();
        lblTrainerId = new Label();
        lblInstituteCaption = new Label();
        cbInstitute = new ComboBox();
        lblFullNameCaption = new Label();
        txtFullName = new TextBox();
        lblQualificationCaption = new Label();
        txtQualification = new TextBox();
        lblPhoneCaption = new Label();
        txtPhone = new TextBox();
        lblGradDateCaption = new Label();
        dtpGradDate = new DateTimePicker();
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
        lblTitle.Text = "إضافة مدرب جديد";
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
        tlpFields.RowCount = 7;
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.AutoSize = true;
        tlpFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpFields.Dock = DockStyle.Top;
        tlpFields.TabIndex = 0;
        tlpFields.Controls.Add(lblTrainerIdCaption, 0, 0);
        tlpFields.Controls.Add(lblTrainerId, 1, 0);
        tlpFields.Controls.Add(lblInstituteCaption, 0, 1);
        tlpFields.Controls.Add(cbInstitute, 1, 1);
        tlpFields.Controls.Add(lblFullNameCaption, 0, 2);
        tlpFields.Controls.Add(txtFullName, 1, 2);
        tlpFields.Controls.Add(lblQualificationCaption, 0, 3);
        tlpFields.Controls.Add(txtQualification, 1, 3);
        tlpFields.Controls.Add(lblPhoneCaption, 0, 4);
        tlpFields.Controls.Add(txtPhone, 1, 4);
        tlpFields.Controls.Add(lblGradDateCaption, 0, 5);
        tlpFields.Controls.Add(dtpGradDate, 1, 5);
        tlpFields.Controls.Add(lblActiveCaption, 0, 6);
        tlpFields.Controls.Add(chkActive, 1, 6);
        // 
        // lblTrainerIdCaption
        // 
        lblTrainerIdCaption.AutoSize = false;
        lblTrainerIdCaption.Dock = DockStyle.Fill;
        lblTrainerIdCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTrainerIdCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblTrainerIdCaption.Text = "رقم المدرب";
        lblTrainerIdCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblTrainerIdCaption.TabIndex = 0;
        // 
        // lblTrainerId
        // 
        lblTrainerId.AutoSize = false;
        lblTrainerId.Dock = DockStyle.Fill;
        lblTrainerId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTrainerId.ForeColor = Color.FromArgb(23, 63, 115);
        lblTrainerId.Text = "N/A";
        lblTrainerId.TextAlign = ContentAlignment.MiddleLeft;
        lblTrainerId.TabIndex = 1;
        // 
        // lblInstituteCaption
        // 
        lblInstituteCaption.AutoSize = false;
        lblInstituteCaption.Dock = DockStyle.Fill;
        lblInstituteCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblInstituteCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblInstituteCaption.Text = "المعهد *";
        lblInstituteCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblInstituteCaption.TabIndex = 2;
        // 
        // cbInstitute
        // 
        cbInstitute.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbInstitute.BackColor = Color.White;
        cbInstitute.DropDownStyle = ComboBoxStyle.DropDownList;
        cbInstitute.FlatStyle = FlatStyle.Flat;
        cbInstitute.Font = new Font("Segoe UI", 10F);
        cbInstitute.ForeColor = Color.FromArgb(30, 41, 59);
        cbInstitute.FormattingEnabled = true;
        cbInstitute.Margin = new Padding(3, 3, 3, 3);
        cbInstitute.RightToLeft = RightToLeft.Yes;
        cbInstitute.TabIndex = 3;
        // 
        // lblFullNameCaption
        // 
        lblFullNameCaption.AutoSize = false;
        lblFullNameCaption.Dock = DockStyle.Fill;
        lblFullNameCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFullNameCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblFullNameCaption.Text = "الاسم الكامل *";
        lblFullNameCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblFullNameCaption.TabIndex = 4;
        // 
        // txtFullName
        // 
        txtFullName.BackColor = Color.White;
        txtFullName.BorderStyle = BorderStyle.FixedSingle;
        txtFullName.Font = new Font("Segoe UI", 10F);
        txtFullName.ForeColor = Color.FromArgb(30, 41, 59);
        txtFullName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFullName.Margin = new Padding(3, 3, 3, 3);
        txtFullName.MaxLength = 150;
        txtFullName.PlaceholderText = "أدخل اسم المدرب";
        txtFullName.RightToLeft = RightToLeft.Yes;
        txtFullName.TextAlign = HorizontalAlignment.Center;
        txtFullName.TabIndex = 5;
        txtFullName.Validating += ValidateRequired;
        // 
        // lblQualificationCaption
        // 
        lblQualificationCaption.AutoSize = false;
        lblQualificationCaption.Dock = DockStyle.Fill;
        lblQualificationCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblQualificationCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblQualificationCaption.Text = "المؤهل العلمي *";
        lblQualificationCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblQualificationCaption.TabIndex = 6;
        // 
        // txtQualification
        // 
        txtQualification.BackColor = Color.White;
        txtQualification.BorderStyle = BorderStyle.FixedSingle;
        txtQualification.Font = new Font("Segoe UI", 10F);
        txtQualification.ForeColor = Color.FromArgb(30, 41, 59);
        txtQualification.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtQualification.Margin = new Padding(3, 3, 3, 3);
        txtQualification.MaxLength = 150;
        txtQualification.PlaceholderText = "أدخل المؤهل العلمي";
        txtQualification.RightToLeft = RightToLeft.Yes;
        txtQualification.TextAlign = HorizontalAlignment.Center;
        txtQualification.TabIndex = 7;
        txtQualification.Validating += ValidateRequired;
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
        // lblGradDateCaption
        // 
        lblGradDateCaption.AutoSize = false;
        lblGradDateCaption.Dock = DockStyle.Fill;
        lblGradDateCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblGradDateCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblGradDateCaption.Text = "تاريخ التخرج";
        lblGradDateCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblGradDateCaption.TabIndex = 10;
        // 
        // dtpGradDate
        // 
        dtpGradDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpGradDate.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpGradDate.CalendarTitleForeColor = Color.White;
        dtpGradDate.Font = new Font("Segoe UI", 10F);
        dtpGradDate.Format = DateTimePickerFormat.Short;
        dtpGradDate.Margin = new Padding(3, 3, 3, 3);
        dtpGradDate.ShowCheckBox = true;
        dtpGradDate.TabIndex = 11;
        // 
        // lblActiveCaption
        // 
        lblActiveCaption.AutoSize = false;
        lblActiveCaption.Dock = DockStyle.Fill;
        lblActiveCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblActiveCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblActiveCaption.Text = "الحالة";
        lblActiveCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblActiveCaption.TabIndex = 12;
        // 
        // chkActive
        // 
        chkActive.AutoSize = false;
        chkActive.Dock = DockStyle.Fill;
        chkActive.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        chkActive.ForeColor = Color.FromArgb(51, 65, 85);
        chkActive.Text = "مدرب نشط";
        chkActive.UseVisualStyleBackColor = true;
        chkActive.TabIndex = 13;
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
        errorProvider1.SetIconAlignment(cbInstitute, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtFullName, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtQualification, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtPhone, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(dtpGradDate, ErrorIconAlignment.MiddleLeft);
        // 
        // frmAddUpdateTrainer
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(640, 528);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimumSize = new Size(560, 528);
        Name = "frmAddUpdateTrainer";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterParent;
        Text = "بيانات المدرب";
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        CancelButton = btnClose;
        AcceptButton = btnSave;
        Controls.Add(tlpMain);
        Load += frmAddUpdateTrainer_Load;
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
