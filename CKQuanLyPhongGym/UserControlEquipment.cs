using System;
using System.Drawing;
using System.Threading.Tasks; // Cần dòng này để dùng Async
using System.Windows.Forms;
using Gym.BLL;      // Gọi BLL
using Gym.Entities; // Gọi Entity

namespace CKQuanLyPhongGym
{
    public partial class UserControlEquipment : UserControl
    {
        // 1. KHAI BÁO BLL
        private EquipmentBLL _bll = new EquipmentBLL();

        private bool _isAdding = false;

        public UserControlEquipment()
        {
            InitializeComponent();
        }

        // --- 3. SỰ KIỆN LOAD FORM ---
        private async void UserControlEquipment_Load(object sender, EventArgs e)
        {
            // Tắt kiểm tra luồng để gán dữ liệu an toàn (dự phòng)
            CheckForIllegalCrossThreadCalls = false;

            // Nạp dữ liệu cho ComboBox Loại và Tình trạng nếu chưa có
            if (cboType.Items.Count == 0)
            {
                cboType.Items.AddRange(new string[] { "Cardio", "Cơ bắp", "Tạ rời", "Phụ kiện", "Khác" });
                cboType.SelectedIndex = 0;
            }

            if (cboStatus.Items.Count == 0)
            {
                cboStatus.Items.AddRange(new string[] { "Tốt", "Bảo trì", "Hỏng", "Thanh lý" });
                cboStatus.SelectedIndex = 0;
            }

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

                dgvEquipment.DataSource = null;
                dgvEquipment.DataSource = data;

                // Cấu hình cột hiển thị
                if (dgvEquipment.Columns.Count > 0)
                {
                    // Ẩn các cột không cần thiết nếu muốn (ví dụ Brand) hoặc định dạng lại
                    if (dgvEquipment.Columns["EquipID"] != null)
                        dgvEquipment.Columns["EquipID"].HeaderText = "Mã TB";

                    if (dgvEquipment.Columns["EquipName"] != null)
                        dgvEquipment.Columns["EquipName"].HeaderText = "Tên Thiết bị";

                    if (dgvEquipment.Columns["Type"] != null)
                        dgvEquipment.Columns["Type"].HeaderText = "Loại";

                    if (dgvEquipment.Columns["Brand"] != null)
                        dgvEquipment.Columns["Brand"].HeaderText = "Hãng SX";

                    if (dgvEquipment.Columns["ImportDate"] != null)
                        dgvEquipment.Columns["ImportDate"].HeaderText = "Ngày nhập";

                    if (dgvEquipment.Columns["Quantity"] != null)
                        dgvEquipment.Columns["Quantity"].HeaderText = "SL";

                    // Định dạng tiền tệ
                    if (dgvEquipment.Columns["Price"] != null)
                    {
                        dgvEquipment.Columns["Price"].HeaderText = "Đơn giá (VNĐ)";
                        dgvEquipment.Columns["Price"].DefaultCellStyle.Format = "N0";
                        dgvEquipment.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (dgvEquipment.Columns["Status"] != null)
                        dgvEquipment.Columns["Status"].HeaderText = "Tình trạng";

                    if (dgvEquipment.Columns["Note"] != null)
                        dgvEquipment.Columns["Note"].HeaderText = "Ghi chú";
                }

                // Tô màu các dòng có vấn đề (Hỏng/Bảo trì)
                HighlightStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Hàm tô màu dòng dựa theo tình trạng
        private void HighlightStatus()
        {
            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                var statusObj = row.Cells["Status"].Value;
                string status = statusObj != null ? statusObj.ToString() : "";

                if (status == "Hỏng")
                {
                    row.DefaultCellStyle.BackColor = Color.LightPink;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else if (status == "Bảo trì")
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }

        // Bật/Tắt chế độ nhập liệu
        private void SetEditingMode(bool enable)
        {
            txtEquipmentName.Enabled = enable;
            cboType.Enabled = enable;
            txtBrand.Enabled = enable;
            dtpImportDate.Enabled = enable;
            numQuantity.Enabled = enable;
            txtPrice.Enabled = enable;
            cboStatus.Enabled = enable;
            txtNote.Enabled = enable;

            btnAdd.Enabled = !enable;
            btnEdit.Enabled = !enable;
            btnDelete.Enabled = !enable;

            btnSave.Visible = enable;
            btnCancel.Visible = enable;

            dgvEquipment.Enabled = !enable;
        }

        // Xóa trắng form
        private void ClearInput()
        {
            txtEquipmentID.Text = "";
            txtEquipmentName.Text = "";
            cboType.SelectedIndex = 0;
            txtBrand.Text = "";
            dtpImportDate.Value = DateTime.Now;
            numQuantity.Value = 1;
            txtPrice.Text = "0";
            cboStatus.SelectedIndex = 0;
            txtNote.Text = "";
        }

        // --- 5. CÁC NÚT CHỨC NĂNG (CRUD) ---

        // THÊM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            SetEditingMode(true);
            ClearInput();

            // Tự sinh mã: TB + Phút Giây (để tránh trùng lặp đơn giản)
            txtEquipmentID.Text = "TB" + DateTime.Now.ToString("mmss");
            txtEquipmentName.Focus();
        }

        // SỬA
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEquipmentID.Text))
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần sửa!", "Thông báo");
                return;
            }
            _isAdding = false;
            SetEditingMode(true);
            txtEquipmentName.Focus();
        }

        // XÓA (Async)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEquipmentID.Text))
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa {txtEquipmentName.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // GỌI BLL XÓA (ASYNC)
                    await _bll.DeleteAsync(txtEquipmentID.Text);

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
            if (string.IsNullOrEmpty(txtEquipmentName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thiết bị!", "Lỗi");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Đơn giá phải là số!", "Lỗi");
                return;
            }

            try
            {
                // Tạo đối tượng Entity
                Equipment item = new Equipment
                {
                    EquipID = txtEquipmentID.Text,
                    EquipName = txtEquipmentName.Text,
                    Type = cboType.Text,
                    Brand = txtBrand.Text,
                    ImportDate = dtpImportDate.Value,
                    Quantity = (int)numQuantity.Value,
                    Price = price,
                    Status = cboStatus.Text,
                    Note = txtNote.Text
                };

                if (_isAdding)
                {
                    // GỌI BLL THÊM MỚI (ASYNC)
                    await _bll.AddAsync(item);
                    MessageBox.Show("Thêm thiết bị mới thành công!");
                }
                else
                {
                    // GỌI BLL CẬP NHẬT (ASYNC)
                    await _bll.UpdateAsync(item);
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

        private void dgvEquipment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvEquipment_CellClick(sender, e);
        }

        private void dgvEquipment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvEquipment.Rows[e.RowIndex];

            txtEquipmentID.Text = row.Cells["EquipID"].Value?.ToString();
            txtEquipmentName.Text = row.Cells["EquipName"].Value?.ToString();
            cboType.Text = row.Cells["Type"].Value?.ToString();
            txtBrand.Text = row.Cells["Brand"].Value?.ToString();

            if (row.Cells["ImportDate"].Value != null)
                dtpImportDate.Value = Convert.ToDateTime(row.Cells["ImportDate"].Value);

            if (row.Cells["Quantity"].Value != null)
                numQuantity.Value = Convert.ToDecimal(row.Cells["Quantity"].Value);

            if (row.Cells["Price"].Value != null)
            {
                decimal p = Convert.ToDecimal(row.Cells["Price"].Value);
                txtPrice.Text = p.ToString("0");
            }

            cboStatus.Text = row.Cells["Status"].Value?.ToString();
            txtNote.Text = row.Cells["Note"].Value?.ToString();
        }

        // --- 7. TÌM KIẾM ---
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            // GỌI BLL TÌM KIẾM (Search hiện tại là đồng bộ trong BLL của bạn, không sao cả)
            var result = _bll.Search(keyword);

            dgvEquipment.DataSource = null;
            dgvEquipment.DataSource = result;

            // Tô màu lại sau khi tìm kiếm
            HighlightStatus();
        }

        // --- CÁC SỰ KIỆN RỖNG (GIỮ NGUYÊN ĐỂ TRÁNH LỖI DESIGNER) ---
        private void lblEquipment_Click(object sender, EventArgs e) { }
        private void grpThongTin_Enter(object sender, EventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void lblEquipmentID_Click(object sender, EventArgs e) { }
        private void txtEquipmentID_TextChanged(object sender, EventArgs e) { }
        private void lblEquipmentName_Click(object sender, EventArgs e) { }
        private void txtEquipmentName_TextChanged(object sender, EventArgs e) { }
        private void lblType_Click(object sender, EventArgs e) { }
        private void cboType_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblBrand_Click(object sender, EventArgs e) { }
        private void txtBrand_TextChanged(object sender, EventArgs e) { }
        private void lblImportDate_Click(object sender, EventArgs e) { }
        private void dtpImportDate_ValueChanged(object sender, EventArgs e) { }
        private void lblQuantity_Click(object sender, EventArgs e) { }
        private void numQuantity_ValueChanged(object sender, EventArgs e) { }
        private void lblPrice_Click(object sender, EventArgs e) { }
        private void txtPrice_TextChanged(object sender, EventArgs e) { }
        private void lblStatus_Click(object sender, EventArgs e) { }
        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblNote_Click(object sender, EventArgs e) { }
        private void txtNote_TextChanged(object sender, EventArgs e) { }
        private void grpDanhSach_Enter(object sender, EventArgs e) { }
        private void panelEquipment_Paint(object sender, PaintEventArgs e) { }
    }
}