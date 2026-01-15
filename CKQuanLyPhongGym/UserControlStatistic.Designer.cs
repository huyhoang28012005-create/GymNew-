namespace CKQuanLyPhongGym
{
    partial class UserControlStatistic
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlStatistic));
            pnlDashboard = new Panel();
            pnlCardAlert = new Panel();
            lblAlertTitle = new Label();
            lblAlertValue = new Label();
            pnlCardTraining = new Panel();
            lblTrainingTitle = new Label();
            lblTrainingValue = new Label();
            pnlCardMember = new Panel();
            lblMemberTitle = new Label();
            lblMemberValue = new Label();
            pnlCardRevenue = new Panel();
            lblRevenueTitle = new Label();
            lblRevenueValue = new Label();
            grpFilter = new GroupBox();
            btnPrint = new Button();
            btnExportExcel = new Button();
            btnFilter = new Button();
            dtpToDate = new DateTimePicker();
            label2 = new Label();
            cboReportType = new ComboBox();
            dtpFromDate = new DateTimePicker();
            label3 = new Label();
            label1 = new Label();
            grpReportDetail = new GroupBox();
            dgvReport = new DataGridView();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            pnlDashboard.SuspendLayout();
            pnlCardAlert.SuspendLayout();
            pnlCardTraining.SuspendLayout();
            pnlCardMember.SuspendLayout();
            pnlCardRevenue.SuspendLayout();
            grpFilter.SuspendLayout();
            grpReportDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // pnlDashboard
            // 
            pnlDashboard.Controls.Add(pnlCardAlert);
            pnlDashboard.Controls.Add(pnlCardTraining);
            pnlDashboard.Controls.Add(pnlCardMember);
            pnlDashboard.Controls.Add(pnlCardRevenue);
            pnlDashboard.Dock = DockStyle.Top;
            pnlDashboard.Location = new Point(0, 0);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(10);
            pnlDashboard.Size = new Size(1065, 150);
            pnlDashboard.TabIndex = 0;
            pnlDashboard.Paint += pnlDashboard_Paint;
            // 
            // pnlCardAlert
            // 
            pnlCardAlert.BackColor = Color.IndianRed;
            pnlCardAlert.Controls.Add(lblAlertTitle);
            pnlCardAlert.Controls.Add(lblAlertValue);
            pnlCardAlert.Dock = DockStyle.Fill;
            pnlCardAlert.Location = new Point(622, 10);
            pnlCardAlert.Name = "pnlCardAlert";
            pnlCardAlert.Size = new Size(216, 130);
            pnlCardAlert.TabIndex = 1;
            pnlCardAlert.Paint += pnlCardAlert_Paint;
            // 
            // lblAlertTitle
            // 
            lblAlertTitle.AutoSize = true;
            lblAlertTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblAlertTitle.ForeColor = Color.White;
            lblAlertTitle.Location = new Point(23, 10);
            lblAlertTitle.Name = "lblAlertTitle";
            lblAlertTitle.Size = new Size(174, 30);
            lblAlertTitle.TabIndex = 2;
            lblAlertTitle.Text = "Sắp hết hạn gói";
            lblAlertTitle.Click += lblAlertTitle_Click;
            // 
            // lblAlertValue
            // 
            lblAlertValue.AutoSize = true;
            lblAlertValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblAlertValue.ForeColor = Color.White;
            lblAlertValue.Location = new Point(23, 64);
            lblAlertValue.Name = "lblAlertValue";
            lblAlertValue.Size = new Size(46, 54);
            lblAlertValue.TabIndex = 2;
            lblAlertValue.Text = "0";
            lblAlertValue.Click += lblAlertValue_Click;
            // 
            // pnlCardTraining
            // 
            pnlCardTraining.BackColor = Color.FromArgb(255, 128, 0);
            pnlCardTraining.Controls.Add(lblTrainingTitle);
            pnlCardTraining.Controls.Add(lblTrainingValue);
            pnlCardTraining.Dock = DockStyle.Right;
            pnlCardTraining.Location = new Point(838, 10);
            pnlCardTraining.Name = "pnlCardTraining";
            pnlCardTraining.Size = new Size(217, 130);
            pnlCardTraining.TabIndex = 3;
            pnlCardTraining.Paint += pnlCardTraining_Paint;
            // 
            // lblTrainingTitle
            // 
            lblTrainingTitle.AutoSize = true;
            lblTrainingTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTrainingTitle.ForeColor = Color.White;
            lblTrainingTitle.Location = new Point(33, 20);
            lblTrainingTitle.Name = "lblTrainingTitle";
            lblTrainingTitle.Size = new Size(176, 30);
            lblTrainingTitle.TabIndex = 1;
            lblTrainingTitle.Text = "Khách đang tập";
            lblTrainingTitle.Click += lblTrainingTitle_Click;
            // 
            // lblTrainingValue
            // 
            lblTrainingValue.AutoSize = true;
            lblTrainingValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTrainingValue.ForeColor = Color.White;
            lblTrainingValue.Location = new Point(33, 64);
            lblTrainingValue.Name = "lblTrainingValue";
            lblTrainingValue.Size = new Size(46, 54);
            lblTrainingValue.TabIndex = 0;
            lblTrainingValue.Text = "0";
            lblTrainingValue.Click += lblTrainingValue_Click;
            // 
            // pnlCardMember
            // 
            pnlCardMember.BackColor = Color.DodgerBlue;
            pnlCardMember.Controls.Add(lblMemberTitle);
            pnlCardMember.Controls.Add(lblMemberValue);
            pnlCardMember.Dock = DockStyle.Left;
            pnlCardMember.Location = new Point(397, 10);
            pnlCardMember.Name = "pnlCardMember";
            pnlCardMember.Size = new Size(225, 130);
            pnlCardMember.TabIndex = 2;
            pnlCardMember.Paint += pnlCardMember_Paint;
            // 
            // lblMemberTitle
            // 
            lblMemberTitle.AutoSize = true;
            lblMemberTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblMemberTitle.ForeColor = Color.White;
            lblMemberTitle.Location = new Point(28, 10);
            lblMemberTitle.Name = "lblMemberTitle";
            lblMemberTitle.Size = new Size(144, 30);
            lblMemberTitle.TabIndex = 1;
            lblMemberTitle.Text = "Hội viên mới";
            lblMemberTitle.Click += lblMemberTitle_Click;
            // 
            // lblMemberValue
            // 
            lblMemberValue.AutoSize = true;
            lblMemberValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblMemberValue.ForeColor = Color.White;
            lblMemberValue.Location = new Point(45, 64);
            lblMemberValue.Name = "lblMemberValue";
            lblMemberValue.Size = new Size(46, 54);
            lblMemberValue.TabIndex = 0;
            lblMemberValue.Text = "0";
            lblMemberValue.Click += lblMemberValue_Click;
            // 
            // pnlCardRevenue
            // 
            pnlCardRevenue.BackColor = Color.SeaGreen;
            pnlCardRevenue.Controls.Add(lblRevenueTitle);
            pnlCardRevenue.Controls.Add(lblRevenueValue);
            pnlCardRevenue.Dock = DockStyle.Left;
            pnlCardRevenue.Location = new Point(10, 10);
            pnlCardRevenue.Name = "pnlCardRevenue";
            pnlCardRevenue.Size = new Size(387, 130);
            pnlCardRevenue.TabIndex = 0;
            pnlCardRevenue.Paint += pnlCardRevenue_Paint;
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.AutoSize = true;
            lblRevenueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblRevenueTitle.ForeColor = Color.White;
            lblRevenueTitle.Location = new Point(21, 10);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(127, 30);
            lblRevenueTitle.TabIndex = 1;
            lblRevenueTitle.Text = "Doanh thu ";
            lblRevenueTitle.Click += lblRevenueTitle_Click;
            // 
            // lblRevenueValue
            // 
            lblRevenueValue.AutoSize = true;
            lblRevenueValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblRevenueValue.ForeColor = Color.White;
            lblRevenueValue.Location = new Point(21, 64);
            lblRevenueValue.Name = "lblRevenueValue";
            lblRevenueValue.Size = new Size(146, 54);
            lblRevenueValue.TabIndex = 0;
            lblRevenueValue.Text = "0 VNĐ";
            lblRevenueValue.Click += lblRevenueValue_Click;
            // 
            // grpFilter
            // 
            grpFilter.Controls.Add(btnPrint);
            grpFilter.Controls.Add(btnExportExcel);
            grpFilter.Controls.Add(btnFilter);
            grpFilter.Controls.Add(dtpToDate);
            grpFilter.Controls.Add(label2);
            grpFilter.Controls.Add(cboReportType);
            grpFilter.Controls.Add(dtpFromDate);
            grpFilter.Controls.Add(label3);
            grpFilter.Controls.Add(label1);
            grpFilter.Dock = DockStyle.Top;
            grpFilter.Location = new Point(0, 150);
            grpFilter.Name = "grpFilter";
            grpFilter.Size = new Size(1065, 141);
            grpFilter.TabIndex = 1;
            grpFilter.TabStop = false;
            grpFilter.Text = "Bộ lọc và Tác vụ";
            grpFilter.Enter += grpFilter_Enter;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DarkViolet;
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(906, 92);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(112, 34);
            btnPrint.TabIndex = 8;
            btnPrint.Text = "IN BÁO CÁO";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = Color.ForestGreen;
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Location = new Point(906, 39);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(112, 34);
            btnExportExcel.TabIndex = 7;
            btnExportExcel.Text = "Xuất Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.RoyalBlue;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(588, 89);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(152, 34);
            btnFilter.TabIndex = 6;
            btnFilter.Text = "Xem Kết Quả";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // dtpToDate
            // 
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(125, 92);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(300, 31);
            dtpToDate.TabIndex = 3;
            dtpToDate.ValueChanged += dtpToDate_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 92);
            label2.Name = "label2";
            label2.Size = new Size(88, 25);
            label2.TabIndex = 2;
            label2.Text = "Đến ngày";
            label2.Click += label2_Click;
            // 
            // cboReportType
            // 
            cboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReportType.FormattingEnabled = true;
            cboReportType.Location = new Point(588, 39);
            cboReportType.Name = "cboReportType";
            cboReportType.Size = new Size(263, 33);
            cboReportType.TabIndex = 5;
            cboReportType.SelectedIndexChanged += cboReportType_SelectedIndexChanged;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(125, 39);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(300, 31);
            dtpFromDate.TabIndex = 1;
            dtpFromDate.ValueChanged += dtpFromDate_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(460, 39);
            label3.Name = "label3";
            label3.Size = new Size(113, 25);
            label3.TabIndex = 4;
            label3.Text = "Loại báo cáo";
            label3.Click += label3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 39);
            label1.Name = "label1";
            label1.Size = new Size(76, 25);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày";
            label1.Click += label1_Click;
            // 
            // grpReportDetail
            // 
            grpReportDetail.Controls.Add(dgvReport);
            grpReportDetail.Dock = DockStyle.Fill;
            grpReportDetail.Location = new Point(0, 291);
            grpReportDetail.Name = "grpReportDetail";
            grpReportDetail.Size = new Size(1065, 232);
            grpReportDetail.TabIndex = 2;
            grpReportDetail.TabStop = false;
            grpReportDetail.Text = "Báo cáo thống kê";
            grpReportDetail.Enter += grpReportDetail_Enter;
            // 
            // dgvReport
            // 
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(3, 27);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowHeadersWidth = 62;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1059, 202);
            dgvReport.TabIndex = 0;
            dgvReport.CellContentClick += dgvReport_CellContentClick;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.UseAntiAlias = true;
            printPreviewDialog1.Visible = false;
            printPreviewDialog1.Load += printPreviewDialog1_Load;
            // 
            // UserControlStatistic
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpReportDetail);
            Controls.Add(grpFilter);
            Controls.Add(pnlDashboard);
            Name = "UserControlStatistic";
            Size = new Size(1065, 523);
            Load += UserControlStatistic_Load;
            pnlDashboard.ResumeLayout(false);
            pnlCardAlert.ResumeLayout(false);
            pnlCardAlert.PerformLayout();
            pnlCardTraining.ResumeLayout(false);
            pnlCardTraining.PerformLayout();
            pnlCardMember.ResumeLayout(false);
            pnlCardMember.PerformLayout();
            pnlCardRevenue.ResumeLayout(false);
            pnlCardRevenue.PerformLayout();
            grpFilter.ResumeLayout(false);
            grpFilter.PerformLayout();
            grpReportDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDashboard;
        private Panel pnlCardRevenue;
        private Label lblRevenueTitle;
        private Label lblRevenueValue;
        private Panel pnlCardTraining;
        private Label lblTrainingTitle;
        private Label lblTrainingValue;
        private Panel pnlCardMember;
        private Label lblMemberTitle;
        private Label lblMemberValue;
        private Panel pnlCardAlert;
        private Label lblAlertTitle;
        private Label lblAlertValue;
        private GroupBox grpFilter;
        private DateTimePicker dtpFromDate;
        private Label label1;
        private Button btnFilter;
        private ComboBox cboReportType;
        private Label label3;
        private DateTimePicker dtpToDate;
        private Label label2;
        private Button btnPrint;
        private Button btnExportExcel;
        private GroupBox grpReportDetail;
        private DataGridView dgvReport;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}
