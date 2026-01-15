namespace CKQuanLyPhongGym
{
    partial class FormForgotPassword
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
            label1 = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnSendCode = new Button();
            pnlResetContainer = new Panel();
            btnVerifyOTP = new Button();
            chkShowPass = new CheckBox();
            txtConfirmPass = new TextBox();
            txtNewPass = new TextBox();
            lblConfirmPass = new Label();
            lblNewPass = new Label();
            lblOTP = new Label();
            txtOTP = new TextBox();
            btnConfirmReset = new Button();
            lnkBackToLogin = new LinkLabel();
            panelOTP = new Panel();
            pnlResetContainer.SuspendLayout();
            panelOTP.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(58, 9);
            label1.Name = "label1";
            label1.Size = new Size(393, 45);
            label1.TabIndex = 0;
            label1.Text = "KHÔI PHỤC MẬT KHẨU";
            label1.Click += label1_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.ForeColor = Color.Black;
            lblEmail.Location = new Point(12, 75);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(128, 25);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email nhận mã";
            lblEmail.Click += lblEmail_Click;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(153, 73);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(346, 31);
            txtEmail.TabIndex = 2;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // btnSendCode
            // 
            btnSendCode.BackColor = Color.Silver;
            btnSendCode.ForeColor = Color.Blue;
            btnSendCode.Location = new Point(153, 112);
            btnSendCode.Name = "btnSendCode";
            btnSendCode.Size = new Size(97, 34);
            btnSendCode.TabIndex = 3;
            btnSendCode.Text = "Gửi mã";
            btnSendCode.UseVisualStyleBackColor = false;
            btnSendCode.Click += btnSendCode_Click;
            // 
            // pnlResetContainer
            // 
            pnlResetContainer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlResetContainer.Controls.Add(chkShowPass);
            pnlResetContainer.Controls.Add(txtConfirmPass);
            pnlResetContainer.Controls.Add(txtNewPass);
            pnlResetContainer.Controls.Add(lblConfirmPass);
            pnlResetContainer.Controls.Add(lblNewPass);
            pnlResetContainer.ForeColor = SystemColors.Control;
            pnlResetContainer.Location = new Point(9, 270);
            pnlResetContainer.Name = "pnlResetContainer";
            pnlResetContainer.Size = new Size(505, 140);
            pnlResetContainer.TabIndex = 4;
            pnlResetContainer.Paint += pnlResetContainer_Paint;
            // 
            // btnVerifyOTP
            // 
            btnVerifyOTP.BackColor = Color.DarkGray;
            btnVerifyOTP.ForeColor = Color.Blue;
            btnVerifyOTP.Location = new Point(144, 46);
            btnVerifyOTP.Name = "btnVerifyOTP";
            btnVerifyOTP.Size = new Size(112, 34);
            btnVerifyOTP.TabIndex = 7;
            btnVerifyOTP.Text = "Xác thực";
            btnVerifyOTP.UseVisualStyleBackColor = false;
            btnVerifyOTP.Click += btnVerifyOTP_Click;
            // 
            // chkShowPass
            // 
            chkShowPass.AutoSize = true;
            chkShowPass.ForeColor = Color.Black;
            chkShowPass.Location = new Point(144, 50);
            chkShowPass.Name = "chkShowPass";
            chkShowPass.Size = new Size(153, 29);
            chkShowPass.TabIndex = 6;
            chkShowPass.Text = "Hiện mật khẩu";
            chkShowPass.UseVisualStyleBackColor = true;
            chkShowPass.CheckedChanged += chkShowPass_CheckedChanged;
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Location = new Point(144, 91);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.Size = new Size(346, 31);
            txtConfirmPass.TabIndex = 5;
            txtConfirmPass.UseSystemPasswordChar = true;
            txtConfirmPass.TextChanged += txtConfirmPass_TextChanged;
            // 
            // txtNewPass
            // 
            txtNewPass.Location = new Point(144, 13);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(346, 31);
            txtNewPass.TabIndex = 4;
            txtNewPass.UseSystemPasswordChar = true;
            txtNewPass.TextChanged += txtNewPass_TextChanged;
            // 
            // lblConfirmPass
            // 
            lblConfirmPass.AutoSize = true;
            lblConfirmPass.ForeColor = Color.Black;
            lblConfirmPass.Location = new Point(10, 91);
            lblConfirmPass.Name = "lblConfirmPass";
            lblConfirmPass.Size = new Size(77, 25);
            lblConfirmPass.TabIndex = 3;
            lblConfirmPass.Text = "Nhập lại";
            lblConfirmPass.Click += lblConfirmPass_Click;
            // 
            // lblNewPass
            // 
            lblNewPass.AutoSize = true;
            lblNewPass.ForeColor = Color.Black;
            lblNewPass.Location = new Point(10, 13);
            lblNewPass.Name = "lblNewPass";
            lblNewPass.Size = new Size(122, 25);
            lblNewPass.TabIndex = 2;
            lblNewPass.Text = "Mật khẩu mới";
            lblNewPass.Click += lblNewPass_Click;
            // 
            // lblOTP
            // 
            lblOTP.AutoSize = true;
            lblOTP.ForeColor = Color.Black;
            lblOTP.Location = new Point(10, 15);
            lblOTP.Name = "lblOTP";
            lblOTP.Size = new Size(74, 25);
            lblOTP.TabIndex = 1;
            lblOTP.Text = "Mã OTP";
            lblOTP.Click += label2_Click;
            // 
            // txtOTP
            // 
            txtOTP.Location = new Point(144, 9);
            txtOTP.MaxLength = 6;
            txtOTP.Name = "txtOTP";
            txtOTP.PlaceholderText = "Nhập mã OTP...";
            txtOTP.Size = new Size(346, 31);
            txtOTP.TabIndex = 0;
            txtOTP.TextAlign = HorizontalAlignment.Center;
            txtOTP.TextChanged += txtOTP_TextChanged;
            // 
            // btnConfirmReset
            // 
            btnConfirmReset.BackColor = Color.Black;
            btnConfirmReset.Dock = DockStyle.Bottom;
            btnConfirmReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnConfirmReset.ForeColor = Color.White;
            btnConfirmReset.Location = new Point(0, 498);
            btnConfirmReset.Name = "btnConfirmReset";
            btnConfirmReset.Size = new Size(525, 34);
            btnConfirmReset.TabIndex = 5;
            btnConfirmReset.Text = "XÁC NHẬN ĐỔI MẬT KHẨU";
            btnConfirmReset.UseVisualStyleBackColor = false;
            btnConfirmReset.Click += btnConfirmReset_Click;
            // 
            // lnkBackToLogin
            // 
            lnkBackToLogin.AutoSize = true;
            lnkBackToLogin.Location = new Point(153, 443);
            lnkBackToLogin.Name = "lnkBackToLogin";
            lnkBackToLogin.Size = new Size(169, 25);
            lnkBackToLogin.TabIndex = 6;
            lnkBackToLogin.TabStop = true;
            lnkBackToLogin.Text = "Quay lại Đăng nhập";
            lnkBackToLogin.LinkClicked += lnkBackToLogin_LinkClicked;
            // 
            // panelOTP
            // 
            panelOTP.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelOTP.BackColor = Color.White;
            panelOTP.Controls.Add(txtOTP);
            panelOTP.Controls.Add(btnVerifyOTP);
            panelOTP.Controls.Add(lblOTP);
            panelOTP.ForeColor = SystemColors.Control;
            panelOTP.Location = new Point(9, 157);
            panelOTP.Name = "panelOTP";
            panelOTP.Size = new Size(505, 94);
            panelOTP.TabIndex = 8;
            panelOTP.Paint += panel1_Paint;
            // 
            // FormForgotPassword
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(525, 532);
            Controls.Add(panelOTP);
            Controls.Add(lnkBackToLogin);
            Controls.Add(btnConfirmReset);
            Controls.Add(pnlResetContainer);
            Controls.Add(btnSendCode);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(label1);
            ForeColor = Color.Red;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormForgotPassword";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quên mật khẩu";
            TopMost = true;
            Load += FormForgotPassword_Load;
            pnlResetContainer.ResumeLayout(false);
            pnlResetContainer.PerformLayout();
            panelOTP.ResumeLayout(false);
            panelOTP.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnSendCode;
        private Panel pnlResetContainer;
        private Label lblOTP;
        private TextBox txtOTP;
        private TextBox txtConfirmPass;
        private TextBox txtNewPass;
        private Label lblConfirmPass;
        private Label lblNewPass;
        private CheckBox chkShowPass;
        private Button btnConfirmReset;
        private LinkLabel lnkBackToLogin;
        private Button btnVerifyOTP;
        private Panel panelOTP;
    }
}