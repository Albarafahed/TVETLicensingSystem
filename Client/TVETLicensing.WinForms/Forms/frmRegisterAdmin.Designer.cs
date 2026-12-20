#nullable enable
namespace TVETLicensing.WinForms.Forms;

partial class frmRegisterAdmin
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Panel pnlContent = null!;
    private TableLayoutPanel tlpFields = null!;
    private Label lblFullNameCaption = null!;
    private TextBox txtFullName = null!;
    private Label lblUsernameCaption = null!;
    private TextBox txtUsername = null!;
    private Label lblEmailCaption = null!;
    private TextBox txtEmail = null!;
    private Label lblPasswordCaption = null!;
    private TextBox txtPassword = null!;
    private Label lblConfirmCaption = null!;
    private TextBox txtConfirm = null!;
    private Panel pnlFooter = null!;
    private TableLayoutPanel tlpFooter = null!;
    private Button btnSave = null!;
    private Button btnClose = null!;
    private ErrorProvider errorProvider1 = null!;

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
        pnlContent = new Panel();
        tlpFields = new TableLayoutPanel();
        lblFullNameCaption = new Label();
        txtFullName = new TextBox();
        lblUsernameCaption = new Label();
        txtUsername = new TextBox();
        lblEmailCaption = new Label();
        txtEmail = new TextBox();
        lblPasswordCaption = new Label();
        txtPassword = new TextBox();
        lblConfirmCaption = new Label();
        txtConfirm = new TextBox();
        pnlFooter = new Panel();
        tlpFooter = new TableLayoutPanel();
        btnSave = new Button();
        btnClose = new Button();
        errorProvider1 = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        tlpMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        tlpFields.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpFooter.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowCount = 3;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        tlpMain.BackColor = Color.FromArgb(248, 250, 252);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Margin = new Padding(0, 0, 0, 0);
        tlpMain.TabIndex = 0;
        tlpMain.Controls.Add(pnlHeader, 0, 0);
        tlpMain.Controls.Add(pnlContent, 0, 1);
        tlpMain.Controls.Add(pnlFooter, 0, 2);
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
        tlpHeader.RowCount = 1;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHeader.ColumnCount = 1;
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.TabIndex = 0;
        tlpHeader.Controls.Add(lblTitle, 0, 0);
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = false;
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Text = "إنشاء حساب المدير الأول";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.AutoScroll = true;
        pnlContent.BackColor = Color.White;
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Margin = new Padding(0, 0, 0, 0);
        pnlContent.Padding = new Padding(28, 16, 28, 8);
        pnlContent.TabIndex = 1;
        pnlContent.Controls.Add(tlpFields);
        // 
        // tlpFields
        // 
        tlpFields.ColumnCount = 2;
        tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFields.RowCount = 5;
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpFields.AutoSize = true;
        tlpFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpFields.Dock = DockStyle.Top;
        tlpFields.TabIndex = 0;
        tlpFields.Controls.Add(lblFullNameCaption, 0, 0);
        tlpFields.Controls.Add(txtFullName, 1, 0);
        tlpFields.Controls.Add(lblUsernameCaption, 0, 1);
        tlpFields.Controls.Add(txtUsername, 1, 1);
        tlpFields.Controls.Add(lblEmailCaption, 0, 2);
        tlpFields.Controls.Add(txtEmail, 1, 2);
        tlpFields.Controls.Add(lblPasswordCaption, 0, 3);
        tlpFields.Controls.Add(txtPassword, 1, 3);
        tlpFields.Controls.Add(lblConfirmCaption, 0, 4);
        tlpFields.Controls.Add(txtConfirm, 1, 4);
        // 
        // lblFullNameCaption
        // 
        lblFullNameCaption.AutoSize = false;
        lblFullNameCaption.Dock = DockStyle.Fill;
        lblFullNameCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFullNameCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblFullNameCaption.Text = "الاسم الكامل *";
        lblFullNameCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblFullNameCaption.TabIndex = 0;
        // 
        // txtFullName
        // 
        txtFullName.BackColor = Color.White;
        txtFullName.BorderStyle = BorderStyle.FixedSingle;
        txtFullName.Font = new Font("Segoe UI", 10F);
        txtFullName.ForeColor = Color.FromArgb(30, 41, 59);
        txtFullName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFullName.Margin = new Padding(3, 3, 3, 3);
        txtFullName.MaxLength = 150;
        txtFullName.PlaceholderText = "أدخل الاسم الكامل";
        txtFullName.RightToLeft = RightToLeft.Yes;
        txtFullName.TextAlign = HorizontalAlignment.Center;
        txtFullName.TabIndex = 1;
        txtFullName.Validating += ValidateRequired;
        // 
        // lblUsernameCaption
        // 
        lblUsernameCaption.AutoSize = false;
        lblUsernameCaption.Dock = DockStyle.Fill;
        lblUsernameCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblUsernameCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblUsernameCaption.Text = "اسم المستخدم *";
        lblUsernameCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblUsernameCaption.TabIndex = 2;
        // 
        // txtUsername
        // 
        txtUsername.BackColor = Color.White;
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 10F);
        txtUsername.ForeColor = Color.FromArgb(30, 41, 59);
        txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtUsername.Margin = new Padding(3, 3, 3, 3);
        txtUsername.MaxLength = 50;
        txtUsername.PlaceholderText = "أدخل اسم المستخدم";
        txtUsername.RightToLeft = RightToLeft.No;
        txtUsername.TextAlign = HorizontalAlignment.Center;
        txtUsername.TabIndex = 3;
        txtUsername.Validating += ValidateRequired;
        // 
        // lblEmailCaption
        // 
        lblEmailCaption.AutoSize = false;
        lblEmailCaption.Dock = DockStyle.Fill;
        lblEmailCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEmailCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblEmailCaption.Text = "البريد الإلكتروني *";
        lblEmailCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblEmailCaption.TabIndex = 4;
        // 
        // txtEmail
        // 
        txtEmail.BackColor = Color.White;
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.ForeColor = Color.FromArgb(30, 41, 59);
        txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtEmail.Margin = new Padding(3, 3, 3, 3);
        txtEmail.MaxLength = 150;
        txtEmail.PlaceholderText = "name@example.com";
        txtEmail.RightToLeft = RightToLeft.No;
        txtEmail.TextAlign = HorizontalAlignment.Center;
        txtEmail.TabIndex = 5;
        txtEmail.Validating += ValidateRequired;
        // 
        // lblPasswordCaption
        // 
        lblPasswordCaption.AutoSize = false;
        lblPasswordCaption.Dock = DockStyle.Fill;
        lblPasswordCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPasswordCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblPasswordCaption.Text = "كلمة المرور *";
        lblPasswordCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblPasswordCaption.TabIndex = 6;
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
        txtPassword.PlaceholderText = "8 أحرف على الأقل";
        txtPassword.RightToLeft = RightToLeft.No;
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.TextAlign = HorizontalAlignment.Center;
        txtPassword.TabIndex = 7;
        txtPassword.Validating += ValidateRequired;
        // 
        // lblConfirmCaption
        // 
        lblConfirmCaption.AutoSize = false;
        lblConfirmCaption.Dock = DockStyle.Fill;
        lblConfirmCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblConfirmCaption.ForeColor = Color.FromArgb(51, 65, 85);
        lblConfirmCaption.Text = "تأكيد كلمة المرور *";
        lblConfirmCaption.TextAlign = ContentAlignment.MiddleLeft;
        lblConfirmCaption.TabIndex = 8;
        // 
        // txtConfirm
        // 
        txtConfirm.BackColor = Color.White;
        txtConfirm.BorderStyle = BorderStyle.FixedSingle;
        txtConfirm.Font = new Font("Segoe UI", 10F);
        txtConfirm.ForeColor = Color.FromArgb(30, 41, 59);
        txtConfirm.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtConfirm.Margin = new Padding(3, 3, 3, 3);
        txtConfirm.MaxLength = 100;
        txtConfirm.PlaceholderText = "أعد إدخال كلمة المرور";
        txtConfirm.RightToLeft = RightToLeft.No;
        txtConfirm.UseSystemPasswordChar = true;
        txtConfirm.TextAlign = HorizontalAlignment.Center;
        txtConfirm.TabIndex = 9;
        txtConfirm.Validating += ValidateRequired;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(241, 245, 249);
        pnlFooter.Dock = DockStyle.Fill;
        pnlFooter.Margin = new Padding(0, 0, 0, 0);
        pnlFooter.Padding = new Padding(24, 0, 24, 0);
        pnlFooter.TabIndex = 2;
        pnlFooter.Controls.Add(tlpFooter);
        // 
        // tlpFooter
        // 
        tlpFooter.ColumnCount = 3;
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpFooter.RowCount = 1;
        tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFooter.Dock = DockStyle.Fill;
        tlpFooter.TabIndex = 0;
        tlpFooter.Controls.Add(btnSave, 1, 0);
        tlpFooter.Controls.Add(btnClose, 2, 0);
        // 
        // btnSave
        // 
        btnSave.Dock = DockStyle.Fill;
        btnSave.Margin = new Padding(6, 12, 6, 12);
        btnSave.BackColor = Color.FromArgb(29, 78, 216);
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnSave.ForeColor = Color.White;
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Text = "إنشاء الحساب";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.TabIndex = 0;
        btnSave.Click += btnSave_Click;
        // 
        // btnClose
        // 
        btnClose.Dock = DockStyle.Fill;
        btnClose.Margin = new Padding(6, 12, 6, 12);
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
        // errorProvider1
        // 
        errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider1.ContainerControl = this;
        errorProvider1.SetIconAlignment(txtFullName, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtUsername, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtEmail, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtPassword, ErrorIconAlignment.MiddleLeft);
        errorProvider1.SetIconAlignment(txtConfirm, ErrorIconAlignment.MiddleLeft);
        // 
        // frmRegisterAdmin
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(640, 424);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(51, 65, 85);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimumSize = new Size(560, 424);
        Name = "frmRegisterAdmin";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterParent;
        Text = "إنشاء حساب المدير";
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        CancelButton = btnClose;
        AcceptButton = btnSave;
        Controls.Add(tlpMain);
        Load += frmRegisterAdmin_Load;
        tlpFooter.ResumeLayout(false);
        tlpFooter.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        tlpFields.ResumeLayout(false);
        tlpFields.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        tlpHeader.ResumeLayout(false);
        tlpHeader.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
