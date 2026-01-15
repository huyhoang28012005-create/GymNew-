namespace CKQuanLyPhongGym
{
    partial class UserControlPackage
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
            panelPackage = new Panel();
            btnSearch = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            grpThongTin = new GroupBox();
            btnEdit = new Button();
            btnCancel = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            chkActive = new CheckBox();
            numDuration = new NumericUpDown();
            txtPrice = new TextBox();
            txtPackageName = new TextBox();
            txtPackageID = new TextBox();
            txtDescription = new TextBox();
            lblActive = new Label();
            lblDescription = new Label();
            lblDuration = new Label();
            lblPrice = new Label();
            lblPackageName = new Label();
            lblPackageID = new Label();
            grpDanhSach = new GroupBox();
            dgvPackage = new DataGridView();
            labelgoitap = new Label();
            panelPackage.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPackage).BeginInit();
            SuspendLayout();
            // 
            // panelPackage
            // 
            panelPackage.BackColor = Color.Silver;
            panelPackage.Controls.Add(labelgoitap);
            panelPackage.Controls.Add(btnSearch);
            panelPackage.Controls.Add(lblSearch);
            panelPackage.Controls.Add(txtSearch);
            panelPackage.Dock = DockStyle.Top;
            panelPackage.Location = new Point(0, 0);
            panelPackage.Name = "panelPackage";
            panelPackage.Size = new Size(1039, 81);
            panelPackage.TabIndex = 1;
            panelPackage.Paint += panelPackage_Paint;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(124, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.Black;
            lblSearch.Location = new Point(15, 8);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(103, 25);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Tìm gói tập";
            lblSearch.Click += lblSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(15, 36);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(374, 31);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnEdit);
            grpThongTin.Controls.Add(btnCancel);
            grpThongTin.Controls.Add(btnSave);
            grpThongTin.Controls.Add(btnDelete);
            grpThongTin.Controls.Add(btnAdd);
            grpThongTin.Controls.Add(chkActive);
            grpThongTin.Controls.Add(numDuration);
            grpThongTin.Controls.Add(txtPrice);
            grpThongTin.Controls.Add(txtPackageName);
            grpThongTin.Controls.Add(txtPackageID);
            grpThongTin.Controls.Add(txtDescription);
            grpThongTin.Controls.Add(lblActive);
            grpThongTin.Controls.Add(lblDescription);
            grpThongTin.Controls.Add(lblDuration);
            grpThongTin.Controls.Add(lblPrice);
            grpThongTin.Controls.Add(lblPackageName);
            grpThongTin.Controls.Add(lblPackageID);
            grpThongTin.Dock = DockStyle.Left;
            grpThongTin.Location = new Point(0, 81);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(480, 442);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin gói tập";
            grpThongTin.Enter += grpThongTin_Enter;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Yellow;
            btnEdit.Location = new Point(173, 358);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 19;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Silver;
            btnCancel.Location = new Point(268, 398);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Cyan;
            btnSave.Location = new Point(95, 398);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 15;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(346, 358);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(15, 358);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Location = new Point(173, 312);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(170, 29);
            chkActive.TabIndex = 11;
            chkActive.Text = "Đang hoạt động";
            chkActive.UseVisualStyleBackColor = true;
            chkActive.CheckedChanged += chkActive_CheckedChanged;
            // 
            // numDuration
            // 
            numDuration.Location = new Point(173, 189);
            numDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(285, 31);
            numDuration.TabIndex = 10;
            numDuration.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numDuration.ValueChanged += numDuration_ValueChanged;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(173, 138);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(285, 31);
            txtPrice.TabIndex = 9;
            txtPrice.TextAlign = HorizontalAlignment.Right;
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // txtPackageName
            // 
            txtPackageName.Location = new Point(173, 89);
            txtPackageName.Name = "txtPackageName";
            txtPackageName.Size = new Size(285, 31);
            txtPackageName.TabIndex = 8;
            txtPackageName.TextChanged += txtPackageName_TextChanged;
            // 
            // txtPackageID
            // 
            txtPackageID.Location = new Point(173, 38);
            txtPackageID.Name = "txtPackageID";
            txtPackageID.ReadOnly = true;
            txtPackageID.Size = new Size(285, 31);
            txtPackageID.TabIndex = 7;
            txtPackageID.TextChanged += txtPackageID_TextChanged;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(173, 243);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(285, 56);
            txtDescription.TabIndex = 6;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Location = new Point(15, 312);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(89, 25);
            lblActive.TabIndex = 5;
            lblActive.Text = "Trạng thái";
            lblActive.Click += lblActive_Click;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(15, 246);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(152, 25);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Mô tả / Quyền lợi";
            lblDescription.Click += lblDescription_Click;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.Location = new Point(15, 189);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(137, 25);
            lblDuration.TabIndex = 3;
            lblDuration.Text = "Thời hạn (Ngày)";
            lblDuration.Click += lblDuration_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 138);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(123, 25);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Giá tiền (VNĐ)";
            lblPrice.Click += lblPrice_Click;
            // 
            // lblPackageName
            // 
            lblPackageName.AutoSize = true;
            lblPackageName.Location = new Point(15, 89);
            lblPackageName.Name = "lblPackageName";
            lblPackageName.Size = new Size(100, 25);
            lblPackageName.TabIndex = 1;
            lblPackageName.Text = "Tên gói tập";
            lblPackageName.Click += lblPackageName_Click;
            // 
            // lblPackageID
            // 
            lblPackageID.AutoSize = true;
            lblPackageID.Location = new Point(15, 38);
            lblPackageID.Name = "lblPackageID";
            lblPackageID.Size = new Size(99, 25);
            lblPackageID.TabIndex = 0;
            lblPackageID.Text = "Mã gói tập";
            lblPackageID.Click += lblPackageID_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvPackage);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Location = new Point(480, 81);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(559, 442);
            grpDanhSach.TabIndex = 3;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách các gói dịch vụ";
            grpDanhSach.Enter += grpDanhSach_Enter;
            // 
            // dgvPackage
            // 
            dgvPackage.AllowUserToAddRows = false;
            dgvPackage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPackage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPackage.Dock = DockStyle.Fill;
            dgvPackage.Location = new Point(3, 27);
            dgvPackage.MultiSelect = false;
            dgvPackage.Name = "dgvPackage";
            dgvPackage.ReadOnly = true;
            dgvPackage.RowHeadersVisible = false;
            dgvPackage.RowHeadersWidth = 62;
            dgvPackage.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPackage.Size = new Size(553, 412);
            dgvPackage.TabIndex = 0;
            dgvPackage.CellContentClick += dgvPackage_CellContentClick;
            // 
            // labelgoitap
            // 
            labelgoitap.AutoSize = true;
            labelgoitap.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelgoitap.ForeColor = Color.Fuchsia;
            labelgoitap.Location = new Point(483, 13);
            labelgoitap.Name = "labelgoitap";
            labelgoitap.Size = new Size(364, 54);
            labelgoitap.TabIndex = 3;
            labelgoitap.Text = "QUẢN LÝ GÓI TẬP";
            labelgoitap.Click += labelgoitap_Click;
            // 
            // UserControlPackage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(panelPackage);
            Name = "UserControlPackage";
            Size = new Size(1039, 523);
            Load += UserControlPackage_Load;
            panelPackage.ResumeLayout(false);
            panelPackage.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPackage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelPackage;
        private TextBox txtSearch;
        private Label lblSearch;
        private Button btnSearch;
        private GroupBox grpThongTin;
        private Label lblActive;
        private Label lblDescription;
        private Label lblDuration;
        private Label lblPackageName;
        private Label lblPackageID;
        // private Label lbl
        private Label lblPrice;
        private CheckBox chkActive;
        private NumericUpDown numDuration;
        private TextBox txtPrice;
        private TextBox txtPackageName;
        private TextBox txtPackageID;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnCancel;
        private Button btnSave;
        private Button btnDelete;
        private GroupBox grpDanhSach;
        private DataGridView dgvPackage;
        private Button btnEdit;
        private Label labelgoitap;
    }
}
