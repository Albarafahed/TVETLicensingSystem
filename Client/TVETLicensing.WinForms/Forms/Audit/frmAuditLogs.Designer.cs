#nullable enable
namespace TVETLicensing.WinForms.Forms.Audit;

partial class frmAuditLogs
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
    private Button btnRefresh = null!;
    private Panel pnlGrid = null!;
    private DataGridView dgvAuditLogs = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colDate = null!;
    private DataGridViewTextBoxColumn colUser = null!;
    private DataGridViewTextBoxColumn colAction = null!;
    private DataGridViewTextBoxColumn colEntity = null!;
    private DataGridViewTextBoxColumn colEntityId = null!;
    private DataGridViewTextBoxColumn colOutcome = null!;
    private DataGridViewTextBoxColumn colDetails = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblRecords = null!;
    private Button btnClose = null!;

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
        btnRefresh = new Button();
        pnlGrid = new Panel();
        dgvAuditLogs = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colDate = new DataGridViewTextBoxColumn();
        colUser = new DataGridViewTextBoxColumn();
        colAction = new DataGridViewTextBoxColumn();
        colEntity = new DataGridViewTextBoxColumn();
        colEntityId = new DataGridViewTextBoxColumn();
        colOutcome = new DataGridViewTextBoxColumn();
        colDetails = new DataGridViewTextBoxColumn();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblRecords = new Label();
        btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvAuditLogs).BeginInit();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlFilter.SuspendLayout();
        tlpFilter.SuspendLayout();
        pnlGrid.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpFooter.SuspendLayout();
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
        lblTitle.Text = "سجل التدقيق";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        lblTitle.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Text = "آخر العمليات المسجلة في النظام (للمدير فقط)";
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
        tlpFilter.Controls.Add(btnRefresh, 3, 0);
        // 
        // lblFilterBy
        // 
        lblFilterBy.AutoSize = true;
        lblFilterBy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFilterBy.Margin = new Padding(3, 0, 8, 0);
        lblFilterBy.ForeColor = Color.FromArgb(51, 65, 85);
        lblFilterBy.Text = "عرض:";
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
        cbFilterBy.Items.AddRange(new object[] { "آخر 50 عملية", "آخر 100 عملية", "آخر 200 عملية", "آخر 500 عملية" });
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
        txtFilterValue.TabIndex = 2;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        // 
        // btnRefresh
        // 
        btnRefresh.Dock = DockStyle.Fill;
        btnRefresh.Margin = new Padding(8, 16, 3, 16);
        btnRefresh.BackColor = Color.FromArgb(29, 78, 216);
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRefresh.Text = "تحديث";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.TabIndex = 3;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(226, 232, 240);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Margin = new Padding(18, 12, 18, 8);
        pnlGrid.Padding = new Padding(1, 1, 1, 1);
        pnlGrid.TabIndex = 2;
        pnlGrid.Controls.Add(dgvAuditLogs);
        // 
        // dgvAuditLogs
        // 
        dgvAuditLogs.AllowUserToAddRows = false;
        dgvAuditLogs.AllowUserToDeleteRows = false;
        dgvAuditLogs.AllowUserToResizeRows = false;
        dgvAuditLogs.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvAuditLogs.AutoGenerateColumns = false;
        dgvAuditLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAuditLogs.BackgroundColor = Color.White;
        dgvAuditLogs.BorderStyle = BorderStyle.None;
        dgvAuditLogs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvAuditLogs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvAuditLogs.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(23, 63, 115), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(23, 63, 115), SelectionForeColor = Color.White, WrapMode = DataGridViewTriState.False };
        dgvAuditLogs.ColumnHeadersHeight = 40;
        dgvAuditLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvAuditLogs.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvAuditLogs.Dock = DockStyle.Fill;
        dgvAuditLogs.EnableHeadersVisualStyles = false;
        dgvAuditLogs.GridColor = Color.FromArgb(226, 232, 240);
        dgvAuditLogs.MultiSelect = false;
        dgvAuditLogs.ReadOnly = true;
        dgvAuditLogs.RowHeadersVisible = false;
        dgvAuditLogs.RowHeadersWidth = 51;
        dgvAuditLogs.RowTemplate.Height = 34;
        dgvAuditLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAuditLogs.TabIndex = 0;
        dgvAuditLogs.Columns.AddRange(new DataGridViewColumn[] { colId, colDate, colUser, colAction, colEntity, colEntityId, colOutcome, colDetails });
        // 
        // colId
        // 
        colId.DataPropertyName = "AuditLogId";
        colId.FillWeight = 30F;
        colId.HeaderText = "الرقم";
        colId.MinimumWidth = 80;
        colId.Name = "colId";
        colId.ReadOnly = true;
        // 
        // colDate
        // 
        colDate.DataPropertyName = "CreatedAtUtc";
        colDate.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" };
        colDate.FillWeight = 60F;
        colDate.HeaderText = "التاريخ (UTC)";
        colDate.MinimumWidth = 80;
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        // 
        // colUser
        // 
        colUser.DataPropertyName = "UserId";
        colUser.FillWeight = 30F;
        colUser.HeaderText = "المستخدم";
        colUser.MinimumWidth = 80;
        colUser.Name = "colUser";
        colUser.ReadOnly = true;
        // 
        // colAction
        // 
        colAction.DataPropertyName = "Action";
        colAction.FillWeight = 50F;
        colAction.HeaderText = "العملية";
        colAction.MinimumWidth = 80;
        colAction.Name = "colAction";
        colAction.ReadOnly = true;
        // 
        // colEntity
        // 
        colEntity.DataPropertyName = "EntityName";
        colEntity.FillWeight = 50F;
        colEntity.HeaderText = "الكيان";
        colEntity.MinimumWidth = 80;
        colEntity.Name = "colEntity";
        colEntity.ReadOnly = true;
        // 
        // colEntityId
        // 
        colEntityId.DataPropertyName = "EntityId";
        colEntityId.FillWeight = 40F;
        colEntityId.HeaderText = "رقم الكيان";
        colEntityId.MinimumWidth = 80;
        colEntityId.Name = "colEntityId";
        colEntityId.ReadOnly = true;
        // 
        // colOutcome
        // 
        colOutcome.DataPropertyName = "Outcome";
        colOutcome.FillWeight = 40F;
        colOutcome.HeaderText = "النتيجة";
        colOutcome.MinimumWidth = 80;
        colOutcome.Name = "colOutcome";
        colOutcome.ReadOnly = true;
        // 
        // colDetails
        // 
        colDetails.DataPropertyName = "Details";
        colDetails.FillWeight = 110F;
        colDetails.HeaderText = "التفاصيل";
        colDetails.MinimumWidth = 80;
        colDetails.Name = "colDetails";
        colDetails.ReadOnly = true;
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
        // frmAuditLogs
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1100, 700);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 560);
        Name = "frmAuditLogs";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "سجل التدقيق";
        Controls.Add(tlpMain);
        Load += frmAuditLogs_Load;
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
        ((System.ComponentModel.ISupportInitialize)dgvAuditLogs).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
