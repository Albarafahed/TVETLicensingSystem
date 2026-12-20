#nullable enable
namespace TVETLicensing.WinForms.Forms.Programs;

partial class frmAddUpdateProgram
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Panel pnlContent = null!;
    private TableLayoutPanel tlpFields = null!;
    private Label lblProgramIdCaption = null!;
    private Label lblProgramId = null!;
    private Label lblNameCaption = null!;
    private TextBox txtName = null!;
    private Label lblTypeCaption = null!;
    private ComboBox cbType = null!;
    private Label lblHoursCaption = null!;
    private NumericUpDown nudHours = null!;
    private Label lblStartCaption = null!;
    private DateTimePicker dtpStart = null!;
    private Label lblEndCaption = null!;
    private DateTimePicker dtpEnd = null!;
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
        lblProgramIdCaption = new Label();
        lblProgramId = new Label();
        lblNameCaption = new Label();
        txtName = new TextBox();
        lblTypeCaption = new Label();
        cbType = new ComboBox();
        lblHoursCaption = new Label();
        nudHours = new NumericUpDown();
        lblStartCaption = new Label();
        dtpStart = new DateTimePicker();
        lblEndCaption = new Label();
        dtpEnd = new DateTimePicker();
        lblActiveCaption = new Label();
        chkActive = new CheckBox();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        btnSave = new Button();
        btnClose = new Button();
        errorProvider1 = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)nudHours).BeginInit();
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
        lblTitle.Text = "إضافة برنامج تدريبي جديد";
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
        tlpFields.Controls.Add(lblProgramIdCaption, 0, 0);
        tlpFields.Controls.Add(lblProgramId, 1, 0);
        tlpFields.Controls.Add(lblNameCaption, 0, 1);
        tlpFields.Controls.Add(txtName, 1, 1);
        tlpFields.Controls.Add(lblTypeCaption, 0, 2);
        tlpFields.Controls.Add(cbType, 1, 2);
        tlpFields.Controls.Add(lblHoursCaption, 0, 3);
        tlpFields.Controls.Add(nudHours, 1, 3);
        tlpFields.Controls.Add(lblStartCaption, 0, 4);
        tlpFields.Controls.Add(dtpStart, 1, 4);
        tlpFields.Controls.Add(lblEndCaption, 0, 5);
        tlpFields.Controls.Add(dtpEnd, 1, 5);
        tlpFields.Controls.Add(lblActiveCaption, 0, 6);
        tlpFields.Controls.Add(chkActive, 1, 6);
        // 
        // lblProgramIdCaption
        // 
        lblProgramIdCaption.AutoSize = false;
        lblProgramIdCaption.Dock = DockStyle.Fill;
        lblProgramIdCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblProgramIdCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblProgramIdCaption.Text = "رقم البرنامج";
        lblProgramIdCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblProgramIdCaption.TabIndex = 0;
        // 
        // lblProgramId
        // 
        lblProgramId.AutoSize = false;
        lblProgramId.Dock = DockStyle.Fill;
        lblProgramId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblProgramId.ForeColor = Color.FromArgb(23, 63, 115);
        lblProgramId.Text = "N/A";
        lblProgramId.TextAlign = ContentAlignment.MiddleLeft;
        lblProgramId.TabIndex = 1;
        // 
        // lblNameCaption
        // 
        lblNameCaption.AutoSize = false;
        lblNameCaption.Dock = DockStyle.Fill;
        lblNameCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNameCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblNameCaption.Text = "اسم البرنامج *";
        lblNameCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblNameCaption.TabIndex = 2;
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
        txtName.PlaceholderText = "أدخل اسم البرنامج";
        txtName.RightToLeft = RightToLeft.Yes;
        txtName.TextAlign = HorizontalAlignment.Center;
        txtName.TabIndex = 3;
        txtName.Validating += ValidateRequired;
        // 
        // lblTypeCaption
        // 
        lblTypeCaption.AutoSize = false;
        lblTypeCaption.Dock = DockStyle.Fill;
        lblTypeCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTypeCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblTypeCaption.Text = "نوع البرنامج *";
        lblTypeCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblTypeCaption.TabIndex = 4;
        // 
        // cbType
        // 
        cbType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbType.BackColor = Color.White;
        cbType.DropDownStyle = ComboBoxStyle.DropDown;
        cbType.FlatStyle = FlatStyle.Flat;
        cbType.Font = new Font("Segoe UI", 10F);
        cbType.ForeColor = Color.FromArgb(30, 41, 59);
        cbType.FormattingEnabled = true;
        cbType.Margin = new Padding(3, 3, 3, 3);
        cbType.RightToLeft = RightToLeft.Yes;
        cbType.TabIndex = 5;
        cbType.Items.AddRange(new object[] { "Diploma", "Course", "Workshop" });
        // 
        // lblHoursCaption
        // 
        lblHoursCaption.AutoSize = false;
        lblHoursCaption.Dock = DockStyle.Fill;
        lblHoursCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHoursCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblHoursCaption.Text = "عدد الساعات *";
        lblHoursCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblHoursCaption.TabIndex = 6;
        // 
        // nudHours
        // 
        nudHours.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudHours.BackColor = Color.White;
        nudHours.BorderStyle = BorderStyle.FixedSingle;
        nudHours.DecimalPlaces = 1;
        nudHours.Font = new Font("Segoe UI", 10F);
        nudHours.ForeColor = Color.FromArgb(30, 41, 59);
        nudHours.Increment = 1M;
        nudHours.Margin = new Padding(3, 3, 3, 3);
        nudHours.Maximum = 10000M;
        nudHours.Minimum = 0.5M;
        nudHours.TextAlign = HorizontalAlignment.Center;
        nudHours.TabIndex = 7;
        // 
        // lblStartCaption
        // 
        lblStartCaption.AutoSize = false;
        lblStartCaption.Dock = DockStyle.Fill;
        lblStartCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStartCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblStartCaption.Text = "تاريخ البدء";
        lblStartCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblStartCaption.TabIndex = 8;
        // 
        // dtpStart
        // 
        dtpStart.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpStart.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpStart.CalendarTitleForeColor = Color.White;
        dtpStart.Font = new Font("Segoe UI", 10F);
        dtpStart.Format = DateTimePickerFormat.Short;
        dtpStart.Margin = new Padding(3, 3, 3, 3);
        dtpStart.ShowCheckBox = true;
        dtpStart.TabIndex = 9;
        // 
        // lblEndCaption
        // 
        lblEndCaption.AutoSize = false;
        lblEndCaption.Dock = DockStyle.Fill;
        lblEndCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEndCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblEndCaption.Text = "تاريخ الانتهاء";
        lblEndCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblEndCaption.TabIndex = 10;
        // 
        // dtpEnd
        // 
        dtpEnd.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpEnd.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpEnd.CalendarTitleForeColor = Color.White;
        dtpEnd.Font = new Font("Segoe UI", 10F);
        dtpEnd.Format = DateTimePickerFormat.Short;
        dtpEnd.Margin = new Padding(3, 3, 3, 3);
        dtpEnd.ShowCheckBox = true;
        dtpEnd.TabIndex = 11;
        dtpEnd.ValueChanged += dtpEnd_ValueChanged;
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
        chkActive.Text = "برنامج نشط";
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
        errorProvider1.SetIconAlignment(txtName, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(cbType, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(nudHours, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(dtpStart, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(dtpEnd, ErrorIconAlignment.MiddleLeft);
        // 
        // frmAddUpdateProgram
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
        Name = "frmAddUpdateProgram";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterParent;
        Text = "بيانات البرنامج";
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        CancelButton = btnClose;
        AcceptButton = btnSave;
        Controls.Add(tlpMain);
        Load += frmAddUpdateProgram_Load;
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
        ((System.ComponentModel.ISupportInitialize)nudHours).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
