#nullable enable
namespace TVETLicensing.WinForms.Forms.Programs;

partial class frmInstitutePrograms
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
    private Label lblCapLicenseDate = null!;
    private DateTimePicker dtpLicenseDate = null!;
    private Label lblCapExpiryDate = null!;
    private DateTimePicker dtpExpiryDate = null!;
    private Label lblCapActive = null!;
    private CheckBox chkActive = null!;
    private FlowLayoutPanel flpButtons = null!;
    private Button btnAssign = null!;
    private Button btnCancelEdit = null!;
    private Panel pnlGrid = null!;
    private DataGridView dgvInstitutePrograms = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colInstitute = null!;
    private DataGridViewTextBoxColumn colProgram = null!;
    private DataGridViewTextBoxColumn colType = null!;
    private DataGridViewTextBoxColumn colLicense = null!;
    private DataGridViewTextBoxColumn colExpiry = null!;
    private DataGridViewCheckBoxColumn colActive = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblRecords = null!;
    private Button btnClose = null!;
    private ContextMenuStrip cmsInstitutePrograms = null!;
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
        lblCapLicenseDate = new Label();
        dtpLicenseDate = new DateTimePicker();
        lblCapExpiryDate = new Label();
        dtpExpiryDate = new DateTimePicker();
        lblCapActive = new Label();
        chkActive = new CheckBox();
        flpButtons = new FlowLayoutPanel();
        btnAssign = new Button();
        btnCancelEdit = new Button();
        pnlGrid = new Panel();
        dgvInstitutePrograms = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colInstitute = new DataGridViewTextBoxColumn();
        colProgram = new DataGridViewTextBoxColumn();
        colType = new DataGridViewTextBoxColumn();
        colLicense = new DataGridViewTextBoxColumn();
        colExpiry = new DataGridViewTextBoxColumn();
        colActive = new DataGridViewCheckBoxColumn();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblRecords = new Label();
        btnClose = new Button();
        cmsInstitutePrograms = new ContextMenuStrip(components);
        editToolStripMenuItem = new ToolStripMenuItem();
        deleteToolStripMenuItem = new ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)dgvInstitutePrograms).BeginInit();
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
        cmsInstitutePrograms.SuspendLayout();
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
        lblTitle.Text = "تراخيص البرامج للمعاهد";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        lblTitle.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Text = "ترخيص البرامج التدريبية للمعاهد وتحديد تواريخ سريانها";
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
        tlpAction.Controls.Add(lblCapLicenseDate, 0, 1);
        tlpAction.Controls.Add(dtpLicenseDate, 1, 1);
        tlpAction.Controls.Add(lblCapExpiryDate, 2, 1);
        tlpAction.Controls.Add(dtpExpiryDate, 3, 1);
        tlpAction.Controls.Add(lblCapActive, 0, 2);
        tlpAction.Controls.Add(chkActive, 1, 2);
        tlpAction.SetColumnSpan(chkActive, 3);
        tlpAction.Controls.Add(flpButtons, 0, 3);
        tlpAction.SetColumnSpan(flpButtons, 4);
        // 
        // lblCaprograms
        // 
        lblCaprograms.AutoSize = false;
        lblCaprograms.Dock = DockStyle.Fill;
        lblCaprograms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCaprograms.ForeColor = Color.FromArgb(51, 65, 85);
        lblCaprograms.Text = "البرنامج *";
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
        // lblCapLicenseDate
        // 
        lblCapLicenseDate.AutoSize = false;
        lblCapLicenseDate.Dock = DockStyle.Fill;
        lblCapLicenseDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapLicenseDate.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapLicenseDate.Text = "تاريخ الترخيص *";
        lblCapLicenseDate.TextAlign = ContentAlignment.MiddleLeft;
        lblCapLicenseDate.TabIndex = 2;
        // 
        // dtpLicenseDate
        // 
        dtpLicenseDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpLicenseDate.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpLicenseDate.CalendarTitleForeColor = Color.White;
        dtpLicenseDate.Font = new Font("Segoe UI", 10F);
        dtpLicenseDate.Format = DateTimePickerFormat.Short;
        dtpLicenseDate.Margin = new Padding(3, 3, 3, 3);
        dtpLicenseDate.TabIndex = 3;
        // 
        // lblCapExpiryDate
        // 
        lblCapExpiryDate.AutoSize = false;
        lblCapExpiryDate.Dock = DockStyle.Fill;
        lblCapExpiryDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapExpiryDate.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapExpiryDate.Text = "تاريخ الانتهاء";
        lblCapExpiryDate.TextAlign = ContentAlignment.MiddleLeft;
        lblCapExpiryDate.TabIndex = 4;
        // 
        // dtpExpiryDate
        // 
        dtpExpiryDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpExpiryDate.CalendarTitleBackColor = Color.FromArgb(23, 63, 115);
        dtpExpiryDate.CalendarTitleForeColor = Color.White;
        dtpExpiryDate.Font = new Font("Segoe UI", 10F);
        dtpExpiryDate.Format = DateTimePickerFormat.Short;
        dtpExpiryDate.Margin = new Padding(3, 3, 3, 3);
        dtpExpiryDate.ShowCheckBox = true;
        dtpExpiryDate.TabIndex = 5;
        dtpExpiryDate.ValueChanged += dtpExpiryDate_ValueChanged;
        // 
        // lblCapActive
        // 
        lblCapActive.AutoSize = false;
        lblCapActive.Dock = DockStyle.Fill;
        lblCapActive.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCapActive.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapActive.Text = "الحالة";
        lblCapActive.TextAlign = ContentAlignment.MiddleLeft;
        lblCapActive.TabIndex = 6;
        // 
        // chkActive
        // 
        chkActive.AutoSize = false;
        chkActive.Dock = DockStyle.Fill;
        chkActive.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        chkActive.ForeColor = Color.FromArgb(51, 65, 85);
        chkActive.Text = "ترخيص نشط";
        chkActive.UseVisualStyleBackColor = true;
        chkActive.TabIndex = 7;
        // 
        // flpButtons
        // 
        flpButtons.Dock = DockStyle.Fill;
        flpButtons.Margin = new Padding(0, 0, 0, 0);
        flpButtons.WrapContents = false;
        flpButtons.TabIndex = 8;
        flpButtons.Controls.Add(btnAssign);
        flpButtons.Controls.Add(btnCancelEdit);
        // 
        // btnAssign
        // 
        btnAssign.Margin = new Padding(4, 6, 4, 6);
        btnAssign.Size = new Size(190, 38);
        btnAssign.BackColor = Color.FromArgb(29, 78, 216);
        btnAssign.FlatAppearance.BorderSize = 0;
        btnAssign.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnAssign.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnAssign.ForeColor = Color.White;
        btnAssign.Cursor = Cursors.Hand;
        btnAssign.FlatStyle = FlatStyle.Flat;
        btnAssign.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAssign.Text = "ترخيص البرنامج للمعهد";
        btnAssign.UseVisualStyleBackColor = false;
        btnAssign.TabIndex = 0;
        btnAssign.Click += btnAssign_Click;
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
        pnlGrid.Controls.Add(dgvInstitutePrograms);
        // 
        // dgvInstitutePrograms
        // 
        dgvInstitutePrograms.AllowUserToAddRows = false;
        dgvInstitutePrograms.AllowUserToDeleteRows = false;
        dgvInstitutePrograms.AllowUserToResizeRows = false;
        dgvInstitutePrograms.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvInstitutePrograms.AutoGenerateColumns = false;
        dgvInstitutePrograms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvInstitutePrograms.BackgroundColor = Color.White;
        dgvInstitutePrograms.BorderStyle = BorderStyle.None;
        dgvInstitutePrograms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvInstitutePrograms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvInstitutePrograms.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(23, 63, 115), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(23, 63, 115), SelectionForeColor = Color.White, WrapMode = DataGridViewTriState.False };
        dgvInstitutePrograms.ColumnHeadersHeight = 40;
        dgvInstitutePrograms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvInstitutePrograms.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvInstitutePrograms.Dock = DockStyle.Fill;
        dgvInstitutePrograms.EnableHeadersVisualStyles = false;
        dgvInstitutePrograms.GridColor = Color.FromArgb(226, 232, 240);
        dgvInstitutePrograms.MultiSelect = false;
        dgvInstitutePrograms.ReadOnly = true;
        dgvInstitutePrograms.RowHeadersVisible = false;
        dgvInstitutePrograms.RowHeadersWidth = 51;
        dgvInstitutePrograms.RowTemplate.Height = 34;
        dgvInstitutePrograms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInstitutePrograms.ContextMenuStrip = cmsInstitutePrograms;
        dgvInstitutePrograms.TabIndex = 0;
        dgvInstitutePrograms.Columns.AddRange(new DataGridViewColumn[] { colId, colInstitute, colProgram, colType, colLicense, colExpiry, colActive });
        dgvInstitutePrograms.CellMouseDown += dgvInstitutePrograms_CellMouseDown;
        dgvInstitutePrograms.CellDoubleClick += dgvInstitutePrograms_CellDoubleClick;
        // 
        // colId
        // 
        colId.DataPropertyName = "InstituteProgramId";
        colId.FillWeight = 30F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 80;
        colId.Name = "colId";
        colId.ReadOnly = true;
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
        colProgram.FillWeight = 90F;
        colProgram.HeaderText = "البرنامج";
        colProgram.MinimumWidth = 80;
        colProgram.Name = "colProgram";
        colProgram.ReadOnly = true;
        // 
        // colType
        // 
        colType.DataPropertyName = "ProgramType";
        colType.FillWeight = 45F;
        colType.HeaderText = "النوع";
        colType.MinimumWidth = 80;
        colType.Name = "colType";
        colType.ReadOnly = true;
        // 
        // colLicense
        // 
        colLicense.DataPropertyName = "LicenseDate";
        colLicense.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colLicense.FillWeight = 55F;
        colLicense.HeaderText = "تاريخ الترخيص";
        colLicense.MinimumWidth = 80;
        colLicense.Name = "colLicense";
        colLicense.ReadOnly = true;
        // 
        // colExpiry
        // 
        colExpiry.DataPropertyName = "ExpiryDate";
        colExpiry.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colExpiry.FillWeight = 55F;
        colExpiry.HeaderText = "تاريخ الانتهاء";
        colExpiry.MinimumWidth = 80;
        colExpiry.Name = "colExpiry";
        colExpiry.ReadOnly = true;
        // 
        // colActive
        // 
        colActive.DataPropertyName = "IsActive";
        colActive.FillWeight = 35F;
        colActive.HeaderText = "نشط";
        colActive.MinimumWidth = 60;
        colActive.Name = "colActive";
        colActive.ReadOnly = true;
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
        // cmsInstitutePrograms
        // 
        cmsInstitutePrograms.BackColor = Color.White;
        cmsInstitutePrograms.Font = new Font("Segoe UI", 10F);
        cmsInstitutePrograms.ForeColor = Color.FromArgb(51, 65, 85);
        cmsInstitutePrograms.RightToLeft = RightToLeft.Yes;
        cmsInstitutePrograms.ShowImageMargin = false;
        cmsInstitutePrograms.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, deleteToolStripMenuItem });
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
        // frmInstitutePrograms
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1100, 820);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 600);
        Name = "frmInstitutePrograms";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "تراخيص البرامج";
        AutoScroll = true;
        AutoScrollMinSize = new Size(900, 888);
        Controls.Add(tlpMain);
        Load += frmInstitutePrograms_Load;
        cmsInstitutePrograms.ResumeLayout(false);
        cmsInstitutePrograms.PerformLayout();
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
        ((System.ComponentModel.ISupportInitialize)dgvInstitutePrograms).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
