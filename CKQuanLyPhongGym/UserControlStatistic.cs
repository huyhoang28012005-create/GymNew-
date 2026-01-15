using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks; // Thư viện xử lý bất đồng bộ
using System.Windows.Forms;
using Gym.BLL;      // Gọi tầng BLL
using Gym.Entities; // Gọi tầng Entities

namespace CKQuanLyPhongGym
{
    public partial class UserControlStatistic : UserControl
    {
        // 1. KHAI BÁO BLL
        private StatisticBLL _bll = new StatisticBLL();

        public UserControlStatistic()
        {
            InitializeComponent();
        }

        // --- 2. SỰ KIỆN LOAD FORM ---
        private async void UserControlStatistic_Load(object sender, EventArgs e)
        {
            // Tắt kiểm tra luồng để gán dữ liệu an toàn
            CheckForIllegalCrossThreadCalls = false;

            // Cài đặt ngày mặc định (Đầu tháng -> Cuối tháng)
            DateTime today = DateTime.Now;
            dtpFromDate.Value = new DateTime(today.Year, today.Month, 1);
            dtpToDate.Value = dtpFromDate.Value.AddMonths(1).AddDays(-1);

            // Cài đặt ComboBox loại báo cáo
            cboReportType.Items.Clear();
            cboReportType.Items.AddRange(new string[] {
                "Báo cáo Doanh thu",
                "Hội viên mới",
                "Sắp hết hạn",
                "Khách đang tập"
            });
            cboReportType.SelectedIndex = 0;

            // Tải dữ liệu lần đầu
            await FilterDataAsync();
        }

        // --- 3. NÚT LỌC DỮ LIỆU ---
        private async void btnFilter_Click(object sender, EventArgs e)
        {
            await FilterDataAsync();
        }

        // --- 4. HÀM XỬ LÝ CHÍNH (ASYNC) ---
        private async Task FilterDataAsync()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnFilter.Enabled = false;

                DateTime from = dtpFromDate.Value.Date;
                DateTime to = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1); // Lấy hết ngày cuối cùng
                string type = cboReportType.Text;

                dgvReport.DataSource = null;
                dgvReport.Columns.Clear();

                object data = null; // Biến chứa dữ liệu trả về

                switch (type)
                {
                    case "Báo cáo Doanh thu":
                        data = await _bll.GetRevenueReportAsync(from, to);
                        break;
                    case "Hội viên mới":
                        data = await _bll.GetNewMembersReportAsync(from, to);
                        break;
                    case "Sắp hết hạn":
                        // Lấy khách hết hạn trong 30 ngày tới
                        data = await _bll.GetExpiringMembersReportAsync(30);
                        break;
                    case "Khách đang tập":
                        data = await _bll.GetTrainingMembersReportAsync();
                        break;
                }

                dgvReport.DataSource = data;

                // Định dạng lại cột cho đẹp
                if (type == "Báo cáo Doanh thu") SetupRevenueColumns();
                else SetupMemberColumns();

                // Cập nhật các thẻ Dashboard phía trên
                await UpdateDashboardAsync(from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnFilter.Enabled = true;
            }
        }

        private async Task UpdateDashboardAsync(DateTime from, DateTime to)
        {
            try
            {
                // Chạy song song 4 task để tối ưu tốc độ
                var t1 = _bll.GetTotalRevenueAsync(from, to);
                var t2 = _bll.CountNewMembersAsync(from, to);
                var t3 = _bll.CountTrainingMembersAsync();
                var t4 = _bll.CountExpiringMembersAsync(7); // Sắp hết hạn trong 7 ngày

                await Task.WhenAll(t1, t2, t3, t4);

                lblRevenueValue.Text = (await t1).ToString("N0") + " VNĐ";
                lblMemberValue.Text = (await t2).ToString();
                lblTrainingValue.Text = (await t3).ToString();
                lblAlertValue.Text = (await t4).ToString();
            }
            catch (Exception ex)
            {
                // Chỉ log lỗi console, không hiện popup để tránh phiền người dùng
                Console.WriteLine("Lỗi Dashboard: " + ex.Message);
            }
        }

        // --- 5. CÁC HÀM ĐỊNH DẠNG CỘT ---
        private void SetupRevenueColumns()
        {
            if (dgvReport.Columns.Count == 0) return;

            if (dgvReport.Columns["Date"] != null)
            {
                dgvReport.Columns["Date"].HeaderText = "Ngày giao dịch";
                dgvReport.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvReport.Columns["Date"].Width = 140;
            }

            if (dgvReport.Columns["Content"] != null)
            {
                dgvReport.Columns["Content"].HeaderText = "Nội dung / Khách hàng";
                dgvReport.Columns["Content"].Width = 220;
            }

            if (dgvReport.Columns["Amount"] != null)
            {
                dgvReport.Columns["Amount"].HeaderText = "Số tiền";
                dgvReport.Columns["Amount"].DefaultCellStyle.Format = "N0";
                dgvReport.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvReport.Columns["Note"] != null) dgvReport.Columns["Note"].HeaderText = "Người lập";
        }

        private void SetupMemberColumns()
        {
            if (dgvReport.Columns.Count == 0) return;

            if (dgvReport.Columns["MemberID"] != null) dgvReport.Columns["MemberID"].HeaderText = "Mã HV";

            if (dgvReport.Columns["FullName"] != null)
            {
                dgvReport.Columns["FullName"].HeaderText = "Họ và Tên";
                dgvReport.Columns["FullName"].Width = 180;
            }

            if (dgvReport.Columns["Phone"] != null) dgvReport.Columns["Phone"].HeaderText = "SĐT";
            if (dgvReport.Columns["Package"] != null) dgvReport.Columns["Package"].HeaderText = "Gói tập";

            if (dgvReport.Columns["StartDate"] != null)
            {
                dgvReport.Columns["StartDate"].HeaderText = "Ngày ĐK";
                dgvReport.Columns["StartDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvReport.Columns["EndDate"] != null)
            {
                dgvReport.Columns["EndDate"].HeaderText = "Ngày Hết hạn";
                dgvReport.Columns["EndDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            // Ẩn cột thừa
            if (dgvReport.Columns["Gender"] != null) dgvReport.Columns["Gender"].Visible = false;
            if (dgvReport.Columns["Note"] != null) dgvReport.Columns["Note"].Visible = false;
            if (dgvReport.Columns["IsActive"] != null) dgvReport.Columns["IsActive"].Visible = false;
        }

        // --- 6. LOGIC IN ẤN (QUAN TRỌNG: Cần kéo PrintDocument vào Form) ---
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cboReportType.Text != "Báo cáo Doanh thu")
            {
                MessageBox.Show("Chức năng in trực tiếp chỉ hỗ trợ Báo cáo Doanh thu.\nVui lòng xuất Excel để in các báo cáo khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Kiểm tra xem đã có component in ấn chưa
            if (printDocument1 == null || printPreviewDialog1 == null)
            {
                MessageBox.Show("Chưa thêm PrintDocument hoặc PrintPreviewDialog vào Form Design!", "Lỗi cấu hình");
                return;
            }

            printPreviewDialog1.Document = printDocument1;
            ((Form)printPreviewDialog1).WindowState = FormWindowState.Maximized;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fontTitle = new Font("Arial", 20, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 12, FontStyle.Bold);
            Font fontContent = new Font("Arial", 11, FontStyle.Regular);
            Brush brush = Brushes.Black;

            float y = 50;
            float leftMargin = e.MarginBounds.Left;

            // Vẽ tiêu đề
            string title = "BÁO CÁO DOANH THU";
            SizeF titleSize = e.Graphics.MeasureString(title, fontTitle);
            float titleX = (e.PageBounds.Width - titleSize.Width) / 2;

            e.Graphics.DrawString(title, fontTitle, Brushes.DarkBlue, titleX, y);
            y += 40;

            e.Graphics.DrawString($"Từ ngày: {dtpFromDate.Value:dd/MM/yyyy}    Đến ngày: {dtpToDate.Value:dd/MM/yyyy}", fontContent, brush, leftMargin, y);
            y += 50;

            // Vẽ Header bảng
            float col1X = leftMargin;
            float col2X = leftMargin + 100;
            float col3X = leftMargin + 450;
            float col4X = leftMargin + 600;

            e.Graphics.DrawString("Ngày", fontHeader, Brushes.Black, col1X, y);
            e.Graphics.DrawString("Nội dung", fontHeader, Brushes.Black, col2X, y);
            e.Graphics.DrawString("Số tiền", fontHeader, Brushes.Black, col3X, y);
            e.Graphics.DrawString("Ghi chú", fontHeader, Brushes.Black, col4X, y);

            y += 25;
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, e.MarginBounds.Right, y);
            y += 10;

            decimal totalAmount = 0;

            // Vẽ nội dung bảng
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.IsNewRow) continue;

                string date = "";
                if (row.Cells["Date"].Value != null)
                    date = Convert.ToDateTime(row.Cells["Date"].Value).ToString("dd/MM/yyyy");

                string content = row.Cells["Content"].Value?.ToString() ?? "";

                decimal amount = 0;
                if (row.Cells["Amount"].Value != null)
                    decimal.TryParse(row.Cells["Amount"].Value.ToString(), out amount);

                string note = row.Cells["Note"].Value?.ToString() ?? "";
                totalAmount += amount;

                // Cắt chuỗi nếu quá dài
                if (content.Length > 35) content = content.Substring(0, 32) + "...";

                e.Graphics.DrawString(date, fontContent, brush, col1X, y);
                e.Graphics.DrawString(content, fontContent, brush, col2X, y);
                e.Graphics.DrawString(amount.ToString("N0"), fontContent, brush, col3X, y);
                e.Graphics.DrawString(note, fontContent, brush, col4X, y);

                y += 30;

                // Nếu hết trang thì dừng (chưa xử lý qua trang mới cho đơn giản)
                if (y > e.MarginBounds.Bottom) break;
            }

            y += 10;
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, e.MarginBounds.Right, y);
            y += 20;

            // Vẽ tổng cộng
            e.Graphics.DrawString($"TỔNG CỘNG: {totalAmount.ToString("N0")} VNĐ", new Font("Arial", 14, FontStyle.Bold), Brushes.Red, col2X, y);
        }

        // --- 7. LOGIC XUẤT EXCEL (CSV) ---
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "BaoCao_" + DateTime.Now.ToString("ddMMyyyy") + ".csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    // Lấy header
                    string[] columnNames = dgvReport.Columns.Cast<DataGridViewColumn>()
                                                .Where(c => c.Visible)
                                                .Select(column => column.HeaderText)
                                                .ToArray();
                    sb.AppendLine(string.Join(",", columnNames));

                    // Lấy data
                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string[] cells = row.Cells.Cast<DataGridViewCell>()
                                            .Where(c => c.OwningColumn.Visible)
                                            .Select(cell => (cell.Value?.ToString() ?? "").Replace(",", " ")) // Xử lý dấu phẩy để không vỡ CSV
                                            .ToArray();
                            sb.AppendLine(string.Join(",", cells));
                        }
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất file thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file: " + ex.Message);
            }
        }

        // --- CÁC SỰ KIỆN RỖNG (GIỮ NGUYÊN) ---
        private void pnlDashboard_Paint(object sender, PaintEventArgs e) { }
        private void grpFilter_Enter(object sender, EventArgs e) { }
        private void pnlCardRevenue_Paint(object sender, PaintEventArgs e) { }
        private void lblRevenueValue_Click(object sender, EventArgs e) { }
        private void lblRevenueTitle_Click(object sender, EventArgs e) { }
        private void pnlCardMember_Paint(object sender, PaintEventArgs e) { }
        private void lblMemberValue_Click(object sender, EventArgs e) { }
        private void lblMemberTitle_Click(object sender, EventArgs e) { }
        private void pnlCardTraining_Paint(object sender, PaintEventArgs e) { }
        private void lblTrainingValue_Click(object sender, EventArgs e) { }
        private void lblTrainingTitle_Click(object sender, EventArgs e) { }
        private void lblAlertValue_Click(object sender, EventArgs e) { }
        private void lblAlertTitle_Click(object sender, EventArgs e) { }
        private void pnlCardAlert_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void dtpFromDate_ValueChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void dtpToDate_ValueChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void cboReportType_SelectedIndexChanged(object sender, EventArgs e) { }
        private void grpReportDetail_Enter(object sender, EventArgs e) { }
        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void printPreviewDialog1_Load(object sender, EventArgs e) { }
    }
}