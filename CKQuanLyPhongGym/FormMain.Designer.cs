namespace CKQuanLyPhongGym
{
    partial class formMain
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
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblTime = new Label();
            lblUser = new Label();
            lblTitle = new Label();
            pnlLogo = new Panel();
            lblLogo = new Label();
            pictureBoxLogo = new PictureBox();
            pnlSidebar = new Panel();
            btnRegisterpackage = new Button();
            btnRevenue = new Button();
            btnExit = new Button();
            btnSchedule = new Button();
            btnEquipment = new Button();
            btnStaff = new Button();
            btnPackage = new Button();
            btnMember = new Button();
            btnMenu = new Button();
            pnlBody = new Panel();
            timerClock = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.DimGray;
            pnlHeader.Controls.Add(lblTime);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1258, 141);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTime.ForeColor = Color.White;
            lblTime.Location = new Point(934, 100);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(287, 32);
            lblTime.TabIndex = 4;
            lblTime.Text = "dd/MM/yyyy HH:mm:ss";
            lblTime.Click += lblTime_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(934, 50);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(163, 41);
            lblUser.TabIndex = 3;
            lblUser.Text = "Xin chào :";
            lblUser.Click += lblUser_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(256, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(264, 54);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "TRANG CHỦ";
            lblTitle.Click += lblTitle_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Controls.Add(pictureBoxLogo);
            pnlLogo.Dock = DockStyle.Left;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(219, 141);
            pnlLogo.TabIndex = 1;
            pnlLogo.Paint += pnlLogo_Paint;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.FromArgb(64, 64, 64);
            lblLogo.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblLogo.ForeColor = Color.Lime;
            lblLogo.Location = new Point(48, 78);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(117, 54);
            lblLogo.TabIndex = 2;
            lblLogo.Text = "GYM";
            lblLogo.Click += lblLogo_Click;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxLogo.Dock = DockStyle.Fill;
            pictureBoxLogo.Image = Properties.Resources.istockphoto_1264068432_170667a1;
            pictureBoxLogo.Location = new Point(0, 0);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(219, 141);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 2;
            pictureBoxLogo.TabStop = false;
            pictureBoxLogo.Click += pictureBoxLogo_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(btnRegisterpackage);
            pnlSidebar.Controls.Add(btnRevenue);
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Controls.Add(btnSchedule);
            pnlSidebar.Controls.Add(btnEquipment);
            pnlSidebar.Controls.Add(btnStaff);
            pnlSidebar.Controls.Add(btnPackage);
            pnlSidebar.Controls.Add(btnMember);
            pnlSidebar.Controls.Add(btnMenu);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 141);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(219, 523);
            pnlSidebar.TabIndex = 1;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // btnRegisterpackage
            // 
            btnRegisterpackage.BackColor = Color.Cyan;
            btnRegisterpackage.Dock = DockStyle.Top;
            btnRegisterpackage.FlatStyle = FlatStyle.Flat;
            btnRegisterpackage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnRegisterpackage.ForeColor = Color.Black;
            btnRegisterpackage.Location = new Point(0, 350);
            btnRegisterpackage.Name = "btnRegisterpackage";
            btnRegisterpackage.Size = new Size(219, 50);
            btnRegisterpackage.TabIndex = 0;
            btnRegisterpackage.Text = "Đăng ký gói tập";
            btnRegisterpackage.UseVisualStyleBackColor = false;
            btnRegisterpackage.Click += button1_Click;
            // 
            // btnRevenue
            // 
            btnRevenue.BackColor = Color.Blue;
            btnRevenue.Dock = DockStyle.Top;
            btnRevenue.FlatStyle = FlatStyle.Flat;
            btnRevenue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnRevenue.ForeColor = Color.Black;
            btnRevenue.Location = new Point(0, 300);
            btnRevenue.Name = "btnRevenue";
            btnRevenue.Size = new Size(219, 50);
            btnRevenue.TabIndex = 2;
            btnRevenue.Text = "Thống kê";
            btnRevenue.UseVisualStyleBackColor = false;
            btnRevenue.Click += btnRevenue_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Black;
            btnExit.Dock = DockStyle.Bottom;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnExit.ForeColor = Color.Transparent;
            btnExit.Location = new Point(0, 473);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(219, 50);
            btnExit.TabIndex = 8;
            btnExit.Text = "Đăng xuất";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnSchedule
            // 
            btnSchedule.BackColor = Color.FromArgb(255, 128, 0);
            btnSchedule.Dock = DockStyle.Top;
            btnSchedule.FlatStyle = FlatStyle.Flat;
            btnSchedule.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnSchedule.ForeColor = Color.Black;
            btnSchedule.Location = new Point(0, 250);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(219, 50);
            btnSchedule.TabIndex = 7;
            btnSchedule.Text = "Lịch tập";
            btnSchedule.UseVisualStyleBackColor = false;
            btnSchedule.Click += btnSchedule_Click;
            // 
            // btnEquipment
            // 
            btnEquipment.BackColor = Color.Yellow;
            btnEquipment.Dock = DockStyle.Top;
            btnEquipment.FlatStyle = FlatStyle.Flat;
            btnEquipment.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnEquipment.ForeColor = Color.Black;
            btnEquipment.Location = new Point(0, 200);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.Size = new Size(219, 50);
            btnEquipment.TabIndex = 6;
            btnEquipment.Text = "Thiết bị";
            btnEquipment.UseVisualStyleBackColor = false;
            btnEquipment.Click += btnEquipment_Click;
            // 
            // btnStaff
            // 
            btnStaff.BackColor = Color.Silver;
            btnStaff.Dock = DockStyle.Top;
            btnStaff.FlatStyle = FlatStyle.Flat;
            btnStaff.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnStaff.ForeColor = Color.Black;
            btnStaff.Location = new Point(0, 150);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(219, 50);
            btnStaff.TabIndex = 5;
            btnStaff.Text = "Nhân viên";
            btnStaff.UseVisualStyleBackColor = false;
            btnStaff.Click += button4_Click;
            // 
            // btnPackage
            // 
            btnPackage.BackColor = Color.Fuchsia;
            btnPackage.Dock = DockStyle.Top;
            btnPackage.FlatStyle = FlatStyle.Flat;
            btnPackage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnPackage.ForeColor = Color.Black;
            btnPackage.Location = new Point(0, 100);
            btnPackage.Name = "btnPackage";
            btnPackage.Size = new Size(219, 50);
            btnPackage.TabIndex = 4;
            btnPackage.Text = "Gói tập";
            btnPackage.UseVisualStyleBackColor = false;
            btnPackage.Click += btnPackage_Click;
            // 
            // btnMember
            // 
            btnMember.BackColor = Color.Lime;
            btnMember.Dock = DockStyle.Top;
            btnMember.FlatStyle = FlatStyle.Flat;
            btnMember.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnMember.ForeColor = Color.Black;
            btnMember.Location = new Point(0, 50);
            btnMember.Name = "btnMember";
            btnMember.Size = new Size(219, 50);
            btnMember.TabIndex = 3;
            btnMember.Text = "Hội viên";
            btnMember.UseVisualStyleBackColor = false;
            btnMember.Click += btnMember_Click;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.Red;
            btnMenu.Dock = DockStyle.Top;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnMenu.ForeColor = Color.Black;
            btnMenu.Location = new Point(0, 0);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(219, 50);
            btnMenu.TabIndex = 2;
            btnMenu.Text = "Trang chủ";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = SystemColors.GradientInactiveCaption;
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(219, 141);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(1039, 523);
            pnlBody.TabIndex = 2;
            pnlBody.Paint += pnlBody_Paint;
            // 
            // timerClock
            // 
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            // 
            // formMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1258, 664);
            Controls.Add(pnlBody);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Name = "formMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Phòng Gym";
            Load += formMain_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlLogo;
        private Label lblTitle;
        private Label lblLogo;
        private PictureBox pictureBoxLogo;
        private Label lblUser;
        private Panel pnlSidebar;
        private Button btnMenu;
        private Button btnExit;
        private Button btnSchedule;
        private Button btnEquipment;
        private Button btnStaff;
        private Button btnPackage;
        private Button btnMember;
        private Button btnRevenue;
        private Panel pnlBody;
        private Label lblTime;
        private System.Windows.Forms.Timer timerClock;
        private Button btnRegisterpackage;
    }
}