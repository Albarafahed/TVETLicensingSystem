#nullable enable
namespace TVETLicensing.WinForms.Forms.Enrollments;

partial class frmManageEnrollments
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
    private Label lblCapnstituteProgram = null!;
    private ComboBox cbInstituteProgram = null!;
    private Label lblCapEnrollDate = null!;
    private DateTimePicker dtpEnrollDate = null!;
    private Label lblCaptatus = null!;
    private ComboBox cbStatus = null!;
    private Label lblCapHours = null!;
    private NumericUpDown nudHours = null!;
    private Label lblCapCompletion = null!;
    private DateTimePicker dtpCompletion = null!;
    private Label lblCapWithdrawn = null!;
    private DateTimePicker dtpWithdrawn = null!;
    private Label lblCapWithdrawalReason = null!;
    private TextBox txtWithdrawalReason = null!;
    private FlowLayoutPanel flpButtons = null!;
    private Button btnEnroll = null!;
    private Button btnCancelEdit = null!;
    private Panel pnlGrid = null!;
    private DataGridView dgvEnrollments = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colTrainee = null!;
    private DataGridViewTextBoxColumn colInstitute = null!;
    private DataGridViewTextBoxColumn colProgram = null!;
    private DataGridViewTextBoxColumn colEnroll = null!;
    private DataGridViewTextBoxColumn colComplete = null!;
    private DataGridViewTextBoxColumn colHours = null!;
    private DataGridViewTextBoxColumn colStatus = null!;
    private DataGridViewTextBoxColumn colWithdrawn = null!;
    private DataGridViewTextBoxColumn colReason = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblRecords = null!;
    private Button btnClose = null!;
    private ContextMenuStrip cmsEnrollments = null!;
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
        tlpMain = new TableLayoutPanel();
        pnlHeader = new Panel();
        tlpHeader = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlCard = new Panel();
        ctrlTraineeCardWithFilter1 = new TVETLicensing.WinForms.Controls.ctrlTraineeCardWithFilter();
        pnlAction = new Panel();
        tlpAction = new TableLayoutPanel();
        lblCapnstituteProgram = new Label();
        cbInstituteProgram = new ComboBox();
        lblCapEnrollDate = new Label();
        dtpEnrollDate = new DateTimePicker();
        lblCaptatus = new Label();
        cbStatus = new ComboBox();
        lblCapHours = new Label();
        nudHours = new NumericUpDown();
        lblCapCompletion = new Label();
        dtpCompletion = new DateTimePicker();
        lblCapWithdrawn = new Label();
        dtpWithdrawn = new DateTimePicker();
        lblCapWithdrawalReason = new Label();
        txtWithdrawalReason = new TextBox();
        flpButtons = new FlowLayoutPanel();
        btnEnroll = new Button();
        btnCancelEdit = new Button();
        pnlGrid = new Panel();
        dgvEnrollments = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colTrainee = new DataGridViewTextBoxColumn();
        colInstitute = new DataGridViewTextBoxColumn();
        colProgram = new DataGridViewTextBoxColumn();
        colEnroll = new DataGridViewTextBoxColumn();
        colComplete = new DataGridViewTextBoxColumn();
        colHours = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colWithdrawn = new DataGridViewTextBoxColumn();
        colReason = new DataGridViewTextBoxColumn();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblRecords = new Label();
        btnClose = new Button();
        cmsEnrollments = new ContextMenuStrip(components);
        editToolStripMenuItem = new ToolStripMenuItem();
        deleteToolStripMenuItem = new ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)nudHours).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvEnrollments).BeginInit();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        pnlAction.SuspendLayout();
        tlpAction.SuspendLayout();
        flpButtons.SuspendLayout();
        pnlGrid.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpFooter.SuspendLayout();
        cmsEnrollments.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 5;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 302F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 266F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        tlpMain.BackColor = Color.FromArgb(248, 250, 252);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Margin = new Padding(0, 0, 0, 0);
        tlpMain.TabIndex = 0;
        tlpMain.Controls.Add(pnlHeader, 0, 0);
        tlpMain.Controls.Add(pnlCard, 0, 1);
        tlpMain.Controls.Add(pnlAction, 0, 2);
        tlpMain.Controls.Add(pnlGrid, 0, 3);
        tlpMain.Controls.Add(pnlFooter, 0, 4);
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
        tlpHeader.RowCount = 2;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.TabIndex = 0;
        tlpHeader.Controls.Add(lblTitle, 0, 0);
        tlpHeader.Controls.Add(lblSubtitle, 0, 1);
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = false;
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Text = "التسجيل في البرامج التدريبية";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        lblTitle.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Text = "تسجيل المتدربين في البرامج المرخصة للمعاهد ومتابعة حالتهم";
        lblSubtitle.TextAlign = ContentAlignment.TopLeft;
        lblSubtitle.TabIndex = 1;
        // 
        // pnlCard
        // 
        pnlCard.Dock = DockStyle.Fill;
        pnlCard.Margin = new Padding(18, 12, 18, 0);
        pnlCard.BackColor = Color.FromArgb(248, 250, 252);
        pnlCard.TabIndex = 1;
        pnlCard.Controls.Add(ctrlTraineeCardWithFilter1);
        // 
        // ctrlTraineeCardWithFilter1
        // 
        ctrlTraineeCardWithFilter1.Dock = DockStyle.Fill;
        ctrlTraineeCardWithFilter1.Margin = new Padding(0, 0, 0, 0);
        ctrlTraineeCardWithFilter1.TabIndex = 0;
        // 
        // pnlAction
        // 
        pnlAction.BackColor = Color.White;
        pnlAction.BorderStyle = BorderStyle.FixedSingle;
        pnlAction.Dock = DockStyle.Fill;
        pnlAction.Margin = new Padding(18, 12, 18, 0);
        pnlAction.Padding = new Padding(14, 8, 14, 8);
        pnlAction.TabIndex = 2;
        pnlAction.Controls.Add(tlpAction);
        // 
        // tlpAction
        // 
        tlpAction.ColumnCount = 4;
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        tlpAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpAction.RowCount = 5;
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        tlpAction.Dock = DockStyle.Fill;
        tlpAction.TabIndex = 0;
        tlpAction.Controls.Add(lblCapnstituteProgram, 0, 0);
        tlpAction.Controls.Add(cbInstituteProgram, 1, 0);
        tlpAction.SetColumnSpan(cbInstituteProgram, 3);
        tlpAction.Controls.Add(lblCapEnrollDate, 0, 1);
        tlpAction.Controls.Add(dtpEnrollDate, 1, 1);
        tlpAction.Controls.Add(lblCaptatus, 2, 1);
        tlpAction.Controls.Add(cbStatus, 3, 1);
        tlpAction.Controls.Add(lblCapHours, 0, 2);
        tlpAction.Controls.Add(nudHours, 1, 2);
        tlpAction.Controls.Add(lblCapCompletion, 2, 2);
        tlpAction.Controls.Add(dtpCompletion, 3, 2);
        tlpAction.Controls.Add(lblCapWithdrawn, 0, 3);
        tlpAction.Controls.Add(dtpWithdrawn, 1, 3);
        tlpAction.Controls.Add(lblCapWithdrawalReason, 2, 3);
        tlpAction.Controls.Add(txtWithdrawalReason, 3, 3);
        tlpAction.Controls.Add(flpButtons, 0, 4);
        tlpAction.SetColumnSpan(flpButtons, 4);
        // 
        // lblCapnstituteProgram
        // 
        lblCapnstituteProgram.AutoSize = false;
        lblCapnstituteProgram.Dock = DockStyle.Fill;
        lblCapnstituteProgram.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapnstituteProgram.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapnstituteProgram.Text = "البرنامج المرخص *";
        lblCapnstituteProgram.TextAlign = ContentAlignment.MiddleLeft;
        lblCapnstituteProgram.TabIndex = 0;
        // 
        // cbInstituteProgram
        // 
        cbInstituteProgram.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbInstituteProgram.BackColor = Color.White;
        cbInstituteProgram.DropDownStyle = ComboBoxStyle.DropDownList;
        cbInstituteProgram.FlatStyle = FlatStyle.Flat;
        cbInstituteProgram.Font = new Font("Segoe UI", 10F);
        cbInstituteProgram.ForeColor = Color.FromArgb(30, 41, 59);
        cbInstituteProgram.FormattingEnabled = true;
        cbInstituteProgram.Margin = new Padding(3, 3, 3, 3);
        cbInstituteProgram.RightToLeft = RightToLeft.Yes;
        cbInstituteProgram.TabIndex = 1;
        // 
        // lblCapEnrollDate
        // 
        lblCapEnrollDate.AutoSize = false;
        lblCapEnrollDate.Dock = DockStyle.Fill;
        lblCapEnrollDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapEnrollDate.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapEnrollDate.Text = "تاريخ التسجيل *";
        lblCapEnrollDate.TextAlign = ContentAlignment.MiddleLeft;
        lblCapEnrollDate.TabIndex = 2;
        // 
        // dtpEnrollDate
        // 
        dtpEnrollDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpEnrollDate.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpEnrollDate.CalendarTitleForeColor = Color.White;
        dtpEnrollDate.Font = new Font("Segoe UI", 10F);
        dtpEnrollDate.Format = DateTimePickerFormat.Short;
        dtpEnrollDate.Margin = new Padding(3, 3, 3, 3);
        dtpEnrollDate.TabIndex = 3;
        // 
        // lblCaptatus
        // 
        lblCaptatus.AutoSize = false;
        lblCaptatus.Dock = DockStyle.Fill;
        lblCaptatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCaptatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblCaptatus.Text = "الحالة *";
        lblCaptatus.TextAlign = ContentAlignment.MiddleLeft;
        lblCaptatus.TabIndex = 4;
        // 
        // cbStatus
        // 
        cbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbStatus.BackColor = Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.FlatStyle = FlatStyle.Flat;
        cbStatus.Font = new Font("Segoe UI", 10F);
        cbStatus.ForeColor = Color.FromArgb(30, 41, 59);
        cbStatus.FormattingEnabled = true;
        cbStatus.Margin = new Padding(3, 3, 3, 3);
        cbStatus.RightToLeft = RightToLeft.Yes;
        cbStatus.TabIndex = 5;
        cbStatus.Items.AddRange(new object[] { "Active", "Completed", "Withdrawn" });
        cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
        // 
        // lblCapHours
        // 
        lblCapHours.AutoSize = false;
        lblCapHours.Dock = DockStyle.Fill;
        lblCapHours.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapHours.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapHours.Text = "ساعات الحضور";
        lblCapHours.TextAlign = ContentAlignment.MiddleLeft;
        lblCapHours.TabIndex = 6;
        // 
        // nudHours
        // 
        nudHours.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudHours.BackColor = Color.White;
        nudHours.BorderStyle = BorderStyle.FixedSingle;
        nudHours.DecimalPlaces = 0;
        nudHours.Font = new Font("Segoe UI", 10F);
        nudHours.ForeColor = Color.FromArgb(30, 41, 59);
        nudHours.Increment = 1M;
        nudHours.Margin = new Padding(3, 3, 3, 3);
        nudHours.Maximum = 100000M;
        nudHours.Minimum = 0M;
        nudHours.TextAlign = HorizontalAlignment.Center;
        nudHours.TabIndex = 7;
        // 
        // lblCapCompletion
        // 
        lblCapCompletion.AutoSize = false;
        lblCapCompletion.Dock = DockStyle.Fill;
        lblCapCompletion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapCompletion.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapCompletion.Text = "تاريخ الإكمال";
        lblCapCompletion.TextAlign = ContentAlignment.MiddleLeft;
        lblCapCompletion.TabIndex = 8;
        // 
        // dtpCompletion
        // 
        dtpCompletion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpCompletion.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpCompletion.CalendarTitleForeColor = Color.White;
        dtpCompletion.Font = new Font("Segoe UI", 10F);
        dtpCompletion.Format = DateTimePickerFormat.Short;
        dtpCompletion.Margin = new Padding(3, 3, 3, 3);
        dtpCompletion.TabIndex = 9;
        // 
        // lblCapWithdrawn
        // 
        lblCapWithdrawn.AutoSize = false;
        lblCapWithdrawn.Dock = DockStyle.Fill;
        lblCapWithdrawn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapWithdrawn.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapWithdrawn.Text = "تاريخ الانسحاب";
        lblCapWithdrawn.TextAlign = ContentAlignment.MiddleLeft;
        lblCapWithdrawn.TabIndex = 10;
        // 
        // dtpWithdrawn
        // 
        dtpWithdrawn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpWithdrawn.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpWithdrawn.CalendarTitleForeColor = Color.White;
        dtpWithdrawn.Font = new Font("Segoe UI", 10F);
        dtpWithdrawn.Format = DateTimePickerFormat.Short;
        dtpWithdrawn.Margin = new Padding(3, 3, 3, 3);
        dtpWithdrawn.TabIndex = 11;
        // 
        // lblCapWithdrawalReason
        // 
        lblCapWithdrawalReason.AutoSize = false;
        lblCapWithdrawalReason.Dock = DockStyle.Fill;
        lblCapWithdrawalReason.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapWithdrawalReason.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapWithdrawalReason.Text = "سبب الانسحاب";
        lblCapWithdrawalReason.TextAlign = ContentAlignment.MiddleLeft;
        lblCapWithdrawalReason.TabIndex = 12;
        // 
        // txtWithdrawalReason
        // 
        txtWithdrawalReason.BackColor = Color.White;
        txtWithdrawalReason.BorderStyle = BorderStyle.FixedSingle;
        txtWithdrawalReason.Font = new Font("Segoe UI", 10F);
        txtWithdrawalReason.ForeColor = Color.FromArgb(30, 41, 59);
        txtWithdrawalReason.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtWithdrawalReason.Margin = new Padding(3, 3, 3, 3);
        txtWithdrawalReason.MaxLength = 250;
        txtWithdrawalReason.PlaceholderText = "مطلوب عند الانسحاب";
        txtWithdrawalReason.RightToLeft = RightToLeft.Yes;
        txtWithdrawalReason.TextAlign = HorizontalAlignment.Center;
        txtWithdrawalReason.TabIndex = 13;
        // 
        // flpButtons
        // 
        flpButtons.Dock = DockStyle.Fill;
        flpButtons.Margin = new Padding(0, 0, 0, 0);
        flpButtons.WrapContents = false;
        flpButtons.TabIndex = 14;
        flpButtons.Controls.Add(btnEnroll);
        flpButtons.Controls.Add(btnCancelEdit);
        // 
        // btnEnroll
        // 
        btnEnroll.Margin = new Padding(4, 6, 4, 6);
        btnEnroll.Size = new Size(190, 38);
        btnEnroll.BackColor = Color.FromArgb(29, 78, 216);
        btnEnroll.FlatAppearance.BorderSize = 0;
        btnEnroll.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnEnroll.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnEnroll.ForeColor = Color.White;
        btnEnroll.Cursor = Cursors.Hand;
        btnEnroll.FlatStyle = FlatStyle.Flat;
        btnEnroll.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEnroll.Text = "تسجيل";
        btnEnroll.UseVisualStyleBackColor = false;
        btnEnroll.TabIndex = 0;
        btnEnroll.Click += btnEnroll_Click;
        // 
        // btnCancelEdit
        // 
        btnCancelEdit.Margin = new Padding(4, 6, 4, 6);
        btnCancelEdit.Size = new Size(190, 38);
        btnCancelEdit.BackColor = Color.White;
        btnCancelEdit.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancelEdit.FlatAppearance.BorderSize = 1;
        btnCancelEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnCancelEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        btnCancelEdit.ForeColor = Color.FromArgb(51, 65, 85);
        btnCancelEdit.CausesValidation = false;
        btnCancelEdit.Cursor = Cursors.Hand;
        btnCancelEdit.FlatStyle = FlatStyle.Flat;
        btnCancelEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancelEdit.Text = "إلغاء التعديل";
        btnCancelEdit.UseVisualStyleBackColor = false;
        btnCancelEdit.Visible = false;
        btnCancelEdit.TabIndex = 1;
        btnCancelEdit.Click += btnCancelEdit_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(226, 232, 240);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Margin = new Padding(18, 12, 18, 8);
        pnlGrid.Padding = new Padding(1, 1, 1, 1);
        pnlGrid.TabIndex = 3;
        pnlGrid.Controls.Add(dgvEnrollments);
        // 
        // dgvEnrollments
        // 
        dgvEnrollments.AllowUserToAddRows = false;
        dgvEnrollments.AllowUserToDeleteRows = false;
        dgvEnrollments.AllowUserToResizeRows = false;
        dgvEnrollments.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvEnrollments.AutoGenerateColumns = false;
        dgvEnrollments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvEnrollments.BackgroundColor = Color.White;
        dgvEnrollments.BorderStyle = BorderStyle.None;
        dgvEnrollments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvEnrollments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvEnrollments.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(23, 63, 115), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(23, 63, 115), SelectionForeColor = Color.White, WrapMode = DataGridViewTriState.False };
        dgvEnrollments.ColumnHeadersHeight = 40;
        dgvEnrollments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvEnrollments.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvEnrollments.Dock = DockStyle.Fill;
        dgvEnrollments.EnableHeadersVisualStyles = false;
        dgvEnrollments.GridColor = Color.FromArgb(226, 232, 240);
        dgvEnrollments.MultiSelect = false;
        dgvEnrollments.ReadOnly = true;
        dgvEnrollments.RowHeadersVisible = false;
        dgvEnrollments.RowHeadersWidth = 51;
        dgvEnrollments.RowTemplate.Height = 34;
        dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEnrollments.ContextMenuStrip = cmsEnrollments;
        dgvEnrollments.TabIndex = 0;
        dgvEnrollments.Columns.AddRange(new DataGridViewColumn[] { colId, colTrainee, colInstitute, colProgram, colEnroll, colComplete, colHours, colStatus, colWithdrawn, colReason });
        dgvEnrollments.CellMouseDown += dgvEnrollments_CellMouseDown;
        dgvEnrollments.CellDoubleClick += dgvEnrollments_CellDoubleClick;
        // 
        // colId
        // 
        colId.DataPropertyName = "EnrollmentId";
        colId.FillWeight = 30F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 80;
        colId.Name = "colId";
        colId.ReadOnly = true;
        // 
        // colTrainee
        // 
        colTrainee.DataPropertyName = "TraineeName";
        colTrainee.FillWeight = 80F;
        colTrainee.HeaderText = "المتدرب";
        colTrainee.MinimumWidth = 80;
        colTrainee.Name = "colTrainee";
        colTrainee.ReadOnly = true;
        // 
        // colInstitute
        // 
        colInstitute.DataPropertyName = "InstituteName";
        colInstitute.FillWeight = 80F;
        colInstitute.HeaderText = "المعهد";
        colInstitute.MinimumWidth = 80;
        colInstitute.Name = "colInstitute";
        colInstitute.ReadOnly = true;
        // 
        // colProgram
        // 
        colProgram.DataPropertyName = "ProgramName";
        colProgram.FillWeight = 80F;
        colProgram.HeaderText = "البرنامج";
        colProgram.MinimumWidth = 80;
        colProgram.Name = "colProgram";
        colProgram.ReadOnly = true;
        // 
        // colEnroll
        // 
        colEnroll.DataPropertyName = "EnrollmentDate";
        colEnroll.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colEnroll.FillWeight = 55F;
        colEnroll.HeaderText = "تاريخ التسجيل";
        colEnroll.MinimumWidth = 80;
        colEnroll.Name = "colEnroll";
        colEnroll.ReadOnly = true;
        // 
        // colComplete
        // 
        colComplete.DataPropertyName = "CompletionDate";
        colComplete.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colComplete.FillWeight = 55F;
        colComplete.HeaderText = "تاريخ الإكمال";
        colComplete.MinimumWidth = 80;
        colComplete.Name = "colComplete";
        colComplete.ReadOnly = true;
        // 
        // colHours
        // 
        colHours.DataPropertyName = "AttendedHours";
        colHours.FillWeight = 45F;
        colHours.HeaderText = "ساعات الحضور";
        colHours.MinimumWidth = 80;
        colHours.Name = "colHours";
        colHours.ReadOnly = true;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "Status";
        colStatus.FillWeight = 50F;
        colStatus.HeaderText = "الحالة";
        colStatus.MinimumWidth = 80;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        // 
        // colWithdrawn
        // 
        colWithdrawn.DataPropertyName = "WithdrawnDate";
        colWithdrawn.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colWithdrawn.FillWeight = 55F;
        colWithdrawn.HeaderText = "تاريخ الانسحاب";
        colWithdrawn.MinimumWidth = 80;
        colWithdrawn.Name = "colWithdrawn";
        colWithdrawn.ReadOnly = true;
        // 
        // colReason
        // 
        colReason.DataPropertyName = "WithdrawalReason";
        colReason.FillWeight = 70F;
        colReason.HeaderText = "سبب الانسحاب";
        colReason.MinimumWidth = 80;
        colReason.Name = "colReason";
        colReason.ReadOnly = true;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(241, 245, 249);
        pnlFooter.Dock = DockStyle.Fill;
        pnlFooter.Margin = new Padding(0, 0, 0, 0);
        pnlFooter.Padding = new Padding(24, 0, 24, 0);
        pnlFooter.TabIndex = 4;
        pnlFooter.Controls.Add(tlpFooter);
        // 
        // tlpFooter
        // 
        tlpFooter.ColumnCount = 2;
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpFooter.RowCount = 1;
        tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFooter.Dock = DockStyle.Fill;
        tlpFooter.TabIndex = 0;
        tlpFooter.Controls.Add(lblRecords, 0, 0);
        tlpFooter.Controls.Add(btnClose, 1, 0);
        // 
        // lblRecords
        // 
        lblRecords.AutoSize = false;
        lblRecords.Dock = DockStyle.Fill;
        lblRecords.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblRecords.ForeColor = Color.FromArgb(51, 65, 85);
        lblRecords.Text = "عدد السجلات: 0";
        lblRecords.TextAlign = ContentAlignment.MiddleLeft;
        lblRecords.TabIndex = 0;
        // 
        // btnClose
        // 
        btnClose.Dock = DockStyle.Fill;
        btnClose.Margin = new Padding(6, 9, 6, 9);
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
        // cmsEnrollments
        // 
        cmsEnrollments.BackColor = Color.White;
        cmsEnrollments.Font = new Font("Segoe UI", 10F);
        cmsEnrollments.ForeColor = Color.FromArgb(51, 65, 85);
        cmsEnrollments.RightToLeft = RightToLeft.Yes;
        cmsEnrollments.ShowImageMargin = false;
        cmsEnrollments.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, deleteToolStripMenuItem });
        // 
        // editToolStripMenuItem
        // 
        editToolStripMenuItem.Text = "تعديل";
        editToolStripMenuItem.Click += editToolStripMenuItem_Click;
        // 
        // deleteToolStripMenuItem
        // 
        deleteToolStripMenuItem.ForeColor = Color.FromArgb(185, 28, 28);
        deleteToolStripMenuItem.Text = "حذف";
        deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
        // 
        // frmManageEnrollments
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1100, 820);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 600);
        Name = "frmManageEnrollments";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "التسجيل في البرامج";
        AutoScroll = true;
        AutoScrollMinSize = new Size(900, 932);
        Controls.Add(tlpMain);
        Load += frmManageEnrollments_Load;
        cmsEnrollments.ResumeLayout(false);
        cmsEnrollments.PerformLayout();
        tlpFooter.ResumeLayout(false);
        tlpFooter.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        pnlGrid.ResumeLayout(false);
        pnlGrid.PerformLayout();
        flpButtons.ResumeLayout(false);
        flpButtons.PerformLayout();
        tlpAction.ResumeLayout(false);
        tlpAction.PerformLayout();
        pnlAction.ResumeLayout(false);
        pnlAction.PerformLayout();
        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        tlpHeader.ResumeLayout(false);
        tlpHeader.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudHours).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvEnrollments).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
