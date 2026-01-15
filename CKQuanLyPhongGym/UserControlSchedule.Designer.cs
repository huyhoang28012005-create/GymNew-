namespace CKQuanLyPhongGym
{
    partial class UserControlSchedule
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
            lblSchedule = new Label();
            panelSchedule = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnViewToday = new Button();
            dtpFilterDate = new DateTimePicker();
            lblDate = new Label();
            grpThongTin = new GroupBox();
            btnCancel = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            cboStatus = new ComboBox();
            txtContent = new TextBox();
            cboShift = new ComboBox();
            dtpDate = new DateTimePicker();
            cboMember = new ComboBox();
            cboPT = new ComboBox();
            txtScheduleID = new TextBox();
            labelStatus = new Label();
            labelContent = new Label();
            labelShift = new Label();
            labelDate = new Label();
            lblPT = new Label();
            lblMember = new Label();
            lblScheduleID = new Label();
            grpDanhSach = new GroupBox();
            dgvSchedule = new DataGridView();
            panelSchedule.SuspendLayout();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).BeginInit();
            SuspendLayout();
            // 
            // lblSchedule
            // 
            lblSchedule.AutoSize = true;
            lblSchedule.BackColor = Color.Gray;
            lblSchedule.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblSchedule.ForeColor = Color.FromArgb(255, 128, 0);
            lblSchedule.Location = new Point(6, 32);
            lblSchedule.Name = "lblSchedule";
            lblSchedule.Size = new Size(459, 54);
            lblSchedule.TabIndex = 0;
            lblSchedule.Text = "LỊCH TẬP VÀ BOOKING";
            lblSchedule.Click += lblSchedule_Click;
            // 
            // panelSchedule
            // 
            panelSchedule.BackColor = Color.Gray;
            panelSchedule.Controls.Add(btnSearch);
            panelSchedule.Controls.Add(txtSearch);
            panelSchedule.Controls.Add(btnViewToday);
            panelSchedule.Controls.Add(dtpFilterDate);
            panelSchedule.Controls.Add(lblDate);
            panelSchedule.Controls.Add(lblSchedule);
            panelSchedule.Dock = DockStyle.Top;
            panelSchedule.Location = new Point(0, 0);
            panelSchedule.Name = "panelSchedule";
            panelSchedule.Size = new Size(1039, 111);
            panelSchedule.TabIndex = 1;
            panelSchedule.Paint += panelSchedule_Paint;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(923, 64);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(617, 64);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 31);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnViewToday
            // 
            btnViewToday.Location = new Point(923, 16);
            btnViewToday.Name = "btnViewToday";
            btnViewToday.Size = new Size(112, 34);
            btnViewToday.TabIndex = 3;
            btnViewToday.Text = "Xem";
            btnViewToday.UseVisualStyleBackColor = true;
            btnViewToday.Click += btnViewToday_Click;
            // 
            // dtpFilterDate
            // 
            dtpFilterDate.Format = DateTimePickerFormat.Short;
            dtpFilterDate.Location = new Point(617, 16);
            dtpFilterDate.Name = "dtpFilterDate";
            dtpFilterDate.Size = new Size(300, 31);
            dtpFilterDate.TabIndex = 2;
            dtpFilterDate.ValueChanged += dtpFilterDate_ValueChanged;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.White;
            lblDate.ForeColor = Color.Black;
            lblDate.Location = new Point(479, 21);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(123, 25);
            lblDate.TabIndex = 1;
            lblDate.Text = "Xem lịch ngày";
            lblDate.Click += lblDate_Click;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnCancel);
            grpThongTin.Controls.Add(btnSave);
            grpThongTin.Controls.Add(btnDelete);
            grpThongTin.Controls.Add(btnEdit);
            grpThongTin.Controls.Add(btnAdd);
            grpThongTin.Controls.Add(cboStatus);
            grpThongTin.Controls.Add(txtContent);
            grpThongTin.Controls.Add(cboShift);
            grpThongTin.Controls.Add(dtpDate);
            grpThongTin.Controls.Add(cboMember);
            grpThongTin.Controls.Add(cboPT);
            grpThongTin.Controls.Add(txtScheduleID);
            grpThongTin.Controls.Add(labelStatus);
            grpThongTin.Controls.Add(labelContent);
            grpThongTin.Controls.Add(labelShift);
            grpThongTin.Controls.Add(labelDate);
            grpThongTin.Controls.Add(lblPT);
            grpThongTin.Controls.Add(lblMember);
            grpThongTin.Controls.Add(lblScheduleID);
            grpThongTin.Dock = DockStyle.Left;
            grpThongTin.Location = new Point(0, 111);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(413, 412);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin buổi tập";
            grpThongTin.Enter += grpThongTin_Enter;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Silver;
            btnCancel.Location = new Point(237, 362);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Bỏ qua";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Cyan;
            btnSave.Location = new Point(80, 362);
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
            btnDelete.Location = new Point(295, 322);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Hủy lịch";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Yellow;
            btnEdit.Location = new Point(155, 322);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 18;
            btnEdit.Text = "Dời lịch";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(6, 322);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Đặt lịch";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(155, 283);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(252, 33);
            cboStatus.TabIndex = 13;
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;
            // 
            // txtContent
            // 
            txtContent.Location = new Point(155, 241);
            txtContent.Name = "txtContent";
            txtContent.Size = new Size(252, 31);
            txtContent.TabIndex = 12;
            txtContent.TextChanged += txtContent_TextChanged;
            // 
            // cboShift
            // 
            cboShift.FormattingEnabled = true;
            cboShift.Location = new Point(155, 194);
            cboShift.Name = "cboShift";
            cboShift.Size = new Size(252, 33);
            cboShift.TabIndex = 11;
            cboShift.SelectedIndexChanged += cboShift_SelectedIndexChanged;
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(155, 152);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(252, 31);
            dtpDate.TabIndex = 10;
            dtpDate.ValueChanged += dtpDate_ValueChanged;
            // 
            // cboMember
            // 
            cboMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMember.FormattingEnabled = true;
            cboMember.Location = new Point(155, 69);
            cboMember.Name = "cboMember";
            cboMember.Size = new Size(252, 33);
            cboMember.TabIndex = 9;
            cboMember.SelectedIndexChanged += cboMember_SelectedIndexChanged;
            // 
            // cboPT
            // 
            cboPT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPT.FormattingEnabled = true;
            cboPT.Location = new Point(155, 108);
            cboPT.Name = "cboPT";
            cboPT.Size = new Size(252, 33);
            cboPT.TabIndex = 8;
            cboPT.SelectedIndexChanged += cboPT_SelectedIndexChanged;
            // 
            // txtScheduleID
            // 
            txtScheduleID.Location = new Point(155, 27);
            txtScheduleID.Name = "txtScheduleID";
            txtScheduleID.ReadOnly = true;
            txtScheduleID.Size = new Size(252, 31);
            txtScheduleID.TabIndex = 7;
            txtScheduleID.TextChanged += txtScheduleID_TextChanged;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(3, 291);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(89, 25);
            labelStatus.TabIndex = 6;
            labelStatus.Text = "Trạng thái";
            labelStatus.Click += labelStatus_Click;
            // 
            // labelContent
            // 
            labelContent.AutoSize = true;
            labelContent.Location = new Point(3, 241);
            labelContent.Name = "labelContent";
            labelContent.Size = new Size(118, 25);
            labelContent.TabIndex = 5;
            labelContent.Text = "Nội dung tập";
            labelContent.Click += labelContent_Click;
            // 
            // labelShift
            // 
            labelShift.AutoSize = true;
            labelShift.Location = new Point(3, 194);
            labelShift.Name = "labelShift";
            labelShift.Size = new Size(107, 25);
            labelShift.TabIndex = 4;
            labelShift.Text = "Ca tập / Giờ";
            labelShift.Click += labelShift_Click;
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(3, 152);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(85, 25);
            labelDate.TabIndex = 3;
            labelDate.Text = "Ngày tập";
            labelDate.Click += labelDate_Click;
            // 
            // lblPT
            // 
            lblPT.AutoSize = true;
            lblPT.Location = new Point(3, 108);
            lblPT.Name = "lblPT";
            lblPT.Size = new Size(138, 25);
            lblPT.TabIndex = 2;
            lblPT.Text = "Huấn luyện viên";
            lblPT.Click += lblPT_Click;
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Location = new Point(3, 67);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(77, 25);
            lblMember.TabIndex = 1;
            lblMember.Text = "Hội viên";
            lblMember.Click += lblMember_Click;
            // 
            // lblScheduleID
            // 
            lblScheduleID.AutoSize = true;
            lblScheduleID.Location = new Point(3, 27);
            lblScheduleID.Name = "lblScheduleID";
            lblScheduleID.Size = new Size(68, 25);
            lblScheduleID.TabIndex = 0;
            lblScheduleID.Text = "Mã lịch";
            lblScheduleID.Click += lblScheduleID_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvSchedule);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Location = new Point(413, 111);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(626, 412);
            grpDanhSach.TabIndex = 3;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách lịch tập";
            grpDanhSach.Enter += grpDanhSach_Enter;
            // 
            // dgvSchedule
            // 
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedule.Dock = DockStyle.Fill;
            dgvSchedule.Location = new Point(3, 27);
            dgvSchedule.Name = "dgvSchedule";
            dgvSchedule.ReadOnly = true;
            dgvSchedule.RowHeadersWidth = 62;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.Size = new Size(620, 382);
            dgvSchedule.TabIndex = 0;
            dgvSchedule.CellContentClick += dgvSchedule_CellContentClick;
            // 
            // UserControlSchedule
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(panelSchedule);
            Name = "UserControlSchedule";
            Size = new Size(1039, 523);
            Load += UserControlSchedule_Load;
            panelSchedule.ResumeLayout(false);
            panelSchedule.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblSchedule;
        private Panel panelSchedule;
        private Button btnViewToday;
        private DateTimePicker dtpFilterDate;
        private Label lblDate;
        private Button btnSearch;
        private TextBox txtSearch;
        private GroupBox grpThongTin;
        private Label labelStatus;
        private Label labelContent;
        private Label labelShift;
        private Label labelDate;
        private Label lblPT;
        private Label lblMember;
        private Label lblScheduleID;
        private ComboBox cboStatus;
        private TextBox txtContent;
        private ComboBox cboShift;
        private DateTimePicker dtpDate;
        private ComboBox cboMember;
        private ComboBox cboPT;
        private TextBox txtScheduleID;
        private Button btnCancel;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private GroupBox grpDanhSach;
        private DataGridView dgvSchedule;
    }
}
