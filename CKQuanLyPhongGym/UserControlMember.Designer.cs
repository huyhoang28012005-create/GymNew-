namespace CKQuanLyPhongGym
{
    partial class UserControlMember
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
            panelMember = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            labelMember = new Label();
            grpThongTin = new GroupBox();
            btnCancel = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            cboPackage = new ComboBox();
            txtNote = new TextBox();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            radMale = new RadioButton();
            radFemale = new RadioButton();
            txtPhone = new TextBox();
            txtFullName = new TextBox();
            txtMemberID = new TextBox();
            lblNote = new Label();
            lblEndDate = new Label();
            lblStartDate = new Label();
            lblPackage = new Label();
            lblSex = new Label();
            lblPhone = new Label();
            lblFullName = new Label();
            lblMemberID = new Label();
            grpDanhSach = new GroupBox();
            dgvMember = new DataGridView();
            panelMember.SuspendLayout();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMember).BeginInit();
            SuspendLayout();
            // 
            // panelMember
            // 
            panelMember.BackColor = Color.DarkGray;
            panelMember.Controls.Add(txtSearch);
            panelMember.Controls.Add(btnSearch);
            panelMember.Controls.Add(labelMember);
            panelMember.Dock = DockStyle.Top;
            panelMember.Location = new Point(0, 0);
            panelMember.Name = "panelMember";
            panelMember.Size = new Size(1039, 78);
            panelMember.TabIndex = 0;
            panelMember.Paint += panelMember_Paint;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(550, 35);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(342, 31);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(898, 33);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // labelMember
            // 
            labelMember.AutoSize = true;
            labelMember.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelMember.ForeColor = Color.Lime;
            labelMember.Location = new Point(16, 15);
            labelMember.Name = "labelMember";
            labelMember.Size = new Size(384, 54);
            labelMember.TabIndex = 0;
            labelMember.Text = "QUẢN LÝ HỘI VIÊN";
            labelMember.Click += labelMember_Click;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnCancel);
            grpThongTin.Controls.Add(btnSave);
            grpThongTin.Controls.Add(btnDelete);
            grpThongTin.Controls.Add(btnEdit);
            grpThongTin.Controls.Add(btnAdd);
            grpThongTin.Controls.Add(cboPackage);
            grpThongTin.Controls.Add(txtNote);
            grpThongTin.Controls.Add(dtpEndDate);
            grpThongTin.Controls.Add(dtpStartDate);
            grpThongTin.Controls.Add(radMale);
            grpThongTin.Controls.Add(radFemale);
            grpThongTin.Controls.Add(txtPhone);
            grpThongTin.Controls.Add(txtFullName);
            grpThongTin.Controls.Add(txtMemberID);
            grpThongTin.Controls.Add(lblNote);
            grpThongTin.Controls.Add(lblEndDate);
            grpThongTin.Controls.Add(lblStartDate);
            grpThongTin.Controls.Add(lblPackage);
            grpThongTin.Controls.Add(lblSex);
            grpThongTin.Controls.Add(lblPhone);
            grpThongTin.Controls.Add(lblFullName);
            grpThongTin.Controls.Add(lblMemberID);
            grpThongTin.Dock = DockStyle.Right;
            grpThongTin.Location = new Point(476, 78);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(563, 445);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin hội viên";
            grpThongTin.Enter += grpThongTin_Enter;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Silver;
            btnCancel.Location = new Point(439, 309);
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
            btnSave.Location = new Point(439, 235);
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
            btnDelete.Location = new Point(439, 164);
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
            btnEdit.Location = new Point(439, 94);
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
            btnAdd.Location = new Point(439, 23);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cboPackage
            // 
            cboPackage.FormattingEnabled = true;
            cboPackage.Location = new Point(159, 224);
            cboPackage.Name = "cboPackage";
            cboPackage.Size = new Size(228, 33);
            cboPackage.TabIndex = 16;
            cboPackage.SelectedIndexChanged += cboPackage_SelectedIndexChanged;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(161, 375);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(228, 47);
            txtNote.TabIndex = 15;
            txtNote.TextChanged += txtNote_TextChanged;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(159, 328);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(228, 31);
            dtpEndDate.TabIndex = 14;
            dtpEndDate.ValueChanged += dtpEndDate_ValueChanged;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(159, 277);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(228, 31);
            dtpStartDate.TabIndex = 13;
            dtpStartDate.ValueChanged += dtpStartDate_ValueChanged;
            // 
            // radMale
            // 
            radMale.AutoSize = true;
            radMale.Location = new Point(160, 173);
            radMale.Name = "radMale";
            radMale.Size = new Size(75, 29);
            radMale.TabIndex = 12;
            radMale.TabStop = true;
            radMale.Text = "Nam";
            radMale.UseVisualStyleBackColor = true;
            radMale.CheckedChanged += radMale_CheckedChanged;
            // 
            // radFemale
            // 
            radFemale.AutoSize = true;
            radFemale.Location = new Point(327, 173);
            radFemale.Name = "radFemale";
            radFemale.Size = new Size(61, 29);
            radFemale.TabIndex = 11;
            radFemale.TabStop = true;
            radFemale.Text = "Nữ";
            radFemale.UseVisualStyleBackColor = true;
            radFemale.CheckedChanged += radFemale_CheckedChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(160, 122);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(229, 31);
            txtPhone.TabIndex = 10;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(160, 72);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(228, 31);
            txtFullName.TabIndex = 9;
            txtFullName.TextChanged += txtFullName_TextChanged;
            // 
            // txtMemberID
            // 
            txtMemberID.Location = new Point(160, 30);
            txtMemberID.Name = "txtMemberID";
            txtMemberID.ReadOnly = true;
            txtMemberID.Size = new Size(228, 31);
            txtMemberID.TabIndex = 8;
            txtMemberID.TextChanged += txtMemberID_TextChanged;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.Location = new Point(32, 375);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(75, 25);
            lblNote.TabIndex = 7;
            lblNote.Text = "Ghi chú:";
            lblNote.Click += lblNote_Click;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(31, 328);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(122, 25);
            lblEndDate.TabIndex = 6;
            lblEndDate.Text = "Ngày hết hạn:";
            lblEndDate.Click += lblEndDate_Click;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(31, 277);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(127, 25);
            lblStartDate.TabIndex = 5;
            lblStartDate.Text = "Ngày đăng ký:";
            lblStartDate.Click += lblStartDate_Click;
            // 
            // lblPackage
            // 
            lblPackage.AutoSize = true;
            lblPackage.Location = new Point(31, 224);
            lblPackage.Name = "lblPackage";
            lblPackage.Size = new Size(74, 25);
            lblPackage.TabIndex = 4;
            lblPackage.Text = "Gói tập:";
            lblPackage.Click += lblPackage_Click;
            // 
            // lblSex
            // 
            lblSex.AutoSize = true;
            lblSex.Location = new Point(32, 173);
            lblSex.Name = "lblSex";
            lblSex.Size = new Size(82, 25);
            lblSex.TabIndex = 3;
            lblSex.Text = "Giới tính:";
            lblSex.Click += lblSex_Click;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(32, 122);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(121, 25);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Số điện thoại:";
            lblPhone.Click += lblPhone_Click;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(32, 72);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(93, 25);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Họ và tên:";
            lblFullName.Click += lblFullName_Click;
            // 
            // lblMemberID
            // 
            lblMemberID.AutoSize = true;
            lblMemberID.Location = new Point(32, 32);
            lblMemberID.Name = "lblMemberID";
            lblMemberID.Size = new Size(108, 25);
            lblMemberID.TabIndex = 0;
            lblMemberID.Text = "Mã hội viên:";
            lblMemberID.Click += lblMemberID_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvMember);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Location = new Point(0, 78);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(476, 445);
            grpDanhSach.TabIndex = 2;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách hội viên";
            grpDanhSach.Enter += grpDanhSach_Enter;
            // 
            // dgvMember
            // 
            dgvMember.AllowUserToAddRows = false;
            dgvMember.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMember.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMember.Dock = DockStyle.Fill;
            dgvMember.Location = new Point(3, 27);
            dgvMember.MultiSelect = false;
            dgvMember.Name = "dgvMember";
            dgvMember.ReadOnly = true;
            dgvMember.RowHeadersWidth = 62;
            dgvMember.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMember.Size = new Size(470, 415);
            dgvMember.TabIndex = 0;
            dgvMember.CellContentClick += dgvMember_CellContentClick;
            // 
            // UserControlMember
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(panelMember);
            Name = "UserControlMember";
            Size = new Size(1039, 523);
            Load += UserControlMember_Load;
            panelMember.ResumeLayout(false);
            panelMember.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMember).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMember;
        private GroupBox grpThongTin;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label labelMember;
        private Label lblNote;
        private Label lblEndDate;
        private Label lblStartDate;
        private Label lblPackage;
        private Label lblSex;
        private Label lblPhone;
        private Label lblFullName;
        private Label lblMemberID;
        private GroupBox grpDanhSach;
        private RadioButton radFemale;
        private TextBox txtPhone;
        private TextBox txtFullName;
        private TextBox txtMemberID;
        private ComboBox cboPackage;
        private TextBox txtNote;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpStartDate;
        private RadioButton radMale;
        private Button btnCancel;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private DataGridView dgvMember;
    }
}
