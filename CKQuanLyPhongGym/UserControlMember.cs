using System;
using System.Drawing;
using System.Threading.Tasks; // Cần thiết cho Async
using System.Windows.Forms;
using Gym.BLL;      // Gọi BLL
using Gym.Entities; // Gọi Entity

namespace CKQuanLyPhongGym
{
    public partial class UserControlMember : UserControl
    {
        // 1. KHAI BÁO BLL
        // Cần cả MemberBLL (để quản lý khách) và GymPackageBLL (để đổ dữ liệu vào ComboBox gói tập)
        private readonly MemberBLL _memberBLL = new MemberBLL();
        private readonly GymPackageBLL _packageBLL = new GymPackageBLL();

        private bool _isAdding = false;

        public UserControlMember()
        {
            InitializeComponent();
        }

        // --- 2. SỰ KIỆN LOAD FORM ---
        private async void UserControlMember_Load(object sender, EventArgs e)
        {
            // Tắt kiểm tra luồng để gán dữ liệu an toàn
            CheckForIllegalCrossThreadCalls = false;

            // 1. Tải danh sách Gói tập vào ComboBox (Lấy từ DB thay vì add cứng)
            await LoadPackagesToComboBox();

            // 2. Tải danh sách Hội viên
            await LoadDataToGridAsync();

            SetEditingMode(false);
        }

        // --- 3. CÁC HÀM HỖ TRỢ TẢI DỮ LIỆU ---

        private async Task LoadPackagesToComboBox()
        {
            try
            {
                var packages = await _packageBLL.GetAllAsync();

                cboPackage.DataSource = packages;
                cboPackage.DisplayMember = "PackageName"; // Hiển thị tên gói
                cboPackage.ValueMember = "PackageName";   // Giá trị lấy tên gói (để lưu vào bảng Member.Package)
                cboPackage.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải gói tập: " + ex.Message);
            }
        }

        private async Task LoadDataToGridAsync()
        {
            try
            {
                // Gọi hàm Async từ BLL
                var data = await _memberBLL.GetAllAsync();

                dgvMember.DataSource = null;
                dgvMember.DataSource = data;

                // Định dạng tên cột (Khớp chính xác với Entity Member.cs)
                if (dgvMember.Columns.Count > 0)
                {
                    if (dgvMember.Columns["MemberID"] != null) dgvMember.Columns["MemberID"].HeaderText = "Mã HV";
                    if (dgvMember.Columns["FullName"] != null) dgvMember.Columns["FullName"].HeaderText = "Họ và Tên";
                    if (dgvMember.Columns["Phone"] != null) dgvMember.Columns["Phone"].HeaderText = "SĐT";
                    if (dgvMember.Columns["Gender"] != null) dgvMember.Columns["Gender"].HeaderText = "Giới tính";
                    if (dgvMember.Columns["Package"] != null) dgvMember.Columns["Package"].HeaderText = "Gói tập";

                    if (dgvMember.Columns["StartDate"] != null)
                    {
                        dgvMember.Columns["StartDate"].HeaderText = "Ngày ĐK";
                        dgvMember.Columns["StartDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }

                    if (dgvMember.Columns["EndDate"] != null)
                    {
                        dgvMember.Columns["EndDate"].HeaderText = "Ngày HH";
                        dgvMember.Columns["EndDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }

                    if (dgvMember.Columns["Note"] != null) dgvMember.Columns["Note"].HeaderText = "Ghi chú";

                    // Ẩn cột không cần thiết (ví dụ IsActive nếu muốn)
                    if (dgvMember.Columns["IsActive"] != null) dgvMember.Columns["IsActive"].Visible = false;
                }

                HighlightExpiringMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Tô màu khách sắp hết hạn
        private void HighlightExpiringMembers()
        {
            foreach (DataGridViewRow row in dgvMember.Rows)
            {
                if (row.Cells["EndDate"].Value != null && row.Cells["EndDate"].Value != DBNull.Value)
                {
                    DateTime endDate = Convert.ToDateTime(row.Cells["EndDate"].Value);
                    if (endDate < DateTime.Now)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink; // Hết hạn
                    }
                    else if ((endDate - DateTime.Now).TotalDays <= 7)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow; // Sắp hết hạn
                    }
                }
            }
        }

        private void SetEditingMode(bool enable)
        {
            txtFullName.Enabled = enable;
            txtPhone.Enabled = enable;
            radMale.Enabled = enable;
            radFemale.Enabled = enable;
            cboPackage.Enabled = enable;
            dtpStartDate.Enabled = enable;
            dtpEndDate.Enabled = enable;
            txtNote.Enabled = enable;

            btnAdd.Enabled = !enable;
            btnEdit.Enabled = !enable;
            btnDelete.Enabled = !enable;
            btnSave.Visible = enable;
            btnCancel.Visible = enable;
            dgvMember.Enabled = !enable;
        }

        private void ClearInput()
        {
            txtMemberID.Text = "";
            txtFullName.Text = "";
            txtPhone.Text = "";
            radMale.Checked = true;
            cboPackage.SelectedIndex = -1;
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddMonths(1);
            txtNote.Text = "";
        }

        // --- 4. CÁC NÚT CHỨC NĂNG (CRUD) ---

        // THÊM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            SetEditingMode(true);
            ClearInput();

            // Tự sinh mã: HV + thời gian hiện tại
            txtMemberID.Text = "HV" + DateTime.Now.ToString("ddHHmm");
            txtFullName.Focus();
        }

        // SỬA
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMemberID.Text))
            {
                MessageBox.Show("Vui lòng chọn hội viên cần sửa!");
                return;
            }
            _isAdding = false;
            SetEditingMode(true);
            txtFullName.Focus();
        }

        // XÓA (Async)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMemberID.Text))
            {
                MessageBox.Show("Vui lòng chọn hội viên cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa hội viên này và toàn bộ lịch sử giao dịch?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // Gọi BLL xóa Async
                    await _memberBLL.DeleteAsync(txtMemberID.Text);

                    await LoadDataToGridAsync();
                    ClearInput();
                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa: " + ex.Message);
                }
            }
        }

        // LƯU (Async)
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFullName.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên và SĐT!");
                return;
            }

            try
            {
                // Tạo đối tượng Member (Khớp Entity)
                Member mem = new Member
                {
                    MemberID = txtMemberID.Text,
                    FullName = txtFullName.Text,
                    Phone = txtPhone.Text,
                    Gender = radMale.Checked ? "Nam" : "Nữ",
                    Package = cboPackage.SelectedValue?.ToString() ?? "", // Lấy giá trị từ Combo
                    StartDate = dtpStartDate.Value,
                    EndDate = dtpEndDate.Value,
                    Note = txtNote.Text, // Lưu ý: Entity dùng Note (số ít)
                    IsActive = true
                };

                if (_isAdding)
                {
                    await _memberBLL.AddAsync(mem);
                    MessageBox.Show("Thêm mới thành công!");
                }
                else
                {
                    await _memberBLL.UpdateAsync(mem);
                    MessageBox.Show("Cập nhật thành công!");
                }

                SetEditingMode(false);
                await LoadDataToGridAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
            }
        }

        // HỦY
        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetEditingMode(false);
            ClearInput();
        }

        // --- 5. SỰ KIỆN CLICK BẢNG ---
        private void dgvMember_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Lấy dòng hiện tại
            DataGridViewRow row = dgvMember.Rows[e.RowIndex];

            // Map dữ liệu từ bảng ngược lại TextBox
            txtMemberID.Text = row.Cells["MemberID"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";

            string gender = row.Cells["Gender"].Value?.ToString() ?? "";
            if (gender == "Nam") radMale.Checked = true;
            else radFemale.Checked = true;

            // Chọn đúng gói trong ComboBox
            string packageName = row.Cells["Package"].Value?.ToString();
            cboPackage.SelectedValue = packageName;

            if (row.Cells["StartDate"].Value != null && row.Cells["StartDate"].Value != DBNull.Value)
                dtpStartDate.Value = Convert.ToDateTime(row.Cells["StartDate"].Value);

            if (row.Cells["EndDate"].Value != null && row.Cells["EndDate"].Value != DBNull.Value)
                dtpEndDate.Value = Convert.ToDateTime(row.Cells["EndDate"].Value);

            txtNote.Text = row.Cells["Note"].Value?.ToString() ?? "";
        }

        // --- 6. TÌM KIẾM ---
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            // Gọi BLL tìm kiếm
            var result = _memberBLL.Search(keyword);

            dgvMember.DataSource = null;
            dgvMember.DataSource = result;

            HighlightExpiringMembers();
        }

        // --- CÁC SỰ KIỆN RỖNG ĐỂ TRÁNH LỖI DESIGNER ---
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void panelMember_Paint(object sender, PaintEventArgs e) { }
        private void labelMember_Click(object sender, EventArgs e) { }
        private void grpThongTin_Enter(object sender, EventArgs e) { }
        private void lblMemberID_Click(object sender, EventArgs e) { }
        private void lblFullName_Click(object sender, EventArgs e) { }
        private void lblPhone_Click(object sender, EventArgs e) { }
        private void lblSex_Click(object sender, EventArgs e) { }
        private void lblPackage_Click(object sender, EventArgs e) { }
        private void lblStartDate_Click(object sender, EventArgs e) { }
        private void lblEndDate_Click(object sender, EventArgs e) { }
        private void lblNote_Click(object sender, EventArgs e) { }
        private void txtMemberID_TextChanged(object sender, EventArgs e) { }
        private void txtFullName_TextChanged(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }
        private void radMale_CheckedChanged(object sender, EventArgs e) { }
        private void radFemale_CheckedChanged(object sender, EventArgs e) { }
        private void cboPackage_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpStartDate_ValueChanged(object sender, EventArgs e) { }
        private void dtpEndDate_ValueChanged(object sender, EventArgs e) { }
        private void txtNote_TextChanged(object sender, EventArgs e) { }
        private void grpDanhSach_Enter(object sender, EventArgs e) { }
        private void dgvMember_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvMember_CellClick(sender, e);
        }
    }
}