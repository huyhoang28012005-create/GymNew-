using System;
using System.Drawing;
using System.Threading.Tasks; // Cần thiết cho Async
using System.Windows.Forms;
using Gym.BLL;      // Gọi BLL
using Gym.Entities; // Gọi Entity

namespace CKQuanLyPhongGym
{
    public partial class UserControlPackage : UserControl
    {
        // 1. KHAI BÁO BLL
        private GymPackageBLL _bll = new GymPackageBLL();

        private bool _isAdding = false;

        public UserControlPackage()
        {
            InitializeComponent();
        }

        // --- 3. SỰ KIỆN LOAD FORM ---
        private async void UserControlPackage_Load(object sender, EventArgs e)
        {
            // Tắt kiểm tra luồng để gán dữ liệu an toàn
            CheckForIllegalCrossThreadCalls = false;

            // Gọi hàm tải dữ liệu bất đồng bộ
            await LoadDataToGridAsync();

            SetEditingMode(false);
        }

        // --- 4. CÁC HÀM HỖ TRỢ ---

        // Nạp dữ liệu lên lưới (Async)
        private async Task LoadDataToGridAsync()
        {
            try
            {
                // GỌI BLL LẤY DANH SÁCH (ASYNC)
                var data = await _bll.GetAllAsync();

                dgvPackage.DataSource = null;
                dgvPackage.DataSource = data;

                // Cấu hình cột hiển thị (Khớp với Entity GymPackage.cs)
                if (dgvPackage.Columns.Count > 0)
                {
                    if (dgvPackage.Columns["PackageID"] != null)
                        dgvPackage.Columns["PackageID"].HeaderText = "Mã Gói";

                    if (dgvPackage.Columns["PackageName"] != null)
                        dgvPackage.Columns["PackageName"].HeaderText = "Tên Gói Tập";

                    if (dgvPackage.Columns["Price"] != null)
                    {
                        dgvPackage.Columns["Price"].HeaderText = "Giá tiền (VNĐ)";
                        dgvPackage.Columns["Price"].DefaultCellStyle.Format = "N0";
                        dgvPackage.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (dgvPackage.Columns["Duration"] != null)
                        dgvPackage.Columns["Duration"].HeaderText = "Thời hạn (Ngày)";

                    if (dgvPackage.Columns["Description"] != null)
                        dgvPackage.Columns["Description"].HeaderText = "Mô tả / Quyền lợi";

                    if (dgvPackage.Columns["IsActive"] != null)
                        dgvPackage.Columns["IsActive"].HeaderText = "Đang hoạt động";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Bật/Tắt chế độ nhập liệu
        private void SetEditingMode(bool enable)
        {
            txtPackageName.Enabled = enable;
            txtPrice.Enabled = enable;
            numDuration.Enabled = enable;
            txtDescription.Enabled = enable;
            chkActive.Enabled = enable;

            btnAdd.Enabled = !enable;
            btnEdit.Enabled = !enable;
            btnDelete.Enabled = !enable;

            btnSave.Visible = enable;
            btnCancel.Visible = enable;

            dgvPackage.Enabled = !enable;
        }

        // Xóa trắng form
        private void ClearInput()
        {
            txtPackageID.Text = "";
            txtPackageName.Text = "";
            txtPrice.Text = "0";
            numDuration.Value = 30; // Mặc định 30 ngày
            txtDescription.Text = "";
            chkActive.Checked = true;
        }

        // --- 5. CÁC NÚT CHỨC NĂNG (CRUD) ---

        // THÊM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            SetEditingMode(true);
            ClearInput();

            // Tự sinh mã: GT + ngày giờ
            txtPackageID.Text = "GT" + DateTime.Now.ToString("ddHHmm");
            txtPackageName.Focus();
        }

        // SỬA
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPackageID.Text))
            {
                MessageBox.Show("Vui lòng chọn gói tập cần sửa!", "Thông báo");
                return;
            }
            _isAdding = false;
            SetEditingMode(true);

            // Khóa mã gói khi sửa
            txtPackageID.Enabled = false;
            txtPackageName.Focus();
        }

        // Sự kiện click nút Sửa (nếu Designer sinh ra tên khác)
        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            btnEdit_Click(sender, e);
        }

        // XÓA (Async)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPackageID.Text))
            {
                MessageBox.Show("Vui lòng chọn gói tập cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa gói {txtPackageName.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // GỌI BLL XÓA (ASYNC)
                    await _bll.DeleteAsync(txtPackageID.Text);

                    await LoadDataToGridAsync();
                    ClearInput();
                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        // LƯU (Async)
        private async void btnSave_Click(object sender, EventArgs e)
        {
            // Validate
            if (string.IsNullOrEmpty(txtPackageName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên gói tập!", "Lỗi");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Giá tiền phải là số!", "Lỗi");
                return;
            }

            try
            {
                // Tạo đối tượng Entity
                GymPackage pkg = new GymPackage
                {
                    PackageID = txtPackageID.Text,
                    PackageName = txtPackageName.Text,
                    Price = price,
                    Duration = (int)numDuration.Value,
                    Description = txtDescription.Text,
                    IsActive = chkActive.Checked
                };

                if (_isAdding)
                {
                    await _bll.AddAsync(pkg);
                    MessageBox.Show("Thêm gói tập mới thành công!");
                }
                else
                {
                    await _bll.UpdateAsync(pkg);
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

        // --- 6. SỰ KIỆN CLICK VÀO BẢNG ---

        private void dgvPackage_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvPackage_CellClick(sender, e);
        }

        private void dgvPackage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPackage.Rows[e.RowIndex];

            txtPackageID.Text = row.Cells["PackageID"].Value?.ToString();
            txtPackageName.Text = row.Cells["PackageName"].Value?.ToString();

            if (row.Cells["Price"].Value != null)
            {
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                txtPrice.Text = price.ToString("0");
            }

            if (row.Cells["Duration"].Value != null)
                numDuration.Value = Convert.ToDecimal(row.Cells["Duration"].Value);

            txtDescription.Text = row.Cells["Description"].Value?.ToString();

            if (row.Cells["IsActive"].Value != null)
                chkActive.Checked = (bool)row.Cells["IsActive"].Value;
        }

        // --- 7. TÌM KIẾM ---
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            // GỌI BLL TÌM KIẾM
            var result = _bll.Search(keyword);

            dgvPackage.DataSource = null;
            dgvPackage.DataSource = result;
        }

        // --- CÁC SỰ KIỆN RỖNG (GIỮ NGUYÊN ĐỂ TRÁNH LỖI DESIGNER) ---
        private void label1_Click(object sender, EventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void panelPackage_Paint(object sender, PaintEventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void grpThongTin_Enter(object sender, EventArgs e) { }
        private void lblPackageID_Click(object sender, EventArgs e) { }
        private void txtPackageID_TextChanged(object sender, EventArgs e) { }
        private void lblPackageName_Click(object sender, EventArgs e) { }
        private void txtPackageName_TextChanged(object sender, EventArgs e) { }
        private void lblPrice_Click(object sender, EventArgs e) { }
        private void txtPrice_TextChanged(object sender, EventArgs e) { }
        private void lblDuration_Click(object sender, EventArgs e) { }
        private void numDuration_ValueChanged(object sender, EventArgs e) { }
        private void lblDescription_Click(object sender, EventArgs e) { }
        private void txtDescription_TextChanged(object sender, EventArgs e) { }
        private void lblActive_Click(object sender, EventArgs e) { }
        private void chkActive_CheckedChanged(object sender, EventArgs e) { }
        private void grpDanhSach_Enter(object sender, EventArgs e) { }
        private void labelgoitap_Click(object sender, EventArgs e) { }
    }
}