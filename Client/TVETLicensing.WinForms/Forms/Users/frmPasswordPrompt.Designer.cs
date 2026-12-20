#nullable enable
namespace TVETLicensing.WinForms.Forms.Users;

partial class frmPasswordPrompt
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Label lblPrompt = null!;
    private TextBox txtPassword = null!;
    private TableLayoutPanel tlpButtons = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;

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
        lblPrompt = new Label();
        txtPassword = new TextBox();
        tlpButtons = new TableLayoutPanel();
        btnOk = new Button();
        btnCancel = new Button();
        tlpMain.SuspendLayout();
        tlpButtons.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 3;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.BackColor = Color.White;
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Padding = new Padding(20, 12, 20, 8);
        tlpMain.TabIndex = 0;
        tlpMain.Controls.Add(lblPrompt, 0, 0);
        tlpMain.Controls.Add(txtPassword, 0, 1);
        tlpMain.Controls.Add(tlpButtons, 0, 2);
        // 
        // lblPrompt
        // 
        lblPrompt.AutoSize = false;
        lblPrompt.Dock = DockStyle.Fill;
        lblPrompt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPrompt.ForeColor = Color.FromArgb(51, 65, 85);
        lblPrompt.Text = "أدخل كلمة المرور:";
        lblPrompt.TextAlign = ContentAlignment.BottomLeft;
        lblPrompt.TabIndex = 0;
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Color.White;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.ForeColor = Color.FromArgb(30, 41, 59);
        txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Margin = new Padding(3, 3, 3, 3);
        txtPassword.MaxLength = 100;
        txtPassword.RightToLeft = RightToLeft.No;
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.TextAlign = HorizontalAlignment.Center;
        txtPassword.TabIndex = 1;
        // 
        // tlpButtons
        // 
        tlpButtons.ColumnCount = 3;
        tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tlpButtons.RowCount = 1;
        tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpButtons.Dock = DockStyle.Fill;
        tlpButtons.TabIndex = 2;
        tlpButtons.Controls.Add(btnOk, 1, 0);
        tlpButtons.Controls.Add(btnCancel, 2, 0);
        // 
        // btnOk
        // 
        btnOk.Dock = DockStyle.Fill;
        btnOk.Margin = new Padding(6, 6, 6, 6);
        btnOk.BackColor = Color.FromArgb(29, 78, 216);
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnOk.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnOk.ForeColor = Color.White;
        btnOk.Cursor = Cursors.Hand;
        btnOk.FlatStyle = FlatStyle.Flat;
        btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnOk.Text = "موافق";
        btnOk.UseVisualStyleBackColor = false;
        btnOk.TabIndex = 0;
        btnOk.Click += btnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.Dock = DockStyle.Fill;
        btnCancel.Margin = new Padding(6, 6, 6, 6);
        btnCancel.BackColor = Color.White;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
        btnCancel.CausesValidation = false;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancel.Text = "إلغاء";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.TabIndex = 1;
        // 
        // frmPasswordPrompt
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(420, 190);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimumSize = new Size(380, 190);
        Name = "frmPasswordPrompt";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterParent;
        Text = "تأكيد الهوية";
        AcceptButton = btnOk;
        CancelButton = btnCancel;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Controls.Add(tlpMain);
        tlpButtons.ResumeLayout(false);
        tlpButtons.PerformLayout();
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
