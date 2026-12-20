#nullable enable
namespace TVETLicensing.WinForms.Forms.Certificates;

partial class frmIssueCertificate
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlCard = null!;
    private TVETLicensing.WinForms.Controls.ctrlTraineeCardWithFilter ctrlTraineeCardWithFilter1 = null!;
    private Panel pnlAction = null!;
    private TableLayoutPanel tlpAction = null!;
    private Label lblCapnrollment = null!;
    private ComboBox cbEnrollment = null!;
    private Label lblCapAttendanceHintX = null!;
    private Label lblAttendanceHint = null!;
    private Label lblCapCertNumber = null!;
    private TextBox txtCertNumber = null!;
    private Label lblCapIssueDate = null!;
    private DateTimePicker dtpIssueDate = null!;
    private Label lblCapScore = null!;
    private TextBox txtScore = null!;
    private Label lblCapGrade = null!;
    private TextBox txtGrade = null!;
    private Label lblCapesult = null!;
    private ComboBox cbResult = null!;
    private Label lblCapAccreditation = null!;
    private DateTimePicker dtpAccreditation = null!;
    private Label lblCapAccredited = null!;
    private CheckBox chkAccredited = null!;
    private Label lblCapValidationX = null!;
    private Label lblValidation = null!;
    private FlowLayoutPanel flpButtons = null!;
    private Button btnIssue = null!;
    private Button btnCancelEdit = null!;
    private Panel pnlGrid = null!;
    private DataGridView dgvCertificates = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colNumber = null!;
    private DataGridViewTextBoxColumn colProgram = null!;
    private DataGridViewTextBoxColumn colInstitute = null!;
    private DataGridViewTextBoxColumn colScore = null!;
    private DataGridViewTextBoxColumn colGrade = null!;
    private DataGridViewTextBoxColumn colResult = null!;
    private DataGridViewTextBoxColumn colIssue = null!;
    private DataGridViewCheckBoxColumn colAccredited = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblRecords = null!;
    private Button btnClose = null!;
    private ContextMenuStrip cmsCertificates = null!;
    private ToolStripMenuItem editToolStripMenuItem = null!;
    private ToolStripMenuItem deleteToolStripMenuItem = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        tlpMain = new TableLayoutPanel();
        pnlHeader = new Panel();
        tlpHeader = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlCard = new Panel();
        ctrlTraineeCardWithFilter1 = new TVETLicensing.WinForms.Controls.ctrlTraineeCardWithFilter();
        pnlAction = new Panel();
        tlpAction = new TableLayoutPanel();
        lblCapnrollment = new Label();
        cbEnrollment = new ComboBox();
        lblCapAttendanceHintX = new Label();
        lblAttendanceHint = new Label();
        lblCapCertNumber = new Label();
        txtCertNumber = new TextBox();
        lblCapIssueDate = new Label();
        dtpIssueDate = new DateTimePicker();
        lblCapScore = new Label();
        txtScore = new TextBox();
        lblCapGrade = new Label();
        txtGrade = new TextBox();
        lblCapesult = new Label();
        cbResult = new ComboBox();
        lblCapAccreditation = new Label();
        dtpAccreditation = new DateTimePicker();
        lblCapAccredited = new Label();
        chkAccredited = new CheckBox();
        lblCapValidationX = new Label();
        lblValidation = new Label();
        flpButtons = new FlowLayoutPanel();
        btnIssue = new Button();
        btnCancelEdit = new Button();
        pnlGrid = new Panel();
        dgvCertificates = new DataGridView();
        cmsCertificates = new ContextMenuStrip(components);
        editToolStripMenuItem = new ToolStripMenuItem();
        deleteToolStripMenuItem = new ToolStripMenuItem();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblRecords = new Label();
        btnClose = new Button();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        pnlAction.SuspendLayout();
        tlpAction.SuspendLayout();
        flpButtons.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCertificates).BeginInit();
        cmsCertificates.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpFooter.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.BackColor = Color.FromArgb(248, 250, 252);
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.Controls.Add(pnlHeader, 0, 0);
        tlpMain.Controls.Add(pnlCard, 0, 1);
        tlpMain.Controls.Add(pnlAction, 0, 2);
        tlpMain.Controls.Add(pnlGrid, 0, 3);
        tlpMain.Controls.Add(pnlFooter, 0, 4);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Location = new Point(0, 0);
        tlpMain.Margin = new Padding(0);
        tlpMain.Name = "tlpMain";
        tlpMain.RowCount = 5;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 378F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 498F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F));
        tlpMain.Size = new Size(1354, 1064);
        tlpMain.TabIndex = 0;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(23, 63, 115);
        pnlHeader.Controls.Add(tlpHeader);
        pnlHeader.Dock = DockStyle.Fill;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(30, 0, 30, 0);
        pnlHeader.Size = new Size(1354, 105);
        pnlHeader.TabIndex = 0;
        // 
        // tlpHeader
        // 
        tlpHeader.ColumnCount = 1;
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHeader.Controls.Add(lblTitle, 0, 0);
        tlpHeader.Controls.Add(lblSubtitle, 0, 1);
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.Location = new Point(30, 0);
        tlpHeader.Margin = new Padding(4);
        tlpHeader.Name = "tlpHeader";
        tlpHeader.RowCount = 2;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
        tlpHeader.Size = new Size(1294, 105);
        tlpHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(4, 0);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1286, 65);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "إصدار الشهادات";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Location = new Point(4, 65);
        lblSubtitle.Margin = new Padding(4, 0, 4, 0);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1286, 40);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "إصدار شهادات المتدربين عن التسجيلات المكتملة ومتابعتها";
        // 
        // pnlCard
        // 
        pnlCard.BackColor = Color.FromArgb(248, 250, 252);
        pnlCard.Controls.Add(ctrlTraineeCardWithFilter1);
        pnlCard.Dock = DockStyle.Fill;
        pnlCard.Location = new Point(22, 120);
        pnlCard.Margin = new Padding(22, 15, 22, 0);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(1310, 363);
        pnlCard.TabIndex = 1;
        // 
        // ctrlTraineeCardWithFilter1
        // 
        ctrlTraineeCardWithFilter1.BackColor = Color.White;
        ctrlTraineeCardWithFilter1.Dock = DockStyle.Fill;
        ctrlTraineeCardWithFilter1.FilterEnabled = true;
        ctrlTraineeCardWithFilter1.Font = new Font("Segoe UI", 10F);
        ctrlTraineeCardWithFilter1.ForeColor = Color.FromArgb(51, 65, 85);
        ctrlTraineeCardWithFilter1.Location = new Point(0, 0);
        ctrlTraineeCardWithFilter1.Margin = new Padding(0);
        ctrlTraineeCardWithFilter1.MinimumSize = new Size(800, 362);
        ctrlTraineeCardWithFilter1.Name = "ctrlTraineeCardWithFilter1";
        ctrlTraineeCardWithFilter1.RightToLeft = RightToLeft.Yes;
        ctrlTraineeCardWithFilter1.Size = new Size(1310, 363);
        ctrlTraineeCardWithFilter1.TabIndex = 0;
        // 
        // pnlAction
        // 
        pnlAction.BackColor = Color.White;
        pnlAction.BorderStyle = BorderStyle.FixedSingle;
        pnlAction.Controls.Add(tlpAction);
        pnlAction.Dock = DockStyle.Fill;
        pnlAction.Location = new Point(22, 498);
        pnlAction.Margin = new Padding(22, 15, 22, 0);
        pnlAction.Name = "pnlAction";
        pnlAction.Padding = new Padding(18, 10, 18, 10);
        pnlAction.Size = new Size(1310, 483);
        pnlAction.TabIndex = 2;
        // 
        // tlpAction
        // 
        tlpAction.ColumnCount = 4;
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpAction.Controls.Add(lblCapnrollment, 0, 0);
        tlpAction.Controls.Add(cbEnrollment, 1, 0);
        tlpAction.Controls.Add(lblCapAttendanceHintX, 0, 1);
        tlpAction.Controls.Add(lblAttendanceHint, 1, 1);
        tlpAction.Controls.Add(lblCapCertNumber, 0, 2);
        tlpAction.Controls.Add(txtCertNumber, 1, 2);
        tlpAction.Controls.Add(lblCapIssueDate, 2, 2);
        tlpAction.Controls.Add(dtpIssueDate, 3, 2);
        tlpAction.Controls.Add(lblCapScore, 0, 3);
        tlpAction.Controls.Add(txtScore, 1, 3);
        tlpAction.Controls.Add(lblCapGrade, 2, 3);
        tlpAction.Controls.Add(txtGrade, 3, 3);
        tlpAction.Controls.Add(lblCapesult, 0, 4);
        tlpAction.Controls.Add(cbResult, 1, 4);
        tlpAction.Controls.Add(lblCapAccreditation, 2, 4);
        tlpAction.Controls.Add(dtpAccreditation, 3, 4);
        tlpAction.Controls.Add(lblCapAccredited, 0, 5);
        tlpAction.Controls.Add(chkAccredited, 1, 5);
        tlpAction.Controls.Add(lblCapValidationX, 0, 6);
        tlpAction.Controls.Add(lblValidation, 1, 6);
        tlpAction.Controls.Add(flpButtons, 0, 7);
        tlpAction.Dock = DockStyle.Fill;
        tlpAction.Location = new Point(18, 10);
        tlpAction.Margin = new Padding(4);
        tlpAction.Name = "tlpAction";
        tlpAction.RowCount = 8;
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        tlpAction.Size = new Size(1272, 461);
        tlpAction.TabIndex = 0;
        // 
        // lblCapnrollment
        // 
        lblCapnrollment.Dock = DockStyle.Fill;
        lblCapnrollment.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapnrollment.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapnrollment.Location = new Point(1098, 0);
        lblCapnrollment.Margin = new Padding(4, 0, 4, 0);
        lblCapnrollment.Name = "lblCapnrollment";
        lblCapnrollment.Size = new Size(170, 55);
        lblCapnrollment.TabIndex = 0;
        lblCapnrollment.Text = "التسجيل المكتمل *";
        lblCapnrollment.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cbEnrollment
        // 
        cbEnrollment.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbEnrollment.BackColor = Color.White;
        tlpAction.SetColumnSpan(cbEnrollment, 3);
        cbEnrollment.DropDownStyle = ComboBoxStyle.DropDownList;
        cbEnrollment.FlatStyle = FlatStyle.Flat;
        cbEnrollment.Font = new Font("Segoe UI", 10F);
        cbEnrollment.ForeColor = Color.FromArgb(30, 41, 59);
        cbEnrollment.FormattingEnabled = true;
        cbEnrollment.Location = new Point(4, 12);
        cbEnrollment.Margin = new Padding(4);
        cbEnrollment.Name = "cbEnrollment";
        cbEnrollment.RightToLeft = RightToLeft.Yes;
        cbEnrollment.Size = new Size(1086, 31);
        cbEnrollment.TabIndex = 1;
        cbEnrollment.SelectedIndexChanged += cbEnrollment_SelectedIndexChanged;
        // 
        // lblCapAttendanceHintX
        // 
        lblCapAttendanceHintX.Dock = DockStyle.Fill;
        lblCapAttendanceHintX.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapAttendanceHintX.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapAttendanceHintX.Location = new Point(1098, 55);
        lblCapAttendanceHintX.Margin = new Padding(4, 0, 4, 0);
        lblCapAttendanceHintX.Name = "lblCapAttendanceHintX";
        lblCapAttendanceHintX.Size = new Size(170, 55);
        lblCapAttendanceHintX.TabIndex = 2;
        lblCapAttendanceHintX.Text = "ملاحظة الحضور";
        lblCapAttendanceHintX.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblAttendanceHint
        // 
        tlpAction.SetColumnSpan(lblAttendanceHint, 3);
        lblAttendanceHint.Dock = DockStyle.Fill;
        lblAttendanceHint.Font = new Font("Segoe UI", 10F);
        lblAttendanceHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblAttendanceHint.Location = new Point(4, 55);
        lblAttendanceHint.Margin = new Padding(4, 0, 4, 0);
        lblAttendanceHint.Name = "lblAttendanceHint";
        lblAttendanceHint.Size = new Size(1086, 55);
        lblAttendanceHint.TabIndex = 3;
        lblAttendanceHint.Text = "اختر المتدرب ثم التسجيل المكتمل.";
        lblAttendanceHint.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblCapCertNumber
        // 
        lblCapCertNumber.Dock = DockStyle.Fill;
        lblCapCertNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapCertNumber.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapCertNumber.Location = new Point(1098, 110);
        lblCapCertNumber.Margin = new Padding(4, 0, 4, 0);
        lblCapCertNumber.Name = "lblCapCertNumber";
        lblCapCertNumber.Size = new Size(170, 55);
        lblCapCertNumber.TabIndex = 4;
        lblCapCertNumber.Text = "رقم الشهادة *";
        lblCapCertNumber.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtCertNumber
        // 
        txtCertNumber.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtCertNumber.BackColor = Color.White;
        txtCertNumber.BorderStyle = BorderStyle.FixedSingle;
        txtCertNumber.Font = new Font("Segoe UI", 10F);
        txtCertNumber.ForeColor = Color.FromArgb(30, 41, 59);
        txtCertNumber.Location = new Point(641, 122);
        txtCertNumber.Margin = new Padding(4);
        txtCertNumber.MaxLength = 50;
        txtCertNumber.Name = "txtCertNumber";
        txtCertNumber.PlaceholderText = "أدخل رقم الشهادة";
        txtCertNumber.RightToLeft = RightToLeft.Yes;
        txtCertNumber.Size = new Size(449, 30);
        txtCertNumber.TabIndex = 5;
        txtCertNumber.TextAlign = HorizontalAlignment.Center;
        txtCertNumber.TextChanged += txtCertNumber_TextChanged;
        // 
        // lblCapIssueDate
        // 
        lblCapIssueDate.Dock = DockStyle.Fill;
        lblCapIssueDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapIssueDate.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapIssueDate.Location = new Point(463, 110);
        lblCapIssueDate.Margin = new Padding(4, 0, 4, 0);
        lblCapIssueDate.Name = "lblCapIssueDate";
        lblCapIssueDate.Size = new Size(170, 55);
        lblCapIssueDate.TabIndex = 6;
        lblCapIssueDate.Text = "تاريخ الإصدار *";
        lblCapIssueDate.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpIssueDate
        // 
        dtpIssueDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpIssueDate.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpIssueDate.CalendarTitleForeColor = Color.White;
        dtpIssueDate.Font = new Font("Segoe UI", 10F);
        dtpIssueDate.Format = DateTimePickerFormat.Short;
        dtpIssueDate.Location = new Point(4, 122);
        dtpIssueDate.Margin = new Padding(4);
        dtpIssueDate.Name = "dtpIssueDate";
        dtpIssueDate.Size = new Size(451, 30);
        dtpIssueDate.TabIndex = 7;
        dtpIssueDate.ValueChanged += dtpIssueDate_ValueChanged;
        // 
        // lblCapScore
        // 
        lblCapScore.Dock = DockStyle.Fill;
        lblCapScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapScore.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapScore.Location = new Point(1098, 165);
        lblCapScore.Margin = new Padding(4, 0, 4, 0);
        lblCapScore.Name = "lblCapScore";
        lblCapScore.Size = new Size(170, 55);
        lblCapScore.TabIndex = 8;
        lblCapScore.Text = "الدرجة (0 - 100) *";
        lblCapScore.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtScore
        // 
        txtScore.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtScore.BackColor = Color.White;
        txtScore.BorderStyle = BorderStyle.FixedSingle;
        txtScore.Font = new Font("Segoe UI", 10F);
        txtScore.ForeColor = Color.FromArgb(30, 41, 59);
        txtScore.Location = new Point(641, 177);
        txtScore.Margin = new Padding(4);
        txtScore.MaxLength = 6;
        txtScore.Name = "txtScore";
        txtScore.PlaceholderText = "أدخل الدرجة";
        txtScore.RightToLeft = RightToLeft.No;
        txtScore.Size = new Size(449, 30);
        txtScore.TabIndex = 9;
        txtScore.TextAlign = HorizontalAlignment.Center;
        txtScore.TextChanged += txtScore_TextChanged;
        // 
        // lblCapGrade
        // 
        lblCapGrade.Dock = DockStyle.Fill;
        lblCapGrade.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapGrade.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapGrade.Location = new Point(463, 165);
        lblCapGrade.Margin = new Padding(4, 0, 4, 0);
        lblCapGrade.Name = "lblCapGrade";
        lblCapGrade.Size = new Size(170, 55);
        lblCapGrade.TabIndex = 10;
        lblCapGrade.Text = "التقدير (تلقائي)";
        lblCapGrade.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtGrade
        // 
        txtGrade.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtGrade.BackColor = Color.FromArgb(241, 245, 249);
        txtGrade.BorderStyle = BorderStyle.FixedSingle;
        txtGrade.Font = new Font("Segoe UI", 10F);
        txtGrade.ForeColor = Color.FromArgb(30, 41, 59);
        txtGrade.Location = new Point(4, 177);
        txtGrade.Margin = new Padding(4);
        txtGrade.MaxLength = 50;
        txtGrade.Name = "txtGrade";
        txtGrade.PlaceholderText = "يُحسب من الدرجة";
        txtGrade.ReadOnly = true;
        txtGrade.RightToLeft = RightToLeft.Yes;
        txtGrade.Size = new Size(451, 30);
        txtGrade.TabIndex = 11;
        txtGrade.TextAlign = HorizontalAlignment.Center;
        // 
        // lblCapesult
        // 
        lblCapesult.Dock = DockStyle.Fill;
        lblCapesult.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapesult.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapesult.Location = new Point(1098, 220);
        lblCapesult.Margin = new Padding(4, 0, 4, 0);
        lblCapesult.Name = "lblCapesult";
        lblCapesult.Size = new Size(170, 55);
        lblCapesult.TabIndex = 12;
        lblCapesult.Text = "النتيجة (تلقائية)";
        lblCapesult.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cbResult
        // 
        cbResult.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbResult.BackColor = Color.White;
        cbResult.DropDownStyle = ComboBoxStyle.DropDownList;
        cbResult.Enabled = false;
        cbResult.FlatStyle = FlatStyle.Flat;
        cbResult.Font = new Font("Segoe UI", 10F);
        cbResult.ForeColor = Color.FromArgb(30, 41, 59);
        cbResult.FormattingEnabled = true;
        cbResult.Items.AddRange(new object[] { "Passed", "Failed" });
        cbResult.Location = new Point(641, 232);
        cbResult.Margin = new Padding(4);
        cbResult.Name = "cbResult";
        cbResult.RightToLeft = RightToLeft.Yes;
        cbResult.Size = new Size(449, 31);
        cbResult.TabIndex = 13;
        // 
        // lblCapAccreditation
        // 
        lblCapAccreditation.Dock = DockStyle.Fill;
        lblCapAccreditation.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapAccreditation.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapAccreditation.Location = new Point(463, 220);
        lblCapAccreditation.Margin = new Padding(4, 0, 4, 0);
        lblCapAccreditation.Name = "lblCapAccreditation";
        lblCapAccreditation.Size = new Size(170, 55);
        lblCapAccreditation.TabIndex = 14;
        lblCapAccreditation.Text = "تاريخ الاعتماد";
        lblCapAccreditation.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpAccreditation
        // 
        dtpAccreditation.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpAccreditation.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpAccreditation.CalendarTitleForeColor = Color.White;
        dtpAccreditation.Font = new Font("Segoe UI", 10F);
        dtpAccreditation.Format = DateTimePickerFormat.Short;
        dtpAccreditation.Location = new Point(4, 232);
        dtpAccreditation.Margin = new Padding(4);
        dtpAccreditation.Name = "dtpAccreditation";
        dtpAccreditation.Size = new Size(451, 30);
        dtpAccreditation.TabIndex = 15;
        dtpAccreditation.ValueChanged += dtpAccreditation_ValueChanged;
        // 
        // lblCapAccredited
        // 
        lblCapAccredited.Dock = DockStyle.Fill;
        lblCapAccredited.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapAccredited.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapAccredited.Location = new Point(1098, 275);
        lblCapAccredited.Margin = new Padding(4, 0, 4, 0);
        lblCapAccredited.Name = "lblCapAccredited";
        lblCapAccredited.Size = new Size(170, 55);
        lblCapAccredited.TabIndex = 16;
        lblCapAccredited.Text = "الاعتماد";
        lblCapAccredited.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chkAccredited
        // 
        tlpAction.SetColumnSpan(chkAccredited, 3);
        chkAccredited.Dock = DockStyle.Fill;
        chkAccredited.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        chkAccredited.ForeColor = Color.FromArgb(51, 65, 85);
        chkAccredited.Location = new Point(4, 279);
        chkAccredited.Margin = new Padding(4);
        chkAccredited.Name = "chkAccredited";
        chkAccredited.Size = new Size(1086, 47);
        chkAccredited.TabIndex = 17;
        chkAccredited.Text = "شهادة معتمدة ومصدقة";
        chkAccredited.UseVisualStyleBackColor = true;
        chkAccredited.CheckedChanged += chkAccredited_CheckedChanged;
        // 
        // lblCapValidationX
        // 
        lblCapValidationX.Dock = DockStyle.Fill;
        lblCapValidationX.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapValidationX.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapValidationX.Location = new Point(1098, 330);
        lblCapValidationX.Margin = new Padding(4, 0, 4, 0);
        lblCapValidationX.Name = "lblCapValidationX";
        lblCapValidationX.Size = new Size(170, 55);
        lblCapValidationX.TabIndex = 18;
        lblCapValidationX.Text = "التحقق";
        lblCapValidationX.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblValidation
        // 
        tlpAction.SetColumnSpan(lblValidation, 3);
        lblValidation.Dock = DockStyle.Fill;
        lblValidation.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblValidation.ForeColor = Color.FromArgb(100, 116, 139);
        lblValidation.Location = new Point(4, 330);
        lblValidation.Margin = new Padding(4, 0, 4, 0);
        lblValidation.Name = "lblValidation";
        lblValidation.Size = new Size(1086, 55);
        lblValidation.TabIndex = 19;
        lblValidation.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // flpButtons
        // 
        tlpAction.SetColumnSpan(flpButtons, 4);
        flpButtons.Controls.Add(btnIssue);
        flpButtons.Controls.Add(btnCancelEdit);
        flpButtons.Dock = DockStyle.Fill;
        flpButtons.Location = new Point(0, 385);
        flpButtons.Margin = new Padding(0);
        flpButtons.Name = "flpButtons";
        flpButtons.Size = new Size(1272, 76);
        flpButtons.TabIndex = 20;
        flpButtons.WrapContents = false;
        // 
        // btnIssue
        // 
        btnIssue.BackColor = Color.FromArgb(29, 78, 216);
        btnIssue.Cursor = Cursors.Hand;
        btnIssue.FlatAppearance.BorderSize = 0;
        btnIssue.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnIssue.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnIssue.FlatStyle = FlatStyle.Flat;
        btnIssue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnIssue.ForeColor = Color.White;
        btnIssue.Location = new Point(1029, 8);
        btnIssue.Margin = new Padding(5, 8, 5, 8);
        btnIssue.Name = "btnIssue";
        btnIssue.Size = new Size(238, 48);
        btnIssue.TabIndex = 0;
        btnIssue.Text = "إصدار الشهادة";
        btnIssue.UseVisualStyleBackColor = false;
        btnIssue.Click += btnIssue_Click;
        // 
        // btnCancelEdit
        // 
        btnCancelEdit.BackColor = Color.White;
        btnCancelEdit.CausesValidation = false;
        btnCancelEdit.Cursor = Cursors.Hand;
        btnCancelEdit.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancelEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        btnCancelEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnCancelEdit.FlatStyle = FlatStyle.Flat;
        btnCancelEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancelEdit.ForeColor = Color.FromArgb(51, 65, 85);
        btnCancelEdit.Location = new Point(781, 8);
        btnCancelEdit.Margin = new Padding(5, 8, 5, 8);
        btnCancelEdit.Name = "btnCancelEdit";
        btnCancelEdit.Size = new Size(238, 48);
        btnCancelEdit.TabIndex = 1;
        btnCancelEdit.Text = "إلغاء التعديل";
        btnCancelEdit.UseVisualStyleBackColor = false;
        btnCancelEdit.Visible = false;
        btnCancelEdit.Click += btnCancelEdit_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(226, 232, 240);
        pnlGrid.Controls.Add(dgvCertificates);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(22, 996);
        pnlGrid.Margin = new Padding(22, 15, 22, 10);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(1);
        pnlGrid.Size = new Size(1310, 1);
        pnlGrid.TabIndex = 3;
        // 
        // dgvCertificates
        // 
        dgvCertificates.AllowUserToAddRows = false;
        dgvCertificates.AllowUserToDeleteRows = false;
        dgvCertificates.AllowUserToResizeRows = false;
        dgvCertificates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCertificates.BackgroundColor = Color.White;
        dgvCertificates.BorderStyle = BorderStyle.None;
        dgvCertificates.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvCertificates.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvCertificates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvCertificates.ColumnHeadersHeight = 40;
        dgvCertificates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvCertificates.ContextMenuStrip = cmsCertificates;
        dgvCertificates.Dock = DockStyle.Fill;
        dgvCertificates.EnableHeadersVisualStyles = false;
        dgvCertificates.GridColor = Color.FromArgb(226, 232, 240);
        dgvCertificates.Location = new Point(1, 1);
        dgvCertificates.Margin = new Padding(4);
        dgvCertificates.MultiSelect = false;
        dgvCertificates.Name = "dgvCertificates";
        dgvCertificates.ReadOnly = true;
        dgvCertificates.RowHeadersVisible = false;
        dgvCertificates.RowHeadersWidth = 51;
        dgvCertificates.RowTemplate.Height = 34;
        dgvCertificates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCertificates.Size = new Size(1308, 0);
        dgvCertificates.TabIndex = 0;
        dgvCertificates.CellDoubleClick += dgvCertificates_CellDoubleClick;
        dgvCertificates.CellMouseDown += dgvCertificates_CellMouseDown;
        // 
        // cmsCertificates
        // 
        cmsCertificates.BackColor = Color.White;
        cmsCertificates.Font = new Font("Segoe UI", 10F);
        cmsCertificates.ForeColor = Color.FromArgb(51, 65, 85);
        cmsCertificates.ImageScalingSize = new Size(20, 20);
        cmsCertificates.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, deleteToolStripMenuItem });
        cmsCertificates.Name = "cmsCertificates";
        cmsCertificates.RightToLeft = RightToLeft.Yes;
        cmsCertificates.ShowImageMargin = false;
        cmsCertificates.Size = new Size(98, 60);
        // 
        // editToolStripMenuItem
        // 
        editToolStripMenuItem.Name = "editToolStripMenuItem";
        editToolStripMenuItem.Size = new Size(97, 28);
        editToolStripMenuItem.Text = "تعديل";
        editToolStripMenuItem.Click += editToolStripMenuItem_Click;
        // 
        // deleteToolStripMenuItem
        // 
        deleteToolStripMenuItem.ForeColor = Color.FromArgb(185, 28, 28);
        deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
        deleteToolStripMenuItem.Size = new Size(97, 28);
        deleteToolStripMenuItem.Text = "حذف";
        deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(241, 245, 249);
        pnlFooter.Controls.Add(tlpFooter);
        pnlFooter.Dock = DockStyle.Fill;
        pnlFooter.Location = new Point(0, 989);
        pnlFooter.Margin = new Padding(0);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(30, 0, 30, 0);
        pnlFooter.Size = new Size(1354, 75);
        pnlFooter.TabIndex = 4;
        // 
        // tlpFooter
        // 
        tlpFooter.ColumnCount = 2;
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 162F));
        tlpFooter.Controls.Add(lblRecords, 0, 0);
        tlpFooter.Controls.Add(btnClose, 1, 0);
        tlpFooter.Dock = DockStyle.Fill;
        tlpFooter.Location = new Point(30, 0);
        tlpFooter.Margin = new Padding(4);
        tlpFooter.Name = "tlpFooter";
        tlpFooter.RowCount = 1;
        tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFooter.Size = new Size(1294, 75);
        tlpFooter.TabIndex = 0;
        // 
        // lblRecords
        // 
        lblRecords.Dock = DockStyle.Fill;
        lblRecords.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblRecords.ForeColor = Color.FromArgb(51, 65, 85);
        lblRecords.Location = new Point(166, 0);
        lblRecords.Margin = new Padding(4, 0, 4, 0);
        lblRecords.Name = "lblRecords";
        lblRecords.Size = new Size(1124, 75);
        lblRecords.TabIndex = 0;
        lblRecords.Text = "عدد السجلات: 0";
        lblRecords.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnClose
        // 
        btnClose.BackColor = Color.White;
        btnClose.CausesValidation = false;
        btnClose.Cursor = Cursors.Hand;
        btnClose.Dock = DockStyle.Fill;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.FromArgb(51, 65, 85);
        btnClose.Location = new Point(8, 11);
        btnClose.Margin = new Padding(8, 11, 8, 11);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(146, 53);
        btnClose.TabIndex = 1;
        btnClose.Text = "إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // frmIssueCertificate
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        AutoScrollMinSize = new Size(900, 1064);
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1375, 1025);
        Controls.Add(tlpMain);
        ForeColor = Color.FromArgb(51, 65, 85);
        Margin = new Padding(4);
        MinimumSize = new Size(1120, 738);
        Name = "frmIssueCertificate";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "إصدار الشهادات";
        Load += frmIssueCertificate_Load;
        tlpMain.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        tlpHeader.ResumeLayout(false);
        pnlCard.ResumeLayout(false);
        pnlAction.ResumeLayout(false);
        tlpAction.ResumeLayout(false);
        tlpAction.PerformLayout();
        flpButtons.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCertificates).EndInit();
        cmsCertificates.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        tlpFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
