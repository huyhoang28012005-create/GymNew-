namespace CKQuanLyPhongGym
{
    partial class UserControlEquipment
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
            lblEquipment = new Label();
            panelEquipment = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            grpThongTin = new GroupBox();
            btnCancel = new Button();
            txtNote = new TextBox();
            cboStatus = new ComboBox();
            btnSave = new Button();
            txtPrice = new TextBox();
            numQuantity = new NumericUpDown();
            btnDelete = new Button();
            dtpImportDate = new DateTimePicker();
            btnAdd = new Button();
            txtBrand = new TextBox();
            btnEdit = new Button();
            cboType = new ComboBox();
            txtEquipmentName = new TextBox();
            txtEquipmentID = new TextBox();
            lblNote = new Label();
            lblStatus = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            lblImportDate = new Label();
            lblBrand = new Label();
            lblType = new Label();
            lblEquipmentName = new Label();
            lblEquipmentID = new Label();
            grpDanhSach = new GroupBox();
            dgvEquipment = new DataGridView();
            panelEquipment.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).BeginInit();
            SuspendLayout();
            // 
            // lblEquipment
            // 
            lblEquipment.AutoSize = true;
            lblEquipment.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblEquipment.ForeColor = Color.Yellow;
            lblEquipment.Location = new Point(19, 14);
            lblEquipment.Name = "lblEquipment";
            lblEquipment.Size = new Size(653, 54);
            lblEquipment.TabIndex = 0;
            lblEquipment.Text = "QUẢN LÝ THIẾT BỊ PHÒNG GYM";
            lblEquipment.Click += lblEquipment_Click;
            // 
            // panelEquipment
            // 
            panelEquipment.BackColor = Color.DimGray;
            panelEquipment.Controls.Add(btnSearch);
            panelEquipment.Controls.Add(lblEquipment);
            panelEquipment.Controls.Add(txtSearch);
            panelEquipment.Controls.Add(lblSearch);
            panelEquipment.Dock = DockStyle.Top;
            panelEquipment.Location = new Point(0, 0);
            panelEquipment.Name = "panelEquipment";
            panelEquipment.Size = new Size(1039, 126);
            panelEquipment.TabIndex = 1;
            panelEquipment.Paint += panelEquipment_Paint;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Red;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(585, 71);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(126, 72);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(453, 31);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.Transparent;
            lblSearch.Location = new Point(19, 74);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(101, 25);
            lblSearch.TabIndex = 8;
            lblSearch.Text = "Tìm thiết bị";
            lblSearch.Click += lblSearch_Click;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnCancel);
            grpThongTin.Controls.Add(txtNote);
            grpThongTin.Controls.Add(cboStatus);
            grpThongTin.Controls.Add(btnSave);
            grpThongTin.Controls.Add(txtPrice);
            grpThongTin.Controls.Add(numQuantity);
            grpThongTin.Controls.Add(btnDelete);
            grpThongTin.Controls.Add(dtpImportDate);
            grpThongTin.Controls.Add(btnAdd);
            grpThongTin.Controls.Add(txtBrand);
            grpThongTin.Controls.Add(btnEdit);
            grpThongTin.Controls.Add(cboType);
            grpThongTin.Controls.Add(txtEquipmentName);
            grpThongTin.Controls.Add(txtEquipmentID);
            grpThongTin.Controls.Add(lblNote);
            grpThongTin.Controls.Add(lblStatus);
            grpThongTin.Controls.Add(lblPrice);
            grpThongTin.Controls.Add(lblQuantity);
            grpThongTin.Controls.Add(lblImportDate);
            grpThongTin.Controls.Add(lblBrand);
            grpThongTin.Controls.Add(lblType);
            grpThongTin.Controls.Add(lblEquipmentName);
            grpThongTin.Controls.Add(lblEquipmentID);
            grpThongTin.Dock = DockStyle.Left;
            grpThongTin.Location = new Point(0, 126);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(552, 397);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin thiết bị";
            grpThongTin.Enter += grpThongTin_Enter;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Silver;
            btnCancel.Location = new Point(439, 340);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 22;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(157, 340);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(259, 46);
            txtNote.TabIndex = 17;
            txtNote.TextChanged += txtNote_TextChanged;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(157, 298);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(259, 33);
            cboStatus.TabIndex = 16;
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Cyan;
            btnSave.Location = new Point(439, 258);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 21;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(157, 261);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(259, 31);
            txtPrice.TabIndex = 15;
            txtPrice.TextAlign = HorizontalAlignment.Right;
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(157, 218);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(259, 31);
            numQuantity.TabIndex = 14;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.ValueChanged += numQuantity_ValueChanged;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(439, 181);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 20;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // dtpImportDate
            // 
            dtpImportDate.Format = DateTimePickerFormat.Short;
            dtpImportDate.Location = new Point(157, 184);
            dtpImportDate.Name = "dtpImportDate";
            dtpImportDate.Size = new Size(259, 31);
            dtpImportDate.TabIndex = 13;
            dtpImportDate.ValueChanged += dtpImportDate_ValueChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(439, 30);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(157, 140);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(259, 31);
            txtBrand.TabIndex = 12;
            txtBrand.TextChanged += txtBrand_TextChanged;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Yellow;
            btnEdit.Location = new Point(439, 98);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 19;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FormattingEnabled = true;
            cboType.Location = new Point(157, 98);
            cboType.Name = "cboType";
            cboType.Size = new Size(259, 33);
            cboType.TabIndex = 11;
            cboType.SelectedIndexChanged += cboType_SelectedIndexChanged;
            // 
            // txtEquipmentName
            // 
            txtEquipmentName.Location = new Point(157, 65);
            txtEquipmentName.Name = "txtEquipmentName";
            txtEquipmentName.Size = new Size(259, 31);
            txtEquipmentName.TabIndex = 10;
            txtEquipmentName.TextChanged += txtEquipmentName_TextChanged;
            // 
            // txtEquipmentID
            // 
            txtEquipmentID.Location = new Point(157, 30);
            txtEquipmentID.Name = "txtEquipmentID";
            txtEquipmentID.ReadOnly = true;
            txtEquipmentID.Size = new Size(259, 31);
            txtEquipmentID.TabIndex = 9;
            txtEquipmentID.TextChanged += txtEquipmentID_TextChanged;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.Location = new Point(19, 340);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(71, 25);
            lblNote.TabIndex = 8;
            lblNote.Text = "Ghi chú";
            lblNote.Click += lblNote_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(19, 298);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(92, 25);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Tình trạng";
            lblStatus.Click += lblStatus_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(19, 261);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(127, 25);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Đơn giá (VNĐ)";
            lblPrice.Click += lblPrice_Click;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(19, 218);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(85, 25);
            lblQuantity.TabIndex = 5;
            lblQuantity.Text = "Số lượng";
            lblQuantity.Click += lblQuantity_Click;
            // 
            // lblImportDate
            // 
            lblImportDate.AutoSize = true;
            lblImportDate.Location = new Point(17, 184);
            lblImportDate.Name = "lblImportDate";
            lblImportDate.Size = new Size(99, 25);
            lblImportDate.TabIndex = 4;
            lblImportDate.Text = "Ngày nhập";
            lblImportDate.Click += lblImportDate_Click;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(19, 140);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(125, 25);
            lblBrand.TabIndex = 3;
            lblBrand.Text = "Hãng sản xuất";
            lblBrand.Click += lblBrand_Click;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(19, 106);
            lblType.Name = "lblType";
            lblType.Size = new Size(104, 25);
            lblType.TabIndex = 2;
            lblType.Text = "Loại thiết bị";
            lblType.Click += lblType_Click;
            // 
            // lblEquipmentName
            // 
            lblEquipmentName.AutoSize = true;
            lblEquipmentName.Location = new Point(19, 71);
            lblEquipmentName.Name = "lblEquipmentName";
            lblEquipmentName.Size = new Size(98, 25);
            lblEquipmentName.TabIndex = 1;
            lblEquipmentName.Text = "Tên thiết bị";
            lblEquipmentName.Click += lblEquipmentName_Click;
            // 
            // lblEquipmentID
            // 
            lblEquipmentID.AutoSize = true;
            lblEquipmentID.Location = new Point(19, 30);
            lblEquipmentID.Name = "lblEquipmentID";
            lblEquipmentID.Size = new Size(97, 25);
            lblEquipmentID.TabIndex = 0;
            lblEquipmentID.Text = "Mã thiết bị";
            lblEquipmentID.Click += lblEquipmentID_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvEquipment);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Location = new Point(552, 126);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(487, 397);
            grpDanhSach.TabIndex = 3;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách thiết bị hiện có";
            grpDanhSach.Enter += grpDanhSach_Enter;
            // 
            // dgvEquipment
            // 
            dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipment.Dock = DockStyle.Fill;
            dgvEquipment.Location = new Point(3, 27);
            dgvEquipment.MultiSelect = false;
            dgvEquipment.Name = "dgvEquipment";
            dgvEquipment.RowHeadersVisible = false;
            dgvEquipment.RowHeadersWidth = 62;
            dgvEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipment.Size = new Size(481, 367);
            dgvEquipment.TabIndex = 0;
            dgvEquipment.CellContentClick += dgvEquipment_CellContentClick;
            // 
            // UserControlEquipment
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(panelEquipment);
            Name = "UserControlEquipment";
            Size = new Size(1039, 523);
            Load += UserControlEquipment_Load;
            panelEquipment.ResumeLayout(false);
            panelEquipment.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblEquipment;
        private Panel panelEquipment;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label lblSearch;
        private GroupBox grpThongTin;
        private Label lblStatus;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblImportDate;
        private Label lblBrand;
        private Label lblType;
        private Label lblEquipmentName;
        private Label lblEquipmentID;
        private Label lblNote;
        private TextBox txtBrand;
        private ComboBox cboType;
        private TextBox txtEquipmentName;
        private TextBox txtEquipmentID;
        private ComboBox cboStatus;
        private TextBox txtPrice;
        private NumericUpDown numQuantity;
        private DateTimePicker dtpImportDate;
        private TextBox txtNote;
        private Button btnCancel;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private GroupBox grpDanhSach;
        private DataGridView dgvEquipment;
    }
}
