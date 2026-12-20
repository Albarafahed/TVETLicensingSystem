#nullable enable
namespace TVETLicensing.WinForms.Controls;

partial class ctrlInstituteCardWithFilter
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlFilters = null!;
    private TableLayoutPanel tlpFilter = null!;
    private Label lblFindBy = null!;
    private ComboBox cbFilterBy = null!;
    private TextBox txtFilterValue = null!;
    private Button btnFind = null!;
    private Button btnAddNew = null!;
    private TVETLicensing.WinForms.Controls.ctrlInstituteCard ctrlInstituteCard1 = null!;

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
        pnlFilters = new Panel();
        tlpFilter = new TableLayoutPanel();
        lblFindBy = new Label();
        cbFilterBy = new ComboBox();
        txtFilterValue = new TextBox();
        btnFind = new Button();
        btnAddNew = new Button();
        ctrlInstituteCard1 = new TVETLicensing.WinForms.Controls.ctrlInstituteCard();
        tlpMain.SuspendLayout();
        pnlFilters.SuspendLayout();
        tlpFilter.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 2;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.TabIndex = 0;
        tlpMain.Controls.Add(pnlFilters, 0, 0);
        tlpMain.Controls.Add(ctrlInstituteCard1, 0, 1);
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = Color.FromArgb(241, 245, 249);
        pnlFilters.Dock = DockStyle.Fill;
        pnlFilters.Margin = new Padding(0, 0, 0, 0);
        pnlFilters.Padding = new Padding(12, 0, 12, 0);
        pnlFilters.TabIndex = 0;
        pnlFilters.Controls.Add(tlpFilter);
        // 
        // tlpFilter
        // 
        tlpFilter.ColumnCount = 5;
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tlpFilter.RowCount = 1;
        tlpFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFilter.Dock = DockStyle.Fill;
        tlpFilter.TabIndex = 0;
        tlpFilter.Controls.Add(lblFindBy, 0, 0);
        tlpFilter.Controls.Add(cbFilterBy, 1, 0);
        tlpFilter.Controls.Add(txtFilterValue, 2, 0);
        tlpFilter.Controls.Add(btnFind, 3, 0);
        tlpFilter.Controls.Add(btnAddNew, 4, 0);
        // 
        // lblFindBy
        // 
        lblFindBy.AutoSize = true;
        lblFindBy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFindBy.Margin = new Padding(3, 0, 8, 0);
        lblFindBy.ForeColor = Color.FromArgb(51, 65, 85);
        lblFindBy.Text = "بحث بواسطة:";
        lblFindBy.TextAlign = ContentAlignment.MiddleLeft;
        lblFindBy.Anchor = AnchorStyles.None;
        lblFindBy.TabIndex = 0;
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
        cbFilterBy.Items.AddRange(new object[] { "رقم المعهد", "رقم الترخيص" });
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.BorderStyle = BorderStyle.FixedSingle;
        txtFilterValue.Font = new Font("Segoe UI", 10F);
        txtFilterValue.ForeColor = Color.FromArgb(30, 41, 59);
        txtFilterValue.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFilterValue.Margin = new Padding(3, 3, 3, 3);
        txtFilterValue.MaxLength = 50;
        txtFilterValue.PlaceholderText = "أدخل قيمة البحث...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.TabIndex = 2;
        txtFilterValue.KeyPress += txtFilterValue_KeyPress;
        // 
        // btnFind
        // 
        btnFind.Dock = DockStyle.Fill;
        btnFind.Margin = new Padding(8, 14, 3, 14);
        btnFind.BackColor = Color.FromArgb(29, 78, 216);
        btnFind.FlatAppearance.BorderSize = 0;
        btnFind.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnFind.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnFind.ForeColor = Color.White;
        btnFind.Cursor = Cursors.Hand;
        btnFind.FlatStyle = FlatStyle.Flat;
        btnFind.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnFind.Text = "بحث";
        btnFind.UseVisualStyleBackColor = false;
        btnFind.TabIndex = 3;
        btnFind.Click += btnFind_Click;
        // 
        // btnAddNew
        // 
        btnAddNew.Dock = DockStyle.Fill;
        btnAddNew.Margin = new Padding(8, 14, 3, 14);
        btnAddNew.BackColor = Color.White;
        btnAddNew.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnAddNew.FlatAppearance.BorderSize = 1;
        btnAddNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnAddNew.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        btnAddNew.ForeColor = Color.FromArgb(51, 65, 85);
        btnAddNew.CausesValidation = false;
        btnAddNew.Cursor = Cursors.Hand;
        btnAddNew.FlatStyle = FlatStyle.Flat;
        btnAddNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddNew.Text = "+ جديد";
        btnAddNew.UseVisualStyleBackColor = false;
        btnAddNew.TabIndex = 4;
        btnAddNew.Click += btnAddNew_Click;
        // 
        // ctrlInstituteCard1
        // 
        ctrlInstituteCard1.Dock = DockStyle.Fill;
        ctrlInstituteCard1.Margin = new Padding(0, 0, 0, 0);
        ctrlInstituteCard1.TabIndex = 1;
        // 
        // ctrlInstituteCardWithFilter
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        MinimumSize = new Size(640, 290);
        Name = "ctrlInstituteCardWithFilter";
        RightToLeft = RightToLeft.Yes;
        Size = new Size(900, 290);
        Controls.Add(tlpMain);
        tlpFilter.ResumeLayout(false);
        tlpFilter.PerformLayout();
        pnlFilters.ResumeLayout(false);
        pnlFilters.PerformLayout();
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
