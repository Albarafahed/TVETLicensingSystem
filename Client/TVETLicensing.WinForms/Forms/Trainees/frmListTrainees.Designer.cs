#nullable enable
namespace TVETLicensing.WinForms.Forms.Trainees;

partial class frmListTrainees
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
    private DataGridView dgvTrainees = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colNational = null!;
    private DataGridViewTextBoxColumn colName = null!;
    private DataGridViewTextBoxColumn colPhone = null!;
    private DataGridViewTextBoxColumn colAddress = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblRecords = null!;
    private Button btnClose = null!;
    private ContextMenuStrip cmsTrainees = null!;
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
        dgvTrainees = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colNational = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colPhone = new DataGridViewTextBoxColumn();
        colAddress = new DataGridViewTextBoxColumn();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblRecords = new Label();
        btnClose = new Button();
        cmsTrainees = new ContextMenuStrip(components);
        editToolStripMenuItem = new ToolStripMenuItem();
        deleteToolStripMenuItem = new ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)dgvTrainees).BeginInit();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlFilter.SuspendLayout();
        tlpFilter.SuspendLayout();
        pnlGrid.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpFooter.SuspendLayout();
        cmsTrainees.SuspendLayout();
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
        lblTitle.Text = "إدارة المتدربين";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        lblTitle.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Text = "عرض وإدارة بيانات المتدربين المسجلين في النظام";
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
        cbFilterBy.Items.AddRange(new object[] { "جميع المتدربين", "رقم المتدرب", "الرقم الوطني", "الاسم الكامل" });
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
        btnAddNew.Text = "+ إضافة متدرب جديد";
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
        pnlGrid.Controls.Add(dgvTrainees);
        // 
        // dgvTrainees
        // 
        dgvTrainees.AllowUserToAddRows = false;
        dgvTrainees.AllowUserToDeleteRows = false;
        dgvTrainees.AllowUserToResizeRows = false;
        dgvTrainees.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvTrainees.AutoGenerateColumns = false;
        dgvTrainees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTrainees.BackgroundColor = Color.White;
        dgvTrainees.BorderStyle = BorderStyle.None;
        dgvTrainees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvTrainees.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvTrainees.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(23, 63, 115), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(23, 63, 115), SelectionForeColor = Color.White, WrapMode = DataGridViewTriState.False };
        dgvTrainees.ColumnHeadersHeight = 40;
        dgvTrainees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvTrainees.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvTrainees.Dock = DockStyle.Fill;
        dgvTrainees.EnableHeadersVisualStyles = false;
        dgvTrainees.GridColor = Color.FromArgb(226, 232, 240);
        dgvTrainees.MultiSelect = false;
        dgvTrainees.ReadOnly = true;
        dgvTrainees.RowHeadersVisible = false;
        dgvTrainees.RowHeadersWidth = 51;
        dgvTrainees.RowTemplate.Height = 34;
        dgvTrainees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTrainees.ContextMenuStrip = cmsTrainees;
        dgvTrainees.TabIndex = 0;
        dgvTrainees.Columns.AddRange(new DataGridViewColumn[] { colId, colNational, colName, colPhone, colAddress });
        dgvTrainees.CellMouseDown += dgvTrainees_CellMouseDown;
        dgvTrainees.CellDoubleClick += dgvTrainees_CellDoubleClick;
        // 
        // colId
        // 
        colId.DataPropertyName = "TraineeId";
        colId.FillWeight = 40F;
        colId.HeaderText = "رقم المتدرب";
        colId.MinimumWidth = 80;
        colId.Name = "colId";
        colId.ReadOnly = true;
        // 
        // colNational
        // 
        colNational.DataPropertyName = "NationalNo";
        colNational.FillWeight = 70F;
        colNational.HeaderText = "الرقم الوطني";
        colNational.MinimumWidth = 80;
        colNational.Name = "colNational";
        colNational.ReadOnly = true;
        // 
        // colName
        // 
        colName.DataPropertyName = "FullName";
        colName.FillWeight = 110F;
        colName.HeaderText = "الاسم الكامل";
        colName.MinimumWidth = 80;
        colName.Name = "colName";
        colName.ReadOnly = true;
        // 
        // colPhone
        // 
        colPhone.DataPropertyName = "Phone";
        colPhone.FillWeight = 60F;
        colPhone.HeaderText = "الهاتف";
        colPhone.MinimumWidth = 80;
        colPhone.Name = "colPhone";
        colPhone.ReadOnly = true;
        // 
        // colAddress
        // 
        colAddress.DataPropertyName = "Address";
        colAddress.FillWeight = 100F;
        colAddress.HeaderText = "العنوان";
        colAddress.MinimumWidth = 80;
        colAddress.Name = "colAddress";
        colAddress.ReadOnly = true;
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
        // cmsTrainees
        // 
        cmsTrainees.BackColor = Color.White;
        cmsTrainees.Font = new Font("Segoe UI", 10F);
        cmsTrainees.ForeColor = Color.FromArgb(51, 65, 85);
        cmsTrainees.RightToLeft = RightToLeft.Yes;
        cmsTrainees.ShowImageMargin = false;
        cmsTrainees.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, deleteToolStripMenuItem });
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
        // frmListTrainees
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1100, 700);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 560);
        Name = "frmListTrainees";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "إدارة المتدربين";
        Controls.Add(tlpMain);
        Load += frmListTrainees_Load;
        cmsTrainees.ResumeLayout(false);
        cmsTrainees.PerformLayout();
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
        ((System.ComponentModel.ISupportInitialize)dgvTrainees).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
