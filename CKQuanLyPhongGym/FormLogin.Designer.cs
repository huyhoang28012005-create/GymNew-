namespace CKQuanLyPhongGym
{
    partial class frmLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            pnlLogo = new Panel();
            lblSlogan = new Label();
            lblWelcome = new Label();
            pictureBoxLogo = new PictureBox();
            pnlLogin = new Panel();
            lnkForgot = new LinkLabel();
            lnkRegister = new LinkLabel();
            checkBoxPass = new CheckBox();
            btnExit = new Button();
            btnLogin = new Button();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            lblError = new Label();
            lblPassword = new Label();
            lblUsername = new Label();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(152, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(188, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP";
            lblTitle.Click += lblTitle_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblSlogan);
            pnlLogo.Controls.Add(lblWelcome);
            pnlLogo.Controls.Add(pictureBoxLogo);
            pnlLogo.Dock = DockStyle.Left;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(304, 383);
            pnlLogo.TabIndex = 1;
            pnlLogo.Paint += panel1_Paint;
            // 
            // lblSlogan
            // 
            lblSlogan.AutoSize = true;
            lblSlogan.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblSlogan.Location = new Point(24, 344);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(245, 21);
            lblSlogan.TabIndex = 2;
            lblSlogan.Text = "Quản lý phòng tập chuyên nghiệp";
            lblSlogan.Click += lblSlogan_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblWelcome.Location = new Point(54, 294);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(189, 30);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Gym Master Pro";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Dock = DockStyle.Top;
            pictureBoxLogo.Image = Properties.Resources.mau_logo_gym_dep_an_tuong_11;
            pictureBoxLogo.Location = new Point(0, 0);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(304, 282);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            pictureBoxLogo.Click += pictureBoxLogo_Click;
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(lnkForgot);
            pnlLogin.Controls.Add(lnkRegister);
            pnlLogin.Controls.Add(checkBoxPass);
            pnlLogin.Controls.Add(btnExit);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblError);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Dock = DockStyle.Fill;
            pnlLogin.Location = new Point(304, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(496, 383);
            pnlLogin.TabIndex = 2;
            pnlLogin.Paint += panel2_Paint;
            // 
            // lnkForgot
            // 
            lnkForgot.AutoSize = true;
            lnkForgot.Location = new Point(236, 294);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(134, 25);
            lnkForgot.TabIndex = 10;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Quên mật khẩu";
            lnkForgot.LinkClicked += lnkForgot_LinkClicked;
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.Location = new Point(152, 294);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(78, 25);
            lnkRegister.TabIndex = 9;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "Đăng ký";
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            // 
            // checkBoxPass
            // 
            checkBoxPass.AutoSize = true;
            checkBoxPass.Location = new Point(152, 181);
            checkBoxPass.Name = "checkBoxPass";
            checkBoxPass.Size = new Size(153, 29);
            checkBoxPass.TabIndex = 8;
            checkBoxPass.Text = "Hiện mật khẩu";
            checkBoxPass.UseVisualStyleBackColor = true;
            checkBoxPass.CheckedChanged += checkBoxPass_CheckedChanged;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(367, 233);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 7;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(152, 233);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(112, 34);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(152, 144);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(327, 31);
            txtPassword.TabIndex = 5;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(152, 95);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(327, 31);
            txtUsername.TabIndex = 4;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Location = new Point(152, 340);
            lblError.Name = "lblError";
            lblError.Size = new Size(123, 25);
            lblError.TabIndex = 3;
            lblError.Text = "Thông báo lỗi";
            lblError.Click += lblError_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(16, 150);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(86, 25);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Mật khẩu";
            lblPassword.Click += lblPassword_Click;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(16, 98);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(129, 25);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Tên đăng nhập";
            lblUsername.Click += lblUsername_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 383);
            Controls.Add(pnlLogin);
            Controls.Add(pnlLogo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống";
            Load += frmLogin_Load;
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Panel pnlLogo;
        private Panel pnlLogin;
        private Label lblError;
        private Label lblPassword;
        private Label lblUsername;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private CheckBox checkBoxPass;
        private Button btnExit;
        private Button btnLogin;
        private LinkLabel lnkForgot;
        private LinkLabel lnkRegister;
        private Label lblSlogan;
        private Label lblWelcome;
        private PictureBox pictureBoxLogo;
    }
}