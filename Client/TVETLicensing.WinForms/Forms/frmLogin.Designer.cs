#nullable enable
namespace TVETLicensing.WinForms.Forms;

partial class frmLogin
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private Panel pnlBrand = null!;
    private TableLayoutPanel tlpBrand = null!;
    private PictureBox pbBanner = null!;
    private Label lblBrand = null!;
    private Label lblBrandSubtitle = null!;
    private Label lblBrandDescription = null!;
    private Label lblVersion = null!;
    private TableLayoutPanel tlpHost = null!;
    private TableLayoutPanel tlpLogin = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Button btnLogin = null!;
    private LinkLabel llRegisterAdmin = null!;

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
        pnlBrand = new Panel();
        tlpBrand = new TableLayoutPanel();
        pbBanner = new PictureBox();
        lblBrand = new Label();
        lblBrandSubtitle = new Label();
        lblBrandDescription = new Label();
        lblVersion = new Label();
        tlpHost = new TableLayoutPanel();
        tlpLogin = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        btnLogin = new Button();
        llRegisterAdmin = new LinkLabel();
        tlpMain.SuspendLayout();
        pnlBrand.SuspendLayout();
        tlpBrand.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pbBanner).BeginInit();
        tlpHost.SuspendLayout();
        tlpLogin.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 2;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        tlpMain.Controls.Add(pnlBrand, 1, 0);
        tlpMain.Controls.Add(tlpHost, 0, 0);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Location = new Point(0, 0);
        tlpMain.Margin = new Padding(0);
        tlpMain.Name = "tlpMain";
        tlpMain.RowCount = 1;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.Size = new Size(952, 666);
        tlpMain.TabIndex = 0;
        // 
        // pnlBrand
        // 
        pnlBrand.BackColor = Color.FromArgb(23, 63, 115);
        pnlBrand.Controls.Add(tlpBrand);
        pnlBrand.Dock = DockStyle.Fill;
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Margin = new Padding(0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new Size(362, 666);
        pnlBrand.TabIndex = 0;
        // 
        // tlpBrand
        // 
        tlpBrand.BackColor = Color.FromArgb(23, 63, 115);
        tlpBrand.ColumnCount = 1;
        tlpBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBrand.Controls.Add(pbBanner, 0, 0);
        tlpBrand.Controls.Add(lblBrand, 0, 1);
        tlpBrand.Controls.Add(lblBrandSubtitle, 0, 2);
        tlpBrand.Controls.Add(lblBrandDescription, 0, 3);
        tlpBrand.Controls.Add(lblVersion, 0, 5);
        tlpBrand.Dock = DockStyle.Fill;
        tlpBrand.Location = new Point(0, 0);
        tlpBrand.Margin = new Padding(4, 4, 4, 4);
        tlpBrand.Name = "tlpBrand";
        tlpBrand.RowCount = 6;
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Percent, 68F));
        tlpBrand.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tlpBrand.Size = new Size(362, 666);
        tlpBrand.TabIndex = 0;
        // 
        // pbBanner
        // 
        pbBanner.Dock = DockStyle.Fill;
        pbBanner.Image = Properties.Resources.banner;
        pbBanner.Location = new Point(62, 38);
        pbBanner.Margin = new Padding(62, 38, 62, 0);
        pbBanner.Name = "pbBanner";
        pbBanner.Size = new Size(238, 75);
        pbBanner.SizeMode = PictureBoxSizeMode.Zoom;
        pbBanner.TabIndex = 0;
        pbBanner.TabStop = false;
        // 
        // lblBrand
        // 
        lblBrand.Dock = DockStyle.Fill;
        lblBrand.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(4, 113);
        lblBrand.Margin = new Padding(4, 0, 4, 0);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(354, 80);
        lblBrand.TabIndex = 1;
        lblBrand.Text = "TVET";
        lblBrand.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblBrandSubtitle
        // 
        lblBrandSubtitle.Dock = DockStyle.Fill;
        lblBrandSubtitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBrandSubtitle.ForeColor = Color.White;
        lblBrandSubtitle.Location = new Point(4, 193);
        lblBrandSubtitle.Margin = new Padding(4, 0, 4, 0);
        lblBrandSubtitle.Name = "lblBrandSubtitle";
        lblBrandSubtitle.Size = new Size(354, 55);
        lblBrandSubtitle.TabIndex = 2;
        lblBrandSubtitle.Text = "Licensing System";
        lblBrandSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblBrandDescription
        // 
        lblBrandDescription.Dock = DockStyle.Fill;
        lblBrandDescription.Font = new Font("Segoe UI", 12F);
        lblBrandDescription.ForeColor = Color.FromArgb(219, 234, 254);
        lblBrandDescription.Location = new Point(15, 258);
        lblBrandDescription.Margin = new Padding(15, 10, 15, 0);
        lblBrandDescription.Name = "lblBrandDescription";
        lblBrandDescription.Size = new Size(332, 115);
        lblBrandDescription.TabIndex = 3;
        lblBrandDescription.Text = "نظام التعليم الفني والتدريب المهني\nإدارة المعاهد والتراخيص والشهادات";
        lblBrandDescription.TextAlign = ContentAlignment.TopCenter;
        // 
        // lblVersion
        // 
        lblVersion.Dock = DockStyle.Fill;
        lblVersion.Font = new Font("Segoe UI", 10F);
        lblVersion.ForeColor = Color.FromArgb(191, 219, 254);
        lblVersion.Location = new Point(4, 615);
        lblVersion.Margin = new Padding(4, 0, 4, 0);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(354, 51);
        lblVersion.TabIndex = 4;
        lblVersion.Text = "Version 1.0";
        lblVersion.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // tlpHost
        // 
        tlpHost.BackColor = Color.FromArgb(248, 250, 252);
        tlpHost.ColumnCount = 3;
        tlpHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpHost.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 525F));
        tlpHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpHost.Controls.Add(tlpLogin, 1, 1);
        tlpHost.Dock = DockStyle.Fill;
        tlpHost.Location = new Point(366, 4);
        tlpHost.Margin = new Padding(4, 4, 4, 4);
        tlpHost.Name = "tlpHost";
        tlpHost.RowCount = 3;
        tlpHost.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpHost.RowStyles.Add(new RowStyle());
        tlpHost.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpHost.Size = new Size(582, 658);
        tlpHost.TabIndex = 1;
        // 
        // tlpLogin
        // 
        tlpLogin.Anchor = AnchorStyles.None;
        tlpLogin.AutoSize = true;
        tlpLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpLogin.ColumnCount = 1;
        tlpLogin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 525F));
        tlpLogin.Controls.Add(lblTitle, 0, 0);
        tlpLogin.Controls.Add(lblSubtitle, 0, 1);
        tlpLogin.Controls.Add(lblUsername, 0, 2);
        tlpLogin.Controls.Add(txtUsername, 0, 3);
        tlpLogin.Controls.Add(lblPassword, 0, 4);
        tlpLogin.Controls.Add(txtPassword, 0, 5);
        tlpLogin.Controls.Add(chkShowPassword, 0, 6);
        tlpLogin.Controls.Add(btnLogin, 0, 7);
        tlpLogin.Controls.Add(llRegisterAdmin, 0, 8);
        tlpLogin.Location = new Point(33, 78);
        tlpLogin.Margin = new Padding(4, 4, 4, 4);
        tlpLogin.Name = "tlpLogin";
        tlpLogin.RowCount = 9;
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        tlpLogin.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tlpLogin.Size = new Size(517, 501);
        tlpLogin.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(23, 63, 115);
        lblTitle.Location = new Point(-4, 0);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(517, 65);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "تسجيل الدخول";
        lblTitle.TextAlign = ContentAlignment.BottomLeft;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 11F);
        lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblSubtitle.Location = new Point(-4, 65);
        lblSubtitle.Margin = new Padding(4, 0, 4, 0);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(517, 50);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "مرحباً بك، يرجى إدخال بياناتك للمتابعة";
        // 
        // lblUsername
        // 
        lblUsername.Dock = DockStyle.Fill;
        lblUsername.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
        lblUsername.Location = new Point(-4, 115);
        lblUsername.Margin = new Padding(4, 0, 4, 0);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(517, 42);
        lblUsername.TabIndex = 2;
        lblUsername.Text = "اسم المستخدم";
        lblUsername.TextAlign = ContentAlignment.BottomLeft;
        // 
        // txtUsername
        // 
        txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtUsername.BackColor = Color.White;
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 12F);
        txtUsername.ForeColor = Color.FromArgb(30, 41, 59);
        txtUsername.Location = new Point(-4, 169);
        txtUsername.Margin = new Padding(4, 4, 4, 4);
        txtUsername.MaxLength = 50;
        txtUsername.Name = "txtUsername";
        txtUsername.RightToLeft = RightToLeft.No;
        txtUsername.Size = new Size(517, 34);
        txtUsername.TabIndex = 3;
        txtUsername.TextAlign = HorizontalAlignment.Center;
        // 
        // lblPassword
        // 
        lblPassword.Dock = DockStyle.Fill;
        lblPassword.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblPassword.Location = new Point(-4, 215);
        lblPassword.Margin = new Padding(4, 0, 4, 0);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(517, 42);
        lblPassword.TabIndex = 4;
        lblPassword.Text = "كلمة المرور";
        lblPassword.TextAlign = ContentAlignment.BottomLeft;
        // 
        // txtPassword
        // 
        txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.BackColor = Color.White;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 12F);
        txtPassword.ForeColor = Color.FromArgb(30, 41, 59);
        txtPassword.Location = new Point(-4, 269);
        txtPassword.Margin = new Padding(4, 4, 4, 4);
        txtPassword.MaxLength = 50;
        txtPassword.Name = "txtPassword";
        txtPassword.RightToLeft = RightToLeft.No;
        txtPassword.Size = new Size(517, 34);
        txtPassword.TabIndex = 5;
        txtPassword.TextAlign = HorizontalAlignment.Center;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // chkShowPassword
        // 
        chkShowPassword.Dock = DockStyle.Fill;
        chkShowPassword.Font = new Font("Segoe UI", 10F);
        chkShowPassword.ForeColor = Color.FromArgb(51, 65, 85);
        chkShowPassword.Location = new Point(-4, 319);
        chkShowPassword.Margin = new Padding(4, 4, 4, 4);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(517, 42);
        chkShowPassword.TabIndex = 6;
        chkShowPassword.Text = "إظهار كلمة المرور";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(29, 78, 216);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 63, 115);
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(-4, 375);
        btnLogin.Margin = new Padding(4, 10, 4, 10);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(517, 58);
        btnLogin.TabIndex = 7;
        btnLogin.Text = "تسجيل الدخول";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // llRegisterAdmin
        // 
        llRegisterAdmin.ActiveLinkColor = Color.FromArgb(30, 64, 175);
        llRegisterAdmin.Dock = DockStyle.Fill;
        llRegisterAdmin.Font = new Font("Segoe UI", 10F);
        llRegisterAdmin.LinkColor = Color.FromArgb(29, 78, 216);
        llRegisterAdmin.Location = new Point(-4, 443);
        llRegisterAdmin.Margin = new Padding(4, 0, 4, 0);
        llRegisterAdmin.Name = "llRegisterAdmin";
        llRegisterAdmin.Size = new Size(517, 58);
        llRegisterAdmin.TabIndex = 8;
        llRegisterAdmin.TabStop = true;
        llRegisterAdmin.Text = "إنشاء حساب المدير الأول (متاح فقط عند عدم وجود مستخدمين)";
        llRegisterAdmin.TextAlign = ContentAlignment.MiddleLeft;
        llRegisterAdmin.LinkClicked += llRegisterAdmin_LinkClicked;
        // 
        // frmLogin
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(952, 666);
        Controls.Add(tlpMain);
        ForeColor = Color.FromArgb(51, 65, 85);
        Margin = new Padding(4, 4, 4, 4);
        MaximizeBox = false;
        MinimumSize = new Size(970, 713);
        Name = "frmLogin";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "تسجيل الدخول - نظام التعليم الفني والتدريب المهني";
        tlpMain.ResumeLayout(false);
        pnlBrand.ResumeLayout(false);
        tlpBrand.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pbBanner).EndInit();
        tlpHost.ResumeLayout(false);
        tlpHost.PerformLayout();
        tlpLogin.ResumeLayout(false);
        tlpLogin.PerformLayout();
        ResumeLayout(false);
    }
}
