using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks; // Cần thiết cho Async
using System.Windows.Forms;
using Gym.BLL;
using Gym.Entities;

namespace CKQuanLyPhongGym
{
    public partial class UserControlStaff : UserControl
    {
        private StaffBLL _bll = new StaffBLL();
        private bool _isAdding = false;

        public UserControlStaff()
        {
            InitializeComponent();
        }

        private async void UserControlStaff_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;

            if (cboRole.Items.Count == 0)
            {
                cboRole.Items.AddRange(new string[] { "Quản lý", "PT (HLV)", "Lao công", "Lễ tân" });
                cboRole.SelectedIndex = 0;
            }

            // Gọi hàm tải dữ liệu Async
            await LoadDataToGridAsync();
            SetEditingMode(false);
        }

        // --- CHUYỂN HÀM NÀY SANG ASYNC ---
        private async Task LoadDataToGridAsync()
        {
            try
            {
                // SỬA LỖI ĐƠ Ở ĐÂY: Dùng await GetAllAsync()
                var data = await _bll.GetAllAsync();

                dgvStaff.DataSource = null;
                dgvStaff.DataSource = data;

                if (dgvStaff.Columns.Count > 0)
                {
                    if (dgvStaff.Columns["StaffID"] != null) dgvStaff.Columns["StaffID"].HeaderText = "Mã NV";
                    if (dgvStaff.Columns["FullName"] != null) dgvStaff.Columns["FullName"].HeaderText = "Họ và Tên";
                    if (dgvStaff.Columns["Role"] != null) dgvStaff.Columns["Role"].HeaderText = "Chức vụ";
                    if (dgvStaff.Columns["Gender"] != null) dgvStaff.Columns["Gender"].HeaderText = "Giới tính";
                    if (dgvStaff.Columns["Phone"] != null) dgvStaff.Columns["Phone"].HeaderText = "SĐT";

                    if (dgvStaff.Columns["JoinDate"] != null)
                    {
                        dgvStaff.Columns["JoinDate"].HeaderText = "Ngày vào làm";
                        dgvStaff.Columns["JoinDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvStaff.Columns["Salary"] != null)
                    {
                        dgvStaff.Columns["Salary"].HeaderText = "Lương CB (VNĐ)";
                        dgvStaff.Columns["Salary"].DefaultCellStyle.Format = "N0";
                        dgvStaff.Columns["Salary"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dgvStaff.Columns["Shift"] != null) dgvStaff.Columns["Shift"].HeaderText = "Ca làm việc";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // --- CÁC HÀM CRUD CŨNG NÊN CHUYỂN SANG ASYNC ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            SetEditingMode(true);
            ClearInput();
            txtStaffID.Text = "NV" + DateTime.Now.ToString("HHmmss");
            txtStaffName.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStaffName.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên và Số điện thoại!", "Lỗi");
                return;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary))
            {
                MessageBox.Show("Lương phải là số!", "Lỗi");
                return;
            }

            try
            {
                Staff newStaff = new Staff
                {
                    StaffID = txtStaffID.Text,
                    FullName = txtStaffName.Text,
                    Role = cboRole.Text,
                    Gender = radMale.Checked ? "Nam" : "Nữ",
                    Phone = txtPhone.Text,
                    JoinDate = dtpJoinDate.Value,
                    Salary = salary,
                    Shift = txtShift.Text
                };

                if (_isAdding)
                {
                    await _bll.AddAsync(newStaff); // Sửa thành Async
                    MessageBox.Show("Thêm nhân viên mới thành công!");
                }
                else
                {
                    await _bll.UpdateAsync(newStaff); // Sửa thành Async
                    MessageBox.Show("Cập nhật thành công!");
                }

                SetEditingMode(false);
                await LoadDataToGridAsync(); // Reload
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStaffID.Text)) return;

            if (MessageBox.Show($"Bạn có chắc muốn xóa nhân viên {txtStaffName.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await _bll.DeleteAsync(txtStaffID.Text); // Sửa thành Async
                    await LoadDataToGridAsync();
                    ClearInput();
                    MessageBox.Show("Đã xóa nhân viên!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        // ... Các phần code khác (SetEditingMode, ClearInput, Events rỗng...) giữ nguyên
        private void SetEditingMode(bool enable)
        {
            txtStaffName.Enabled = enable; cboRole.Enabled = enable;
            radMale.Enabled = enable; radFemale.Enabled = enable;
            txtPhone.Enabled = enable; dtpJoinDate.Enabled = enable;
            txtSalary.Enabled = enable; txtShift.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
            btnSave.Visible = enable; btnCancel.Visible = enable; dgvStaff.Enabled = !enable;
        }
        private void ClearInput()
        {
            txtStaffID.Text = ""; txtStaffName.Text = ""; cboRole.SelectedIndex = 0;
            radMale.Checked = true; txtPhone.Text = ""; dtpJoinDate.Value = DateTime.Now;
            txtSalary.Text = "0"; txtShift.Text = "";
        }
        private void btnEdit_Click(object sender, EventArgs e) { if (string.IsNullOrEmpty(txtStaffID.Text)) return; _isAdding = false; SetEditingMode(true); txtStaffName.Focus(); }
        private void btnCancel_Click(object sender, EventArgs e) { SetEditingMode(false); ClearInput(); }
        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvStaff.Rows[e.RowIndex];
            txtStaffID.Text = row.Cells["StaffID"].Value?.ToString();
            txtStaffName.Text = row.Cells["FullName"].Value?.ToString();
            cboRole.Text = row.Cells["Role"].Value?.ToString();
            if (row.Cells["Gender"].Value?.ToString() == "Nam") radMale.Checked = true; else radFemale.Checked = true;
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            if (row.Cells["JoinDate"].Value != null) dtpJoinDate.Value = Convert.ToDateTime(row.Cells["JoinDate"].Value);
            if (row.Cells["Salary"].Value != null) txtSalary.Text = Convert.ToDecimal(row.Cells["Salary"].Value).ToString("0");
            txtShift.Text = row.Cells["Shift"].Value?.ToString();
        }
        private void btnSearch_Click(object sender, EventArgs e) { dgvStaff.DataSource = _bll.Search(txtSearch.Text); }
        // Các sự kiện rỗng giữ nguyên để tránh lỗi Designer...
        private void dgvStaff_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvStaff_CellClick(sender, e); }
        private void lblSalary_Click(object sender, EventArgs e) { }
        private void lblStaff_Click(object sender, EventArgs e) { }
        private void panelStaff_Paint(object sender, PaintEventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void grpThongTin_Enter(object sender, EventArgs e) { }
        private void lblStaffID_Click(object sender, EventArgs e) { }
        private void txtStaffID_TextChanged(object sender, EventArgs e) { }
        private void lblStaffName_Click(object sender, EventArgs e) { }
        private void txtStaffName_TextChanged(object sender, EventArgs e) { }
        private void lblRole_Click(object sender, EventArgs e) { }
        private void cboRole_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblSex_Click(object sender, EventArgs e) { }
        private void radMale_CheckedChanged(object sender, EventArgs e) { }
        private void radFemale_CheckedChanged(object sender, EventArgs e) { }
        private void lblPhone_Click(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }
        private void lblJoinDate_Click(object sender, EventArgs e) { }
        private void dtpJoinDate_ValueChanged(object sender, EventArgs e) { }
        private void txtSalary_TextChanged(object sender, EventArgs e) { }
        private void lblShift_Click(object sender, EventArgs e) { }
        private void txtShift_TextChanged(object sender, EventArgs e) { }
        private void grpDanhSach_Enter(object sender, EventArgs e) { }
    }
}