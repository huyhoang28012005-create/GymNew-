using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks; // Quan trọng
using System.Windows.Forms;
using Gym.BLL;
using Gym.Entities;

namespace CKQuanLyPhongGym
{
    public partial class UserControlRegisterpackage : UserControl
    {
        private readonly MemberBLL _memberBLL = new MemberBLL();
        private readonly GymPackageBLL _packageBLL = new GymPackageBLL();
        private readonly TransactionBLL _transactionBLL = new TransactionBLL();

        private Member _selectedMember = null;
        private GymPackage _selectedPackage = null;

        public UserControlRegisterpackage()
        {
            InitializeComponent();
        }

        private async void UserControlRegisterpackage_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;

            cboPaymentMethod.Items.Clear();
            cboPaymentMethod.Items.AddRange(new string[] { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng", "Ví điện tử" });
            cboPaymentMethod.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Now;

            await LoadPackagesAsync();

            // 🔥 BỔ SUNG: Tải lịch sử giao dịch
            await LoadTransactionHistoryAsync();

            ResetScreen();
        }

        private async Task LoadPackagesAsync()
        {
            try
            {
                var packages = await _packageBLL.GetAllAsync();
                cboPackage.DataSource = packages;
                cboPackage.DisplayMember = "PackageName";
                cboPackage.ValueMember = "PackageID";
                cboPackage.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải gói tập: " + ex.Message);
            }
        }

        // 🔥 BỔ SUNG: Hàm tải lịch sử
        private async Task LoadTransactionHistoryAsync()
        {
            try
            {
                var transactions = await _transactionBLL.GetAllAsync();
                // Sắp xếp mới nhất lên đầu
                dgvRegister.DataSource = transactions.OrderByDescending(t => t.RegisterDate).ToList();

                // Ẩn cột ID nếu cần
                if (dgvRegister.Columns["MemberID"] != null) dgvRegister.Columns["MemberID"].Visible = false;
                if (dgvRegister.Columns["Member"] != null) dgvRegister.Columns["Member"].Visible = false;
            }
            catch { }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchMember.Text.Trim();
            if (string.IsNullOrEmpty(keyword)) return;

            var results = _memberBLL.Search(keyword);
            if (results != null && results.Count > 0)
            {
                _selectedMember = results[0];
                lblName.Text = _selectedMember.FullName.ToUpper();

                // Logic hiển thị gói hiện tại...
                lblCurrentPackage.Text = string.IsNullOrEmpty(_selectedMember.Package) ? "Chưa đăng ký" : _selectedMember.Package;

                // Tự động set ngày bắt đầu
                if (_selectedMember.EndDate > DateTime.Now)
                    dtpStartDate.Value = _selectedMember.EndDate;
                else
                    dtpStartDate.Value = DateTime.Now;

                CalculateEndDate();
            }
            else
            {
                MessageBox.Show("Không tìm thấy hội viên!");
                ResetScreen();
            }
        }

        private void cboPackage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPackage.SelectedItem is GymPackage pkg)
            {
                _selectedPackage = pkg;
                txtPrice.Text = pkg.Price.ToString("N0");
                txtDuration.Text = pkg.Duration + " ngày";
                txtDescription.Text = pkg.Description;
                CalculateEndDate();
                CalculateFinalPrice();
            }
        }

        private void CalculateEndDate()
        {
            if (_selectedPackage != null)
                dtpEndDate.Value = dtpStartDate.Value.AddDays(_selectedPackage.Duration);
        }

        private void CalculateFinalPrice()
        {
            if (_selectedPackage != null)
            {
                decimal price = _selectedPackage.Price;
                decimal discount = numDiscount.Value;
                decimal final = price * (100 - discount) / 100;
                lblFinalPrice.Text = final.ToString("N0") + " VNĐ";
            }
        }

        private void numDiscount_ValueChanged(object sender, EventArgs e) => CalculateFinalPrice();
        private void dtpStartDate_ValueChanged(object sender, EventArgs e) => CalculateEndDate();

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            if (_selectedMember == null || _selectedPackage == null)
            {
                MessageBox.Show("Vui lòng chọn Hội viên và Gói tập!");
                return;
            }

            try
            {
                decimal finalPrice = _selectedPackage.Price * (100 - numDiscount.Value) / 100;
                Transaction trans = new Transaction
                {
                    TransactionID = "HD" + DateTime.Now.ToString("ddHHmmss"),
                    MemberID = _selectedMember.MemberID,
                    MemberName = _selectedMember.FullName,
                    PackageName = _selectedPackage.PackageName,
                    RegisterDate = DateTime.Now,
                    FinalPrice = finalPrice,
                    StaffName = Session.CurrentUser?.UserName ?? "Admin"
                };

                bool success = _transactionBLL.RegisterPackage(trans, _selectedMember.MemberID, _selectedPackage.Duration);
                if (success)
                {
                    MessageBox.Show("Đăng ký thành công!");
                    ResetScreen();
                    // 🔥 BỔ SUNG: Load lại danh sách sau khi đăng ký
                    await LoadTransactionHistoryAsync();
                }
                else
                {
                    MessageBox.Show("Đăng ký thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e) => ResetScreen();

        private void ResetScreen()
        {
            _selectedMember = null;
            _selectedPackage = null;
            txtSearchMember.Text = "";
            lblName.Text = "---";
            lblCurrentPackage.Text = "---";
            cboPackage.SelectedIndex = -1;
            txtPrice.Text = "";
            txtDuration.Text = "";
            lblFinalPrice.Text = "0 VNĐ";
        }

        // Sự kiện rỗng giữ nguyên
        private void label1_Click(object sender, EventArgs e) { }
        private void grpMemberInfo_Enter(object sender, EventArgs e) { }
        private void txtSearchMember_TextChanged(object sender, EventArgs e) { }
        private void lblCurrentPackage_Click(object sender, EventArgs e) { }
        private void lblName_Click(object sender, EventArgs e) { }
        private void lblSearchMember_Click(object sender, EventArgs e) { }
        private void grpPackageInfo_Enter(object sender, EventArgs e) { }
        private void txtDescription_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void txtDuration_TextChanged(object sender, EventArgs e) { }
        private void lblDuration_Click(object sender, EventArgs e) { }
        private void txtPrice_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void grpPayment_Enter(object sender, EventArgs e) { }
        private void txtNote_TextChanged(object sender, EventArgs e) { }
        private void lblNote_Click(object sender, EventArgs e) { }
        private void cboPaymentMethod_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void lblFinalPrice_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void dtpEndDate_ValueChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void grpHistory_Enter(object sender, EventArgs e) { }
        private void dgvRegister_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}