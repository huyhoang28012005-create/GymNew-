using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks; // Quan trọng: Để dùng Task
using System.Windows.Forms;
using Gym.BLL;
using Gym.Entities;

namespace CKQuanLyPhongGym
{
    public partial class UserControlSchedule : UserControl
    {
        // Khai báo các BLL
        private readonly ScheduleBLL _bll = new ScheduleBLL();
        private readonly MemberBLL _memberBll = new MemberBLL();
        private readonly StaffBLL _staffBll = new StaffBLL();

        private bool _isAdding = false;
        private bool _isLoading = true; // Biến cờ để tránh lỗi xung đột sự kiện

        public UserControlSchedule()
        {
            InitializeComponent();
        }

        // --- 1. LOAD FORM (ASYNC) ---
        private async void UserControlSchedule_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            _isLoading = true; // Bật cờ đang tải

            try
            {
                // Tải dữ liệu ComboBox song song (Nhanh hơn)
                var taskMembers = _memberBll.GetAllAsync();
                var taskStaffs = _staffBll.GetAllAsync(); // Đảm bảo StaffBLL đã có hàm GetAllAsync

                await Task.WhenAll(taskMembers, taskStaffs); // Chờ cả 2 xong

                // Gán dữ liệu
                cboMember.DataSource = taskMembers.Result;
                cboMember.DisplayMember = "FullName";

                cboPT.DataSource = taskStaffs.Result;
                cboPT.DisplayMember = "FullName";

                // Khởi tạo các ComboBox tĩnh
                if (cboShift.Items.Count == 0)
                {
                    cboShift.Items.AddRange(new string[] { "06:00 - 08:00", "08:00 - 10:00", "14:00 - 16:00", "16:00 - 18:00", "18:00 - 20:00" });
                    cboShift.SelectedIndex = 0;
                }

                if (cboStatus.Items.Count == 0)
                {
                    cboStatus.Items.AddRange(new string[] { "Chưa tập", "Đã hoàn thành", "Hủy" });
                    cboStatus.SelectedIndex = 0;
                }

                dtpFilterDate.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo: " + ex.Message);
            }
            finally
            {
                _isLoading = false; // Tắt cờ
            }

            // Gọi hàm lọc Async lần đầu
            await FilterDataByDateAsync();
            SetEditingMode(false);
        }

        // --- 2. HÀM LỌC DỮ LIỆU (ASYNC) ---
        private async Task FilterDataByDateAsync()
        {
            DateTime selectedDate = dtpFilterDate.Value.Date;
            try
            {
                // Gọi hàm Async từ BLL -> Sẽ không bị đơ giao diện
                var filteredList = await _bll.GetByDateAsync(selectedDate); //
                LoadDataToGrid(filteredList);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch tập: " + ex.Message);
            }
        }

        private void LoadDataToGrid(List<Schedule> data)
        {
            dgvSchedule.DataSource = null;
            dgvSchedule.DataSource = data;

            if (dgvSchedule.Columns.Count > 0)
            {
                if (dgvSchedule.Columns["ScheduleID"] != null) dgvSchedule.Columns["ScheduleID"].HeaderText = "Mã Lịch";
                if (dgvSchedule.Columns["MemberName"] != null) dgvSchedule.Columns["MemberName"].HeaderText = "Hội viên";
                if (dgvSchedule.Columns["PTName"] != null) dgvSchedule.Columns["PTName"].HeaderText = "HLV";

                if (dgvSchedule.Columns["TrainingDate"] != null)
                {
                    dgvSchedule.Columns["TrainingDate"].HeaderText = "Ngày tập";
                    dgvSchedule.Columns["TrainingDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                if (dgvSchedule.Columns["Shift"] != null) dgvSchedule.Columns["Shift"].HeaderText = "Ca tập";
                if (dgvSchedule.Columns["Content"] != null) dgvSchedule.Columns["Content"].HeaderText = "Nội dung";
                if (dgvSchedule.Columns["Status"] != null) dgvSchedule.Columns["Status"].HeaderText = "Trạng thái";
            }
        }

        // --- 3. SỰ KIỆN BỘ LỌC NGÀY ---
        private async void dtpFilterDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isLoading) return; // Nếu đang load form thì bỏ qua để tránh xung đột
            await FilterDataByDateAsync();
        }

        private void btnViewToday_Click(object sender, EventArgs e)
        {
            dtpFilterDate.Value = DateTime.Today; // Sự kiện ValueChanged ở trên sẽ tự chạy
        }

        // --- 4. CÁC NÚT CRUD (ASYNC) ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            SetEditingMode(true);
            ClearInput();
            txtScheduleID.Text = "SCH" + DateTime.Now.ToString("HHmmss");
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cboMember.Text) || string.IsNullOrEmpty(cboPT.Text))
            {
                MessageBox.Show("Vui lòng chọn Hội viên và PT!", "Lỗi");
                return;
            }

            try
            {
                Schedule sch = new Schedule
                {
                    ScheduleID = txtScheduleID.Text,
                    MemberName = cboMember.Text,
                    PTName = cboPT.Text,
                    TrainingDate = dtpDate.Value,
                    Shift = cboShift.Text,
                    Content = txtContent.Text,
                    Status = cboStatus.Text
                };

                if (_isAdding)
                {
                    await _bll.AddAsync(sch); // Gọi Async
                    MessageBox.Show("Đặt lịch thành công!");
                }
                else
                {
                    await _bll.UpdateAsync(sch); // Gọi Async
                    MessageBox.Show("Cập nhật lịch thành công!");
                }

                SetEditingMode(false);

                // Chuyển bộ lọc đến ngày vừa đặt để người dùng thấy kết quả
                if (dtpFilterDate.Value.Date != dtpDate.Value.Date)
                {
                    dtpFilterDate.Value = dtpDate.Value;
                }
                else
                {
                    await FilterDataByDateAsync(); // Reload nếu cùng ngày
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtScheduleID.Text)) return;

            if (MessageBox.Show("Bạn có chắc muốn hủy lịch này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await _bll.DeleteAsync(txtScheduleID.Text); // Gọi Async
                    await FilterDataByDateAsync();
                    ClearInput();
                    MessageBox.Show("Đã hủy lịch tập!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            // Gọi hàm tìm kiếm Async
            var result = await _bll.SearchAsync(keyword);
            LoadDataToGrid(result);
        }

        // --- CÁC HÀM HỖ TRỢ KHÁC (GIỮ NGUYÊN) ---
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtScheduleID.Text)) return;
            _isAdding = false;
            SetEditingMode(true);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetEditingMode(false);
            ClearInput();
        }

        private void dgvSchedule_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSchedule.Rows[e.RowIndex];
            txtScheduleID.Text = row.Cells["ScheduleID"].Value?.ToString();
            cboMember.Text = row.Cells["MemberName"].Value?.ToString();
            cboPT.Text = row.Cells["PTName"].Value?.ToString();
            if (row.Cells["TrainingDate"].Value != null)
                dtpDate.Value = Convert.ToDateTime(row.Cells["TrainingDate"].Value);
            cboShift.Text = row.Cells["Shift"].Value?.ToString();
            txtContent.Text = row.Cells["Content"].Value?.ToString();
            cboStatus.Text = row.Cells["Status"].Value?.ToString();
        }

        private void SetEditingMode(bool enable)
        {
            cboMember.Enabled = enable; cboPT.Enabled = enable; dtpDate.Enabled = enable;
            cboShift.Enabled = enable; txtContent.Enabled = enable; cboStatus.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
            btnSave.Visible = enable; btnCancel.Visible = enable; dgvSchedule.Enabled = !enable;
        }

        private void ClearInput()
        {
            txtScheduleID.Text = "";
            if (cboMember.Items.Count > 0) cboMember.SelectedIndex = 0;
            if (cboPT.Items.Count > 0) cboPT.SelectedIndex = 0;
            dtpDate.Value = dtpFilterDate.Value;
            if (cboShift.Items.Count > 0) cboShift.SelectedIndex = 0;
            txtContent.Text = "";
            cboStatus.SelectedIndex = 0;
        }

        // Sự kiện rỗng (để tránh lỗi Designer)
        private void dgvSchedule_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvSchedule_CellClick(sender, e); }
        private void panelSchedule_Paint(object sender, PaintEventArgs e) { }
        private void lblSchedule_Click(object sender, EventArgs e) { }
        private void lblDate_Click(object sender, EventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void grpThongTin_Enter(object sender, EventArgs e) { }
        private void lblScheduleID_Click(object sender, EventArgs e) { }
        private void txtScheduleID_TextChanged(object sender, EventArgs e) { }
        private void lblMember_Click(object sender, EventArgs e) { }
        private void cboMember_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblPT_Click(object sender, EventArgs e) { }
        private void cboPT_SelectedIndexChanged(object sender, EventArgs e) { }
        private void labelDate_Click(object sender, EventArgs e) { }
        private void dtpDate_ValueChanged(object sender, EventArgs e) { }
        private void labelShift_Click(object sender, EventArgs e) { }
        private void cboShift_SelectedIndexChanged(object sender, EventArgs e) { }
        private void labelContent_Click(object sender, EventArgs e) { }
        private void txtContent_TextChanged(object sender, EventArgs e) { }
        private void labelStatus_Click(object sender, EventArgs e) { }
        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e) { }
        private void grpDanhSach_Enter(object sender, EventArgs e) { }
    }
}