#nullable enable
namespace TVETLicensing.WinForms.Forms.FeeBonds;

partial class frmManageFeeBonds
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlCard = null!;
    private TVETLicensing.WinForms.Controls.ctrlInstituteCardWithFilter ctrlInstituteCardWithFilter1 = null!;
    private Panel pnlAction = null!;
    private TableLayoutPanel tlpAction = null!;
    private Label lblCaprograms = null!;
    private ComboBox cbPrograms = null!;
    private Label lblCapBondNo = null!;
    private TextBox txtBondNo = null!;
    private Label lblCapBondDate = null!;
    private DateTimePicker dtpBondDate = null!;
    private Label lblCapAmount = null!;
    private NumericUpDown nudAmount = null!;
    private Label lblCapDescription = null!;
    private TextBox txtDescription = null!;
    private FlowLayoutPanel flpButtons = null!;
    private Button btnAddBond = null!;
    private Button btnCancelEdit = null!;
    private Panel pnlGrid = null!;
    private DataGridView dgvBonds = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colNumber = null!;
    private DataGridViewTextBoxColumn colInstitute = null!;
    private DataGridViewTextBoxColumn colProgram = null!;
    private DataGridViewTextBoxColumn colDate = null!;
    private DataGridViewTextBoxColumn colAmount = null!;
    private DataGridViewTextBoxColumn colDesc = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblRecords = null!;
    private Button btnClose = null!;
    private ContextMenuStrip cmsBonds = null!;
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
        ctrlInstituteCardWithFilter1 = new TVETLicensing.WinForms.Controls.ctrlInstituteCardWithFilter();
        pnlAction = new Panel();
        tlpAction = new TableLayoutPanel();
        lblCaprograms = new Label();
        cbPrograms = new ComboBox();
        lblCapBondNo = new Label();
        txtBondNo = new TextBox();
        lblCapBondDate = new Label();
        dtpBondDate = new DateTimePicker();
        lblCapAmount = new Label();
        nudAmount = new NumericUpDown();
        lblCapDescription = new Label();
        txtDescription = new TextBox();
        flpButtons = new FlowLayoutPanel();
        btnAddBond = new Button();
        btnCancelEdit = new Button();
        pnlGrid = new Panel();
        dgvBonds = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colNumber = new DataGridViewTextBoxColumn();
        colInstitute = new DataGridViewTextBoxColumn();
        colProgram = new DataGridViewTextBoxColumn();
        colDate = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colDesc = new DataGridViewTextBoxColumn();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblRecords = new Label();
        btnClose = new Button();
        cmsBonds = new ContextMenuStrip(components);
        editToolStripMenuItem = new ToolStripMenuItem();
        deleteToolStripMenuItem = new ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvBonds).BeginInit();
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
        cmsBonds.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 5;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 302F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 222F));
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
        lblTitle.Text = "سجل التحصيل";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        lblTitle.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Text = "تسجيل سندات تحصيل الرسوم لبرامج المعاهد ومتابعتها";
        lblSubtitle.TextAlign = ContentAlignment.TopLeft;
        lblSubtitle.TabIndex = 1;
        // 
        // pnlCard
        // 
        pnlCard.Dock = DockStyle.Fill;
        pnlCard.Margin = new Padding(18, 12, 18, 0);
        pnlCard.BackColor = Color.FromArgb(248, 250, 252);
        pnlCard.TabIndex = 1;
        pnlCard.Controls.Add(ctrlInstituteCardWithFilter1);
        // 
        // ctrlInstituteCardWithFilter1
        // 
        ctrlInstituteCardWithFilter1.Dock = DockStyle.Fill;
        ctrlInstituteCardWithFilter1.Margin = new Padding(0, 0, 0, 0);
        ctrlInstituteCardWithFilter1.TabIndex = 0;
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
        tlpAction.RowCount = 4;
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpAction.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        tlpAction.Dock = DockStyle.Fill;
        tlpAction.TabIndex = 0;
        tlpAction.Controls.Add(lblCaprograms, 0, 0);
        tlpAction.Controls.Add(cbPrograms, 1, 0);
        tlpAction.SetColumnSpan(cbPrograms, 3);
        tlpAction.Controls.Add(lblCapBondNo, 0, 1);
        tlpAction.Controls.Add(txtBondNo, 1, 1);
        tlpAction.Controls.Add(lblCapBondDate, 2, 1);
        tlpAction.Controls.Add(dtpBondDate, 3, 1);
        tlpAction.Controls.Add(lblCapAmount, 0, 2);
        tlpAction.Controls.Add(nudAmount, 1, 2);
        tlpAction.Controls.Add(lblCapDescription, 2, 2);
        tlpAction.Controls.Add(txtDescription, 3, 2);
        tlpAction.Controls.Add(flpButtons, 0, 3);
        tlpAction.SetColumnSpan(flpButtons, 4);
        // 
        // lblCaprograms
        // 
        lblCaprograms.AutoSize = false;
        lblCaprograms.Dock = DockStyle.Fill;
        lblCaprograms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCaprograms.ForeColor = Color.FromArgb(51, 65, 85);
        lblCaprograms.Text = "البرنامج المرخص *";
        lblCaprograms.TextAlign = ContentAlignment.MiddleLeft;
        lblCaprograms.TabIndex = 0;
        // 
        // cbPrograms
        // 
        cbPrograms.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbPrograms.BackColor = Color.White;
        cbPrograms.DropDownStyle = ComboBoxStyle.DropDownList;
        cbPrograms.FlatStyle = FlatStyle.Flat;
        cbPrograms.Font = new Font("Segoe UI", 10F);
        cbPrograms.ForeColor = Color.FromArgb(30, 41, 59);
        cbPrograms.FormattingEnabled = true;
        cbPrograms.Margin = new Padding(3, 3, 3, 3);
        cbPrograms.RightToLeft = RightToLeft.Yes;
        cbPrograms.TabIndex = 1;
        // 
        // lblCapBondNo
        // 
        lblCapBondNo.AutoSize = false;
        lblCapBondNo.Dock = DockStyle.Fill;
        lblCapBondNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapBondNo.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapBondNo.Text = "رقم السند *";
        lblCapBondNo.TextAlign = ContentAlignment.MiddleLeft;
        lblCapBondNo.TabIndex = 2;
        // 
        // txtBondNo
        // 
        txtBondNo.BackColor = Color.White;
        txtBondNo.BorderStyle = BorderStyle.FixedSingle;
        txtBondNo.Font = new Font("Segoe UI", 10F);
        txtBondNo.ForeColor = Color.FromArgb(30, 41, 59);
        txtBondNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtBondNo.Margin = new Padding(3, 3, 3, 3);
        txtBondNo.MaxLength = 50;
        txtBondNo.PlaceholderText = "أدخل رقم السند";
        txtBondNo.RightToLeft = RightToLeft.Yes;
        txtBondNo.TextAlign = HorizontalAlignment.Center;
        txtBondNo.TabIndex = 3;
        // 
        // lblCapBondDate
        // 
        lblCapBondDate.AutoSize = false;
        lblCapBondDate.Dock = DockStyle.Fill;
        lblCapBondDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapBondDate.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapBondDate.Text = "تاريخ السند *";
        lblCapBondDate.TextAlign = ContentAlignment.MiddleLeft;
        lblCapBondDate.TabIndex = 4;
        // 
        // dtpBondDate
        // 
        dtpBondDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpBondDate.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpBondDate.CalendarTitleForeColor = Color.White;
        dtpBondDate.Font = new Font("Segoe UI", 10F);
        dtpBondDate.Format = DateTimePickerFormat.Short;
        dtpBondDate.Margin = new Padding(3, 3, 3, 3);
        dtpBondDate.TabIndex = 5;
        // 
        // lblCapAmount
        // 
        lblCapAmount.AutoSize = false;
        lblCapAmount.Dock = DockStyle.Fill;
        lblCapAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapAmount.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapAmount.Text = "المبلغ *";
        lblCapAmount.TextAlign = ContentAlignment.MiddleLeft;
        lblCapAmount.TabIndex = 6;
        // 
        // nudAmount
        // 
        nudAmount.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudAmount.BackColor = Color.White;
        nudAmount.BorderStyle = BorderStyle.FixedSingle;
        nudAmount.DecimalPlaces = 2;
        nudAmount.Font = new Font("Segoe UI", 10F);
        nudAmount.ForeColor = Color.FromArgb(30, 41, 59);
        nudAmount.Increment = 1M;
        nudAmount.Margin = new Padding(3, 3, 3, 3);
        nudAmount.Maximum = 100000000M;
        nudAmount.Minimum = 0.01M;
        nudAmount.TextAlign = HorizontalAlignment.Center;
        nudAmount.TabIndex = 7;
        // 
        // lblCapDescription
        // 
        lblCapDescription.AutoSize = false;
        lblCapDescription.Dock = DockStyle.Fill;
        lblCapDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapDescription.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapDescription.Text = "الوصف";
        lblCapDescription.TextAlign = ContentAlignment.MiddleLeft;
        lblCapDescription.TabIndex = 8;
        // 
        // txtDescription
        // 
        txtDescription.BackColor = Color.White;
        txtDescription.BorderStyle = BorderStyle.FixedSingle;
        txtDescription.Font = new Font("Segoe UI", 10F);
        txtDescription.ForeColor = Color.FromArgb(30, 41, 59);
        txtDescription.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtDescription.Margin = new Padding(3, 3, 3, 3);
        txtDescription.MaxLength = 300;
        txtDescription.PlaceholderText = "اختياري";
        txtDescription.RightToLeft = RightToLeft.Yes;
        txtDescription.TextAlign = HorizontalAlignment.Center;
        txtDescription.TabIndex = 9;
        // 
        // flpButtons
        // 
        flpButtons.Dock = DockStyle.Fill;
        flpButtons.Margin = new Padding(0, 0, 0, 0);
        flpButtons.WrapContents = false;
        flpButtons.TabIndex = 10;
        flpButtons.Controls.Add(btnAddBond);
        flpButtons.Controls.Add(btnCancelEdit);
        // 
        // btnAddBond
        // 
        btnAddBond.Margin = new Padding(4, 6, 4, 6);
        btnAddBond.Size = new Size(190, 38);
        btnAddBond.BackColor = Color.FromArgb(29, 78, 216);
        btnAddBond.FlatAppearance.BorderSize = 0;
        btnAddBond.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnAddBond.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnAddBond.ForeColor = Color.White;
        btnAddBond.Cursor = Cursors.Hand;
        btnAddBond.FlatStyle = FlatStyle.Flat;
        btnAddBond.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddBond.Text = "تسجيل السند";
        btnAddBond.UseVisualStyleBackColor = false;
        btnAddBond.TabIndex = 0;
        btnAddBond.Click += btnAddBond_Click;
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
        pnlGrid.Controls.Add(dgvBonds);
        // 
        // dgvBonds
        // 
        dgvBonds.AllowUserToAddRows = false;
        dgvBonds.AllowUserToDeleteRows = false;
        dgvBonds.AllowUserToResizeRows = false;
        dgvBonds.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvBonds.AutoGenerateColumns = false;
        dgvBonds.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBonds.BackgroundColor = Color.White;
        dgvBonds.BorderStyle = BorderStyle.None;
        dgvBonds.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvBonds.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvBonds.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(23, 63, 115), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(23, 63, 115), SelectionForeColor = Color.White, WrapMode = DataGridViewTriState.False };
        dgvBonds.ColumnHeadersHeight = 40;
        dgvBonds.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvBonds.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvBonds.Dock = DockStyle.Fill;
        dgvBonds.EnableHeadersVisualStyles = false;
        dgvBonds.GridColor = Color.FromArgb(226, 232, 240);
        dgvBonds.MultiSelect = false;
        dgvBonds.ReadOnly = true;
        dgvBonds.RowHeadersVisible = false;
        dgvBonds.RowHeadersWidth = 51;
        dgvBonds.RowTemplate.Height = 34;
        dgvBonds.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBonds.ContextMenuStrip = cmsBonds;
        dgvBonds.TabIndex = 0;
        dgvBonds.Columns.AddRange(new DataGridViewColumn[] { colId, colNumber, colInstitute, colProgram, colDate, colAmount, colDesc });
        dgvBonds.CellMouseDown += dgvBonds_CellMouseDown;
        dgvBonds.CellDoubleClick += dgvBonds_CellDoubleClick;
        // 
        // colId
        // 
        colId.DataPropertyName = "FeeBondId";
        colId.FillWeight = 30F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 80;
        colId.Name = "colId";
        colId.ReadOnly = true;
        // 
        // colNumber
        // 
        colNumber.DataPropertyName = "BondNumber";
        colNumber.FillWeight = 55F;
        colNumber.HeaderText = "رقم السند";
        colNumber.MinimumWidth = 80;
        colNumber.Name = "colNumber";
        colNumber.ReadOnly = true;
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
        // colDate
        // 
        colDate.DataPropertyName = "BondDate";
        colDate.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colDate.FillWeight = 55F;
        colDate.HeaderText = "التاريخ";
        colDate.MinimumWidth = 80;
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        // 
        // colAmount
        // 
        colAmount.DataPropertyName = "Amount";
        colAmount.DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" };
        colAmount.FillWeight = 50F;
        colAmount.HeaderText = "المبلغ";
        colAmount.MinimumWidth = 80;
        colAmount.Name = "colAmount";
        colAmount.ReadOnly = true;
        // 
        // colDesc
        // 
        colDesc.DataPropertyName = "Description";
        colDesc.FillWeight = 90F;
        colDesc.HeaderText = "الوصف";
        colDesc.MinimumWidth = 80;
        colDesc.Name = "colDesc";
        colDesc.ReadOnly = true;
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
        // cmsBonds
        // 
        cmsBonds.BackColor = Color.White;
        cmsBonds.Font = new Font("Segoe UI", 10F);
        cmsBonds.ForeColor = Color.FromArgb(51, 65, 85);
        cmsBonds.RightToLeft = RightToLeft.Yes;
        cmsBonds.ShowImageMargin = false;
        cmsBonds.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, deleteToolStripMenuItem });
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
        // frmManageFeeBonds
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1100, 820);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 600);
        Name = "frmManageFeeBonds";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "سجل التحصيل";
        AutoScroll = true;
        AutoScrollMinSize = new Size(900, 888);
        Controls.Add(tlpMain);
        Load += frmManageFeeBonds_Load;
        cmsBonds.ResumeLayout(false);
        cmsBonds.PerformLayout();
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
        ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvBonds).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
