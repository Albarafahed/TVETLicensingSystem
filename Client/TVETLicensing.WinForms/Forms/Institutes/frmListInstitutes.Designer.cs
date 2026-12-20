#nullable enable
namespace TVETLicensing.WinForms.Forms.Institutes;

partial class frmListInstitutes
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlFilter = null!;
    private TableLayoutPanel tlpFilter = null!;
    private Label lblFilterBy = null!;
    private ComboBox cbFilterBy = null!;
    private TextBox txtFilterValue = null!;
    private Button btnAddNew = null!;
    private Panel pnlGrid = null!;
    private DataGridView dgvInstitutes = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colLicense = null!;
    private DataGridViewTextBoxColumn colName = null!;
    private DataGridViewTextBoxColumn colManager = null!;
    private DataGridViewTextBoxColumn colPhone = null!;
    private DataGridViewTextBoxColumn colAddress = null!;
    private DataGridViewTextBoxColumn colIssue = null!;
    private DataGridViewTextBoxColumn colExpiry = null!;
    private DataGridViewCheckBoxColumn colActive = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblRecords = null!;
    private Button btnClose = null!;
    private ContextMenuStrip cmsInstitutes = null!;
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
        pnlFilter = new Panel();
        tlpFilter = new TableLayoutPanel();
        lblFilterBy = new Label();
        cbFilterBy = new ComboBox();
        txtFilterValue = new TextBox();
        btnAddNew = new Button();
        pnlGrid = new Panel();
        dgvInstitutes = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colLicense = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colManager = new DataGridViewTextBoxColumn();
        colPhone = new DataGridViewTextBoxColumn();
        colAddress = new DataGridViewTextBoxColumn();
        colIssue = new DataGridViewTextBoxColumn();
        colExpiry = new DataGridViewTextBoxColumn();
        colActive = new DataGridViewCheckBoxColumn();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblRecords = new Label();
        btnClose = new Button();
        cmsInstitutes = new ContextMenuStrip(components);
        editToolStripMenuItem = new ToolStripMenuItem();
        deleteToolStripMenuItem = new ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)dgvInstitutes).BeginInit();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlFilter.SuspendLayout();
        tlpFilter.SuspendLayout();
        pnlGrid.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpFooter.SuspendLayout();
        cmsInstitutes.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 4;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        tlpMain.BackColor = Color.FromArgb(248, 250, 252);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Margin = new Padding(0, 0, 0, 0);
        tlpMain.TabIndex = 0;
        tlpMain.Controls.Add(pnlHeader, 0, 0);
        tlpMain.Controls.Add(pnlFilter, 0, 1);
        tlpMain.Controls.Add(pnlGrid, 0, 2);
        tlpMain.Controls.Add(pnlFooter, 0, 3);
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
        lblTitle.Text = "إدارة المعاهد التدريبية";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        lblTitle.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Text = "عرض وإدارة بيانات المعاهد التدريبية المسجلة في النظام";
        lblSubtitle.TextAlign = ContentAlignment.TopLeft;
        lblSubtitle.TabIndex = 1;
        // 
        // pnlFilter
        // 
        pnlFilter.BackColor = Color.White;
        pnlFilter.Dock = DockStyle.Fill;
        pnlFilter.Margin = new Padding(0, 0, 0, 0);
        pnlFilter.Padding = new Padding(24, 0, 24, 0);
        pnlFilter.TabIndex = 1;
        pnlFilter.Controls.Add(tlpFilter);
        // 
        // tlpFilter
        // 
        tlpFilter.ColumnCount = 4;
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        tlpFilter.RowCount = 1;
        tlpFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFilter.Dock = DockStyle.Fill;
        tlpFilter.TabIndex = 0;
        tlpFilter.Controls.Add(lblFilterBy, 0, 0);
        tlpFilter.Controls.Add(cbFilterBy, 1, 0);
        tlpFilter.Controls.Add(txtFilterValue, 2, 0);
        tlpFilter.Controls.Add(btnAddNew, 3, 0);
        // 
        // lblFilterBy
        // 
        lblFilterBy.AutoSize = true;
        lblFilterBy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFilterBy.Margin = new Padding(3, 0, 8, 0);
        lblFilterBy.ForeColor = Color.FromArgb(51, 65, 85);
        lblFilterBy.Text = "البحث حسب:";
        lblFilterBy.TextAlign = ContentAlignment.MiddleLeft;
        lblFilterBy.Anchor = AnchorStyles.None;
        lblFilterBy.TabIndex = 0;
        // 
        // cbFilterBy
        // 
        cbFilterBy.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbFilterBy.BackColor = Color.White;
        cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilterBy.FlatStyle = FlatStyle.Flat;
        cbFilterBy.Font = new Font("Segoe UI", 10F);
        cbFilterBy.ForeColor = Color.FromArgb(30, 41, 59);
        cbFilterBy.FormattingEnabled = true;
        cbFilterBy.Margin = new Padding(3, 3, 8, 3);
        cbFilterBy.RightToLeft = RightToLeft.Yes;
        cbFilterBy.TabIndex = 1;
        cbFilterBy.Items.AddRange(new object[] { "جميع المعاهد", "رقم المعهد", "رقم الترخيص", "اسم المعهد" });
        cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.BorderStyle = BorderStyle.FixedSingle;
        txtFilterValue.Font = new Font("Segoe UI", 10F);
        txtFilterValue.ForeColor = Color.FromArgb(30, 41, 59);
        txtFilterValue.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFilterValue.Margin = new Padding(3, 3, 3, 3);
        txtFilterValue.PlaceholderText = "اكتب قيمة البحث هنا...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Visible = false;
        txtFilterValue.TabIndex = 2;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        // 
        // btnAddNew
        // 
        btnAddNew.Dock = DockStyle.Fill;
        btnAddNew.Margin = new Padding(8, 16, 3, 16);
        btnAddNew.BackColor = Color.FromArgb(29, 78, 216);
        btnAddNew.FlatAppearance.BorderSize = 0;
        btnAddNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnAddNew.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnAddNew.ForeColor = Color.White;
        btnAddNew.Cursor = Cursors.Hand;
        btnAddNew.FlatStyle = FlatStyle.Flat;
        btnAddNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddNew.Text = "+ إضافة معهد جديد";
        btnAddNew.UseVisualStyleBackColor = false;
        btnAddNew.TabIndex = 3;
        btnAddNew.Click += btnAddNew_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(226, 232, 240);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Margin = new Padding(18, 12, 18, 8);
        pnlGrid.Padding = new Padding(1, 1, 1, 1);
        pnlGrid.TabIndex = 2;
        pnlGrid.Controls.Add(dgvInstitutes);
        // 
        // dgvInstitutes
        // 
        dgvInstitutes.AllowUserToAddRows = false;
        dgvInstitutes.AllowUserToDeleteRows = false;
        dgvInstitutes.AllowUserToResizeRows = false;
        dgvInstitutes.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvInstitutes.AutoGenerateColumns = false;
        dgvInstitutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvInstitutes.BackgroundColor = Color.White;
        dgvInstitutes.BorderStyle = BorderStyle.None;
        dgvInstitutes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvInstitutes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvInstitutes.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(23, 63, 115), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(23, 63, 115), SelectionForeColor = Color.White, WrapMode = DataGridViewTriState.False };
        dgvInstitutes.ColumnHeadersHeight = 40;
        dgvInstitutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvInstitutes.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvInstitutes.Dock = DockStyle.Fill;
        dgvInstitutes.EnableHeadersVisualStyles = false;
        dgvInstitutes.GridColor = Color.FromArgb(226, 232, 240);
        dgvInstitutes.MultiSelect = false;
        dgvInstitutes.ReadOnly = true;
        dgvInstitutes.RowHeadersVisible = false;
        dgvInstitutes.RowHeadersWidth = 51;
        dgvInstitutes.RowTemplate.Height = 34;
        dgvInstitutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInstitutes.ContextMenuStrip = cmsInstitutes;
        dgvInstitutes.TabIndex = 0;
        dgvInstitutes.Columns.AddRange(new DataGridViewColumn[] { colId, colLicense, colName, colManager, colPhone, colAddress, colIssue, colExpiry, colActive });
        dgvInstitutes.CellMouseDown += dgvInstitutes_CellMouseDown;
        dgvInstitutes.CellDoubleClick += dgvInstitutes_CellDoubleClick;
        // 
        // colId
        // 
        colId.DataPropertyName = "InstituteId";
        colId.FillWeight = 40F;
        colId.HeaderText = "رقم المعهد";
        colId.MinimumWidth = 80;
        colId.Name = "colId";
        colId.ReadOnly = true;
        // 
        // colLicense
        // 
        colLicense.DataPropertyName = "LicenseNumber";
        colLicense.FillWeight = 70F;
        colLicense.HeaderText = "رقم الترخيص";
        colLicense.MinimumWidth = 80;
        colLicense.Name = "colLicense";
        colLicense.ReadOnly = true;
        // 
        // colName
        // 
        colName.DataPropertyName = "Name";
        colName.FillWeight = 110F;
        colName.HeaderText = "اسم المعهد";
        colName.MinimumWidth = 80;
        colName.Name = "colName";
        colName.ReadOnly = true;
        // 
        // colManager
        // 
        colManager.DataPropertyName = "ManagerName";
        colManager.FillWeight = 80F;
        colManager.HeaderText = "المدير";
        colManager.MinimumWidth = 80;
        colManager.Name = "colManager";
        colManager.ReadOnly = true;
        // 
        // colPhone
        // 
        colPhone.DataPropertyName = "Phone";
        colPhone.FillWeight = 70F;
        colPhone.HeaderText = "الهاتف";
        colPhone.MinimumWidth = 80;
        colPhone.Name = "colPhone";
        colPhone.ReadOnly = true;
        // 
        // colAddress
        // 
        colAddress.DataPropertyName = "Address";
        colAddress.FillWeight = 90F;
        colAddress.HeaderText = "العنوان";
        colAddress.MinimumWidth = 80;
        colAddress.Name = "colAddress";
        colAddress.ReadOnly = true;
        // 
        // colIssue
        // 
        colIssue.DataPropertyName = "LicenseIssueDate";
        colIssue.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colIssue.FillWeight = 70F;
        colIssue.HeaderText = "تاريخ الإصدار";
        colIssue.MinimumWidth = 80;
        colIssue.Name = "colIssue";
        colIssue.ReadOnly = true;
        // 
        // colExpiry
        // 
        colExpiry.DataPropertyName = "LicenseExpiryDate";
        colExpiry.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" };
        colExpiry.FillWeight = 70F;
        colExpiry.HeaderText = "تاريخ الانتهاء";
        colExpiry.MinimumWidth = 80;
        colExpiry.Name = "colExpiry";
        colExpiry.ReadOnly = true;
        // 
        // colActive
        // 
        colActive.DataPropertyName = "IsActive";
        colActive.FillWeight = 40F;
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
        pnlFooter.TabIndex = 3;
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
        // cmsInstitutes
        // 
        cmsInstitutes.BackColor = Color.White;
        cmsInstitutes.Font = new Font("Segoe UI", 10F);
        cmsInstitutes.ForeColor = Color.FromArgb(51, 65, 85);
        cmsInstitutes.RightToLeft = RightToLeft.Yes;
        cmsInstitutes.ShowImageMargin = false;
        cmsInstitutes.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, deleteToolStripMenuItem });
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
        // frmListInstitutes
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1100, 700);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 560);
        Name = "frmListInstitutes";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "إدارة المعاهد التدريبية";
        Controls.Add(tlpMain);
        Load += frmListInstitutes_Load;
        cmsInstitutes.ResumeLayout(false);
        cmsInstitutes.PerformLayout();
        tlpFooter.ResumeLayout(false);
        tlpFooter.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        pnlGrid.ResumeLayout(false);
        pnlGrid.PerformLayout();
        tlpFilter.ResumeLayout(false);
        tlpFilter.PerformLayout();
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        tlpHeader.ResumeLayout(false);
        tlpHeader.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvInstitutes).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
