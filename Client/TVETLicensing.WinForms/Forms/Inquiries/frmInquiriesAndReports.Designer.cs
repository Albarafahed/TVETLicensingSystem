#nullable enable
namespace TVETLicensing.WinForms.Forms.Inquiries;

partial class frmInquiriesAndReports
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlFilter = null!;
    private TableLayoutPanel tlpFilter = null!;
    private Label lblReportType = null!;
    private ComboBox cbReportType = null!;
    private TextBox txtSearch = null!;
    private Button btnRun = null!;
    private Button btnExportCsv = null!;
    private Panel pnlGrid = null!;
    private DataGridView dgvResults = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Label lblSummary = null!;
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
        lblReportType = new Label();
        cbReportType = new ComboBox();
        txtSearch = new TextBox();
        btnRun = new Button();
        btnExportCsv = new Button();
        pnlGrid = new Panel();
        dgvResults = new DataGridView();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        lblSummary = new Label();
        btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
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
        lblTitle.Text = "الاستعلامات والتقارير";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        lblTitle.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
        lblSubtitle.Text = "استعلام عن المعاهد والشهادات والبرامج والتحصيل وتصدير النتائج";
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
        tlpFilter.ColumnCount = 5;
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        tlpFilter.RowCount = 1;
        tlpFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFilter.Dock = DockStyle.Fill;
        tlpFilter.TabIndex = 0;
        tlpFilter.Controls.Add(lblReportType, 0, 0);
        tlpFilter.Controls.Add(cbReportType, 1, 0);
        tlpFilter.Controls.Add(txtSearch, 2, 0);
        tlpFilter.Controls.Add(btnRun, 3, 0);
        tlpFilter.Controls.Add(btnExportCsv, 4, 0);
        // 
        // lblReportType
        // 
        lblReportType.AutoSize = true;
        lblReportType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblReportType.Margin = new Padding(3, 0, 8, 0);
        lblReportType.ForeColor = Color.FromArgb(51, 65, 85);
        lblReportType.Text = "نوع التقرير:";
        lblReportType.TextAlign = ContentAlignment.MiddleLeft;
        lblReportType.Anchor = AnchorStyles.None;
        lblReportType.TabIndex = 0;
        // 
        // cbReportType
        // 
        cbReportType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbReportType.BackColor = Color.White;
        cbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
        cbReportType.FlatStyle = FlatStyle.Flat;
        cbReportType.Font = new Font("Segoe UI", 10F);
        cbReportType.ForeColor = Color.FromArgb(30, 41, 59);
        cbReportType.FormattingEnabled = true;
        cbReportType.Margin = new Padding(3, 3, 8, 3);
        cbReportType.RightToLeft = RightToLeft.Yes;
        cbReportType.TabIndex = 1;
        cbReportType.Items.AddRange(new object[] { "استعلام وتقرير المعاهد", "مطابقة الشهادات وبيانات المتدربين", "استعلام البرامج التدريبية", "تقرير تحصيل المعاهد", "تقرير التسجيلات" });
        // 
        // txtSearch
        // 
        txtSearch.BackColor = Color.White;
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.ForeColor = Color.FromArgb(30, 41, 59);
        txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Margin = new Padding(3, 3, 3, 3);
        txtSearch.MaxLength = 100;
        txtSearch.PlaceholderText = "كلمة البحث (اختياري) - رقم الشهادة لمطابقتها";
        txtSearch.RightToLeft = RightToLeft.Yes;
        txtSearch.TabIndex = 2;
        txtSearch.KeyPress += txtSearch_KeyPress;
        // 
        // btnRun
        // 
        btnRun.Dock = DockStyle.Fill;
        btnRun.Margin = new Padding(8, 16, 3, 16);
        btnRun.BackColor = Color.FromArgb(29, 78, 216);
        btnRun.FlatAppearance.BorderSize = 0;
        btnRun.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnRun.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnRun.ForeColor = Color.White;
        btnRun.Cursor = Cursors.Hand;
        btnRun.FlatStyle = FlatStyle.Flat;
        btnRun.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRun.Text = "عرض / بحث";
        btnRun.UseVisualStyleBackColor = false;
        btnRun.TabIndex = 3;
        btnRun.Click += btnRun_Click;
        // 
        // btnExportCsv
        // 
        btnExportCsv.Dock = DockStyle.Fill;
        btnExportCsv.Margin = new Padding(8, 16, 3, 16);
        btnExportCsv.BackColor = Color.White;
        btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnExportCsv.FlatAppearance.BorderSize = 1;
        btnExportCsv.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnExportCsv.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        btnExportCsv.ForeColor = Color.FromArgb(51, 65, 85);
        btnExportCsv.CausesValidation = false;
        btnExportCsv.Cursor = Cursors.Hand;
        btnExportCsv.FlatStyle = FlatStyle.Flat;
        btnExportCsv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnExportCsv.Text = "تصدير CSV";
        btnExportCsv.UseVisualStyleBackColor = false;
        btnExportCsv.TabIndex = 4;
        btnExportCsv.Click += btnExportCsv_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(226, 232, 240);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Margin = new Padding(18, 12, 18, 8);
        pnlGrid.Padding = new Padding(1, 1, 1, 1);
        pnlGrid.TabIndex = 2;
        pnlGrid.Controls.Add(dgvResults);
        // 
        // dgvResults
        // 
        dgvResults.AllowUserToAddRows = false;
        dgvResults.AllowUserToDeleteRows = false;
        dgvResults.AllowUserToResizeRows = false;
        dgvResults.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvResults.BackgroundColor = Color.White;
        dgvResults.BorderStyle = BorderStyle.None;
        dgvResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvResults.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvResults.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(23, 63, 115), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(23, 63, 115), SelectionForeColor = Color.White, WrapMode = DataGridViewTriState.False };
        dgvResults.ColumnHeadersHeight = 40;
        dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvResults.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(30, 41, 59), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(29, 78, 216), WrapMode = DataGridViewTriState.False };
        dgvResults.Dock = DockStyle.Fill;
        dgvResults.EnableHeadersVisualStyles = false;
        dgvResults.GridColor = Color.FromArgb(226, 232, 240);
        dgvResults.MultiSelect = false;
        dgvResults.ReadOnly = true;
        dgvResults.RowHeadersVisible = false;
        dgvResults.RowHeadersWidth = 51;
        dgvResults.RowTemplate.Height = 34;
        dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvResults.AutoGenerateColumns = true;
        dgvResults.TabIndex = 0;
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
        tlpFooter.Controls.Add(lblSummary, 0, 0);
        tlpFooter.Controls.Add(btnClose, 1, 0);
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = false;
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(51, 65, 85);
        lblSummary.Text = "جاهز";
        lblSummary.TextAlign = ContentAlignment.MiddleLeft;
        lblSummary.TabIndex = 0;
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
        // frmInquiriesAndReports
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1100, 700);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(900, 560);
        Name = "frmInquiriesAndReports";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "الاستعلامات والتقارير";
        Controls.Add(tlpMain);
        Load += frmInquiriesAndReports_Load;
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
        ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
