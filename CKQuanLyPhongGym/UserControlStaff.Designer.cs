namespace CKQuanLyPhongGym
{
    partial class UserControlStaff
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
            btnSearch = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblStaff = new Label();
            panelStaff = new Panel();
            grpThongTin = new GroupBox();
            lblStaffID = new Label();
            lblStaffName = new Label();
            lblRole = new Label();
            lblSex = new Label();
            lblPhone = new Label();
            lblJoinDate = new Label();
            lblSalary = new Label();
            lblShift = new Label();
            txtStaffID = new TextBox();
            txtStaffName = new TextBox();
            cboRole = new ComboBox();
            radMale = new RadioButton();
            radFemale = new RadioButton();
            txtPhone = new TextBox();
            dtpJoinDate = new DateTimePicker();
            txtSalary = new TextBox();
            txtShift = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            grpDanhSach = new GroupBox();
            dgvStaff = new DataGridView();
            panelStaff.SuspendLayout();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).BeginInit();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(601, 87);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.Black;
            lblSearch.Location = new Point(14, 87);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(122, 25);
            lblSearch.TabIndex = 5;
            lblSearch.Text = "Tìm nhân viên";
            lblSearch.Click += lblSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(142, 87);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(453, 31);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblStaff
            // 
            lblStaff.AutoSize = true;
            lblStaff.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblStaff.ForeColor = Color.Black;
            lblStaff.Location = new Point(14, 14);
            lblStaff.Name = "lblStaff";
            lblStaff.Size = new Size(863, 54);
            lblStaff.TabIndex = 3;
            lblStaff.Text = "QUẢN LÝ NHÂN SỰ VÀ HUẤN LUYỆN VIÊN";
            lblStaff.Click += lblStaff_Click;
            // 
            // panelStaff
            // 
            panelStaff.BackColor = Color.Yellow;
            panelStaff.Controls.Add(lblStaff);
            panelStaff.Controls.Add(btnSearch);
            panelStaff.Controls.Add(txtSearch);
            panelStaff.Controls.Add(lblSearch);
            panelStaff.Dock = DockStyle.Top;
            panelStaff.Location = new Point(0, 0);
            panelStaff.Name = "panelStaff";
            panelStaff.Size = new Size(1039, 141);
            panelStaff.TabIndex = 7;
            panelStaff.Paint += panelStaff_Paint;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnCancel);
            grpThongTin.Controls.Add(txtShift);
            grpThongTin.Controls.Add(txtSalary);
            grpThongTin.Controls.Add(btnSave);
            grpThongTin.Controls.Add(btnDelete);
            grpThongTin.Controls.Add(dtpJoinDate);
            grpThongTin.Controls.Add(txtPhone);
            grpThongTin.Controls.Add(radFemale);
            grpThongTin.Controls.Add(btnEdit);
            grpThongTin.Controls.Add(btnAdd);
            grpThongTin.Controls.Add(radMale);
            grpThongTin.Controls.Add(cboRole);
            grpThongTin.Controls.Add(txtStaffName);
            grpThongTin.Controls.Add(txtStaffID);
            grpThongTin.Controls.Add(lblShift);
            grpThongTin.Controls.Add(lblSalary);
            grpThongTin.Controls.Add(lblJoinDate);
            grpThongTin.Controls.Add(lblPhone);
            grpThongTin.Controls.Add(lblSex);
            grpThongTin.Controls.Add(lblRole);
            grpThongTin.Controls.Add(lblStaffName);
            grpThongTin.Controls.Add(lblStaffID);
            grpThongTin.Dock = DockStyle.Top;
            grpThongTin.Location = new Point(0, 141);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1039, 221);
            grpThongTin.TabIndex = 8;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin nhân viên";
            grpThongTin.Enter += grpThongTin_Enter;
            // 
            // lblStaffID
            // 
            lblStaffID.AutoSize = true;
            lblStaffID.Location = new Point(14, 36);
            lblStaffID.Name = "lblStaffID";
            lblStaffID.Size = new Size(118, 25);
            lblStaffID.TabIndex = 0;
            lblStaffID.Text = "Mã nhân viên";
            lblStaffID.Click += lblStaffID_Click;
            // 
            // lblStaffName
            // 
            lblStaffName.AutoSize = true;
            lblStaffName.Location = new Point(14, 80);
            lblStaffName.Name = "lblStaffName";
            lblStaffName.Size = new Size(89, 25);
            lblStaffName.TabIndex = 1;
            lblStaffName.Text = "Họ và tên";
            lblStaffName.Click += lblStaffName_Click;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(14, 122);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(76, 25);
            lblRole.TabIndex = 2;
            lblRole.Text = "Chức vụ";
            lblRole.Click += lblRole_Click;
            // 
            // lblSex
            // 
            lblSex.AutoSize = true;
            lblSex.Location = new Point(418, 36);
            lblSex.Name = "lblSex";
            lblSex.Size = new Size(78, 25);
            lblSex.TabIndex = 3;
            lblSex.Text = "Giới tính";
            lblSex.Click += lblSex_Click;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(418, 80);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(117, 25);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Số điện thoại";
            lblPhone.Click += lblPhone_Click;
            // 
            // lblJoinDate
            // 
            lblJoinDate.AutoSize = true;
            lblJoinDate.Location = new Point(418, 122);
            lblJoinDate.Name = "lblJoinDate";
            lblJoinDate.Size = new Size(122, 25);
            lblJoinDate.TabIndex = 5;
            lblJoinDate.Text = "Ngày vào làm";
            lblJoinDate.Click += lblJoinDate_Click;
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Location = new Point(799, 39);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(122, 25);
            lblSalary.TabIndex = 6;
            lblSalary.Text = "Lương cơ bản";
            lblSalary.Click += lblSalary_Click;
            // 
            // lblShift
            // 
            lblShift.AutoSize = true;
            lblShift.Location = new Point(799, 101);
            lblShift.Name = "lblShift";
            lblShift.Size = new Size(101, 25);
            lblShift.TabIndex = 7;
            lblShift.Text = "Ca làm việc";
            lblShift.Click += lblShift_Click;
            // 
            // txtStaffID
            // 
            txtStaffID.Location = new Point(139, 36);
            txtStaffID.Name = "txtStaffID";
            txtStaffID.ReadOnly = true;
            txtStaffID.Size = new Size(255, 31);
            txtStaffID.TabIndex = 8;
            txtStaffID.TextChanged += txtStaffID_TextChanged;
            // 
            // txtStaffName
            // 
            txtStaffName.Location = new Point(139, 80);
            txtStaffName.Name = "txtStaffName";
            txtStaffName.Size = new Size(255, 31);
            txtStaffName.TabIndex = 9;
            txtStaffName.TextChanged += txtStaffName_TextChanged;
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(139, 122);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(255, 33);
            cboRole.TabIndex = 10;
            cboRole.SelectedIndexChanged += cboRole_SelectedIndexChanged;
            // 
            // radMale
            // 
            radMale.AutoSize = true;
            radMale.Location = new Point(548, 37);
            radMale.Name = "radMale";
            radMale.Size = new Size(75, 29);
            radMale.TabIndex = 11;
            radMale.TabStop = true;
            radMale.Text = "Nam";
            radMale.UseVisualStyleBackColor = true;
            radMale.CheckedChanged += radMale_CheckedChanged;
            // 
            // radFemale
            // 
            radFemale.AutoSize = true;
            radFemale.Location = new Point(652, 34);
            radFemale.Name = "radFemale";
            radFemale.Size = new Size(61, 29);
            radFemale.TabIndex = 12;
            radFemale.TabStop = true;
            radFemale.Text = "Nữ";
            radFemale.UseVisualStyleBackColor = true;
            radFemale.CheckedChanged += radFemale_CheckedChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(548, 77);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(223, 31);
            txtPhone.TabIndex = 13;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // dtpJoinDate
            // 
            dtpJoinDate.Format = DateTimePickerFormat.Short;
            dtpJoinDate.Location = new Point(548, 122);
            dtpJoinDate.Name = "dtpJoinDate";
            dtpJoinDate.Size = new Size(223, 31);
            dtpJoinDate.TabIndex = 14;
            dtpJoinDate.ValueChanged += dtpJoinDate_ValueChanged;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(799, 67);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(213, 31);
            txtSalary.TabIndex = 15;
            txtSalary.TextAlign = HorizontalAlignment.Right;
            txtSalary.TextChanged += txtSalary_TextChanged;
            // 
            // txtShift
            // 
            txtShift.Location = new Point(799, 129);
            txtShift.Name = "txtShift";
            txtShift.Size = new Size(213, 31);
            txtShift.TabIndex = 16;
            txtShift.TextChanged += txtShift_TextChanged;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Silver;
            btnCancel.Location = new Point(847, 174);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Cyan;
            btnSave.Location = new Point(422, 174);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 20;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(625, 174);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Yellow;
            btnEdit.Location = new Point(238, 174);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 18;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(52, 174);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvStaff);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Location = new Point(0, 362);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1039, 161);
            grpDanhSach.TabIndex = 9;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách nhân sự";
            grpDanhSach.Enter += grpDanhSach_Enter;
            // 
            // dgvStaff
            // 
            dgvStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStaff.Dock = DockStyle.Fill;
            dgvStaff.Location = new Point(3, 27);
            dgvStaff.Name = "dgvStaff";
            dgvStaff.RowHeadersWidth = 62;
            dgvStaff.Size = new Size(1033, 131);
            dgvStaff.TabIndex = 0;
            dgvStaff.CellContentClick += dgvStaff_CellContentClick;
            // 
            // UserControlStaff
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(panelStaff);
            Name = "UserControlStaff";
            Size = new Size(1039, 523);
            Load += UserControlStaff_Load;
            panelStaff.ResumeLayout(false);
            panelStaff.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStaff).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnSearch;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblStaff;
        private Panel panelStaff;
        private GroupBox grpThongTin;
        private Label lblShift;
        private Label lblSalary;
        private Label lblJoinDate;
        private Label lblPhone;
        private Label lblSex;
        private Label lblRole;
        private Label lblStaffName;
        private Label lblStaffID;
        private RadioButton radFemale;
        private RadioButton radMale;
        private ComboBox cboRole;
        private TextBox txtStaffName;
        private TextBox txtStaffID;
        private TextBox txtSalary;
        private DateTimePicker dtpJoinDate;
        private TextBox txtPhone;
        private TextBox txtShift;
        private Button btnCancel;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private GroupBox grpDanhSach;
        private DataGridView dgvStaff;
    }
}
