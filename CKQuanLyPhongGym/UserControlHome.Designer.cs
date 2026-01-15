namespace CKQuanLyPhongGym
{
    partial class UserControlHome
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlHome));
            pictureBoxHome = new PictureBox();
            lblHome = new Label();
            lblGym = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHome).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxHome
            // 
            pictureBoxHome.Dock = DockStyle.Fill;
            pictureBoxHome.Location = new Point(0, 0);
            pictureBoxHome.Name = "pictureBoxHome";
            pictureBoxHome.Size = new Size(1039, 523);
            pictureBoxHome.TabIndex = 0;
            pictureBoxHome.TabStop = false;
            pictureBoxHome.Click += pictureBoxHome_Click;
            // 
            // lblHome
            // 
            lblHome.AutoSize = true;
            lblHome.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblHome.ForeColor = Color.Red;
            lblHome.Location = new Point(150, 23);
            lblHome.Name = "lblHome";
            lblHome.Size = new Size(723, 54);
            lblHome.TabIndex = 1;
            lblHome.Text = "CHÀO MỪNG ĐẾN VỚI GYM MASTER";
            lblHome.Click += lblHome_Click;
            // 
            // lblGym
            // 
            lblGym.AutoSize = true;
            lblGym.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblGym.ForeColor = Color.Cyan;
            lblGym.Location = new Point(106, 98);
            lblGym.Name = "lblGym";
            lblGym.Size = new Size(829, 364);
            lblGym.TabIndex = 2;
            lblGym.Text = resources.GetString("lblGym.Text");
            lblGym.Click += lblGym_Click;
            // 
            // UserControlHome
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            Controls.Add(lblGym);
            Controls.Add(lblHome);
            Controls.Add(pictureBoxHome);
            Name = "UserControlHome";
            Size = new Size(1039, 523);
            ((System.ComponentModel.ISupportInitialize)pictureBoxHome).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxHome;
        private Label lblHome;
        private Label lblGym;
    }
}
