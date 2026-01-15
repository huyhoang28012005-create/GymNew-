namespace CKQuanLyPhongGym
{
    partial class UserControlRegisterpackage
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
            label1 = new Label();
            grpMemberInfo = new GroupBox();
            btnFind = new Button();
            txtSearchMember = new TextBox();
            lblCurrentPackage = new Label();
            lblName = new Label();
            lblSearchMember = new Label();
            grpPackageInfo = new GroupBox();
            txtDescription = new TextBox();
            label8 = new Label();
            txtDuration = new TextBox();
            lblDuration = new Label();
            txtPrice = new TextBox();
            label3 = new Label();
            cboPackage = new ComboBox();
            label2 = new Label();
            grpPayment = new GroupBox();
            txtNote = new TextBox();
            lblNote = new Label();
            btnReset = new Button();
            btnRegister = new Button();
            cboPaymentMethod = new ComboBox();
            label7 = new Label();
            lblFinalPrice = new Label();
            numDiscount = new NumericUpDown();
            label6 = new Label();
            dtpEndDate = new DateTimePicker();
            label5 = new Label();
            dtpStartDate = new DateTimePicker();
            label4 = new Label();
            grpHistory = new GroupBox();
            dgvRegister = new DataGridView();
            grpMemberInfo.SuspendLayout();
            grpPackageInfo.SuspendLayout();
            grpPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            grpHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRegister).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(713, 54);
            label1.TabIndex = 0;
            label1.Text = "ĐĂNG KÝ GÓI TẬP VÀ THANH TOÁN\r\n";
            label1.Click += label1_Click;
            // 
            // grpMemberInfo
            // 
            grpMemberInfo.Controls.Add(btnFind);
            grpMemberInfo.Controls.Add(txtSearchMember);
            grpMemberInfo.Controls.Add(lblCurrentPackage);
            grpMemberInfo.Controls.Add(lblName);
            grpMemberInfo.Controls.Add(lblSearchMember);
            grpMemberInfo.Dock = DockStyle.Top;
            grpMemberInfo.Location = new Point(0, 54);
            grpMemberInfo.Name = "grpMemberInfo";
            grpMemberInfo.Size = new Size(1039, 77);
            grpMemberInfo.TabIndex = 1;
            grpMemberInfo.TabStop = false;
            grpMemberInfo.Text = "Thông tin Hội viên";
            grpMemberInfo.Enter += grpMemberInfo_Enter;
            // 
            // btnFind
            // 
            btnFind.ForeColor = Color.Black;
            btnFind.Location = new Point(442, 25);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(112, 34);
            btnFind.TabIndex = 4;
            btnFind.Text = "Tìm";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // txtSearchMember
            // 
            txtSearchMember.Location = new Point(163, 27);
            txtSearchMember.Name = "txtSearchMember";
            txtSearchMember.Size = new Size(264, 31);
            txtSearchMember.TabIndex = 3;
            txtSearchMember.TextChanged += txtSearchMember_TextChanged;
            // 
            // lblCurrentPackage
            // 
            lblCurrentPackage.AutoSize = true;
            lblCurrentPackage.ForeColor = Color.Black;
            lblCurrentPackage.Location = new Point(852, 30);
            lblCurrentPackage.Name = "lblCurrentPackage";
            lblCurrentPackage.Size = new Size(101, 25);
            lblCurrentPackage.TabIndex = 2;
            lblCurrentPackage.Text = "Gói hiện tại";
            lblCurrentPackage.Click += lblCurrentPackage_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(582, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(66, 25);
            lblName.TabIndex = 1;
            lblName.Text = "Họ tên";
            lblName.Click += lblName_Click;
            // 
            // lblSearchMember
            // 
            lblSearchMember.AutoSize = true;
            lblSearchMember.ForeColor = Color.Black;
            lblSearchMember.Location = new Point(6, 27);
            lblSearchMember.Name = "lblSearchMember";
            lblSearchMember.Size = new Size(151, 25);
            lblSearchMember.TabIndex = 0;
            lblSearchMember.Text = "Tìm theo SĐT/Mã";
            lblSearchMember.Click += lblSearchMember_Click;
            // 
            // grpPackageInfo
            // 
            grpPackageInfo.Controls.Add(txtDescription);
            grpPackageInfo.Controls.Add(label8);
            grpPackageInfo.Controls.Add(txtDuration);
            grpPackageInfo.Controls.Add(lblDuration);
            grpPackageInfo.Controls.Add(txtPrice);
            grpPackageInfo.Controls.Add(label3);
            grpPackageInfo.Controls.Add(cboPackage);
            grpPackageInfo.Controls.Add(label2);
            grpPackageInfo.Dock = DockStyle.Top;
            grpPackageInfo.Location = new Point(0, 131);
            grpPackageInfo.Name = "grpPackageInfo";
            grpPackageInfo.Size = new Size(1039, 123);
            grpPackageInfo.TabIndex = 2;
            grpPackageInfo.TabStop = false;
            grpPackageInfo.Text = "Chọn Gói tập";
            grpPackageInfo.Enter += grpPackageInfo_Enter;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(582, 33);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(264, 40);
            txtDescription.TabIndex = 7;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Black;
            label8.Location = new Point(442, 43);
            label8.Name = "label8";
            label8.Size = new Size(88, 25);
            label8.TabIndex = 6;
            label8.Text = "Quyền lợi";
            label8.Click += label8_Click;
            // 
            // txtDuration
            // 
            txtDuration.Location = new Point(582, 80);
            txtDuration.Name = "txtDuration";
            txtDuration.ReadOnly = true;
            txtDuration.Size = new Size(264, 31);
            txtDuration.TabIndex = 5;
            txtDuration.TextChanged += txtDuration_TextChanged;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.ForeColor = Color.Black;
            lblDuration.Location = new Point(442, 80);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(91, 25);
            lblDuration.TabIndex = 4;
            lblDuration.Text = "Hạn dùng";
            lblDuration.Click += lblDuration_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(163, 77);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(264, 31);
            txtPrice.TabIndex = 3;
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(6, 77);
            label3.Name = "label3";
            label3.Size = new Size(75, 25);
            label3.TabIndex = 2;
            label3.Text = "Đơn giá";
            label3.Click += label3_Click;
            // 
            // cboPackage
            // 
            cboPackage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPackage.FormattingEnabled = true;
            cboPackage.Location = new Point(163, 40);
            cboPackage.Name = "cboPackage";
            cboPackage.Size = new Size(264, 33);
            cboPackage.TabIndex = 1;
            cboPackage.SelectedIndexChanged += cboPackage_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(6, 40);
            label2.Name = "label2";
            label2.Size = new Size(116, 25);
            label2.TabIndex = 0;
            label2.Text = "Chọn gói tập";
            label2.Click += label2_Click;
            // 
            // grpPayment
            // 
            grpPayment.Controls.Add(txtNote);
            grpPayment.Controls.Add(lblNote);
            grpPayment.Controls.Add(btnReset);
            grpPayment.Controls.Add(btnRegister);
            grpPayment.Controls.Add(cboPaymentMethod);
            grpPayment.Controls.Add(label7);
            grpPayment.Controls.Add(lblFinalPrice);
            grpPayment.Controls.Add(numDiscount);
            grpPayment.Controls.Add(label6);
            grpPayment.Controls.Add(dtpEndDate);
            grpPayment.Controls.Add(label5);
            grpPayment.Controls.Add(dtpStartDate);
            grpPayment.Controls.Add(label4);
            grpPayment.Dock = DockStyle.Top;
            grpPayment.Location = new Point(0, 254);
            grpPayment.Name = "grpPayment";
            grpPayment.Size = new Size(1039, 178);
            grpPayment.TabIndex = 3;
            grpPayment.TabStop = false;
            grpPayment.Text = "Thanh toán";
            grpPayment.Enter += grpPayment_Enter;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(163, 128);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(264, 31);
            txtNote.TabIndex = 12;
            txtNote.TextChanged += txtNote_TextChanged;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.ForeColor = Color.Black;
            lblNote.Location = new Point(6, 134);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(71, 25);
            lblNote.TabIndex = 11;
            lblNote.Text = "Ghi chú";
            lblNote.Click += lblNote_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.Silver;
            btnReset.ForeColor = Color.Black;
            btnReset.Location = new Point(734, 128);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 10;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Cyan;
            btnRegister.ForeColor = Color.Black;
            btnRegister.Location = new Point(442, 134);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(201, 34);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "ĐĂNG KÝ VÀ IN HD";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // cboPaymentMethod
            // 
            cboPaymentMethod.FormattingEnabled = true;
            cboPaymentMethod.Location = new Point(582, 84);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(264, 33);
            cboPaymentMethod.TabIndex = 8;
            cboPaymentMethod.SelectedIndexChanged += cboPaymentMethod_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Black;
            label7.Location = new Point(442, 88);
            label7.Name = "label7";
            label7.Size = new Size(112, 25);
            label7.TabIndex = 7;
            label7.Text = "Hình thức TT";
            label7.Click += label7_Click;
            // 
            // lblFinalPrice
            // 
            lblFinalPrice.AutoSize = true;
            lblFinalPrice.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblFinalPrice.ForeColor = Color.Red;
            lblFinalPrice.Location = new Point(889, 44);
            lblFinalPrice.Name = "lblFinalPrice";
            lblFinalPrice.Size = new Size(109, 41);
            lblFinalPrice.TabIndex = 6;
            lblFinalPrice.Text = "0 VNĐ";
            lblFinalPrice.Click += lblFinalPrice_Click;
            // 
            // numDiscount
            // 
            numDiscount.Location = new Point(163, 86);
            numDiscount.Name = "numDiscount";
            numDiscount.Size = new Size(264, 31);
            numDiscount.TabIndex = 5;
            numDiscount.ValueChanged += numDiscount_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Black;
            label6.Location = new Point(6, 88);
            label6.Name = "label6";
            label6.Size = new Size(134, 25);
            label6.TabIndex = 4;
            label6.Text = "Khuyến mãi (%)";
            label6.Click += label6_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Enabled = false;
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(582, 38);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(264, 31);
            dtpEndDate.TabIndex = 3;
            dtpEndDate.ValueChanged += dtpEndDate_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(442, 44);
            label5.Name = "label5";
            label5.Size = new Size(118, 25);
            label5.TabIndex = 2;
            label5.Text = "Ngày hết hạn";
            label5.Click += label5_Click;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(163, 39);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(264, 31);
            dtpStartDate.TabIndex = 1;
            dtpStartDate.ValueChanged += dtpStartDate_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(6, 44);
            label4.Name = "label4";
            label4.Size = new Size(131, 25);
            label4.TabIndex = 0;
            label4.Text = "Ngày kích hoạt";
            label4.Click += label4_Click;
            // 
            // grpHistory
            // 
            grpHistory.Controls.Add(dgvRegister);
            grpHistory.Dock = DockStyle.Fill;
            grpHistory.Location = new Point(0, 432);
            grpHistory.Name = "grpHistory";
            grpHistory.Size = new Size(1039, 91);
            grpHistory.TabIndex = 4;
            grpHistory.TabStop = false;
            grpHistory.Text = "Danh sách đăng ký";
            grpHistory.Enter += grpHistory_Enter;
            // 
            // dgvRegister
            // 
            dgvRegister.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegister.Dock = DockStyle.Fill;
            dgvRegister.Location = new Point(3, 27);
            dgvRegister.Name = "dgvRegister";
            dgvRegister.RowHeadersWidth = 62;
            dgvRegister.Size = new Size(1033, 61);
            dgvRegister.TabIndex = 0;
            dgvRegister.CellContentClick += dgvRegister_CellContentClick;
            // 
            // UserControlRegisterpackage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpHistory);
            Controls.Add(grpPayment);
            Controls.Add(grpPackageInfo);
            Controls.Add(grpMemberInfo);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            ForeColor = SystemColors.Control;
            Name = "UserControlRegisterpackage";
            Size = new Size(1039, 523);
            Load += UserControlRegisterpackage_Load;
            grpMemberInfo.ResumeLayout(false);
            grpMemberInfo.PerformLayout();
            grpPackageInfo.ResumeLayout(false);
            grpPackageInfo.PerformLayout();
            grpPayment.ResumeLayout(false);
            grpPayment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            grpHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRegister).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grpMemberInfo;
        private GroupBox grpPackageInfo;
        private Button btnFind;
        private TextBox txtSearchMember;
        private Label lblCurrentPackage;
        private Label lblName;
        private Label lblSearchMember;
        private Label label3;
        private ComboBox cboPackage;
        private Label label2;
        private Label lblDuration;
        private TextBox txtPrice;
        private GroupBox grpPayment;
        private Label label5;
        private DateTimePicker dtpStartDate;
        private Label label4;
        private ComboBox cboPaymentMethod;
        private Label label7;
        private Label lblFinalPrice;
        private NumericUpDown numDiscount;
        private Label label6;
        private DateTimePicker dtpEndDate;
        private Button btnReset;
        private Button btnRegister;
        private GroupBox grpHistory;
        private DataGridView dgvRegister;
        private TextBox txtDescription;
        private Label label8;
        private TextBox txtDuration;
        private TextBox txtNote;
        private Label lblNote;
    }
}
