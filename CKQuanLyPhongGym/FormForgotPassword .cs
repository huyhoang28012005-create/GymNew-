using System;
using System.Drawing;
using System.Windows.Forms;
using Gym.BLL; // Gọi BLL

namespace CKQuanLyPhongGym
{
    public partial class FormForgotPassword : Form
    {
        private readonly UserBLL _bll = new UserBLL();

        // Giả lập OTP
        private string _serverOTP = "000000";
        private bool _isOtpVerified = false;

        public FormForgotPassword()
        {
            InitializeComponent();
        }

        private void FormForgotPassword_Load(object sender, EventArgs e)
        {
            ResetScreen();
        }

        private void ResetScreen()
        {
            _isOtpVerified = false;

            // Ẩn các phần chưa dùng tới
            if (panelOTP != null) panelOTP.Visible = false;
            if (pnlResetContainer != null) pnlResetContainer.Visible = false;

            txtNewPass.UseSystemPasswordChar = true;
            txtConfirmPass.UseSystemPasswordChar = true;

            txtEmail.Enabled = true;
            btnSendCode.Enabled = true;
        }

        // --- BƯỚC 1: GỬI MÃ OTP ---
        private void btnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập Email đã đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Kiểm tra Email có tồn tại trong DB không
                // (Hàm này đã có trong UserBLL)
                if (!_bll.CheckEmailExists(email))
                {
                    MessageBox.Show("Email này chưa được đăng ký trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Sinh mã OTP ngẫu nhiên (6 số)
                Random rand = new Random();
                _serverOTP = rand.Next(100000, 999999).ToString();

                // 3. Giả lập gửi Email (Thực tế sẽ dùng SMTP)
                MessageBox.Show($"[SYSTEM] Mã OTP gửi về {email} là: {_serverOTP}", "OTP Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Mở khóa giao diện nhập OTP
                txtEmail.Enabled = false; // Khóa ô email lại
                btnSendCode.Enabled = false;

                if (panelOTP != null) panelOTP.Visible = true;
                txtOTP.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        // --- BƯỚC 2: XÁC THỰC OTP ---
        private void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            string inputOTP = txtOTP.Text.Trim();

            if (inputOTP == _serverOTP)
            {
                _isOtpVerified = true;
                MessageBox.Show("Xác thực thành công! Mời nhập mật khẩu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (panelOTP != null) panelOTP.Enabled = false; // Khóa phần OTP
                if (pnlResetContainer != null) pnlResetContainer.Visible = true; // Hiện phần đổi pass

                txtNewPass.Focus();
            }
            else
            {
                MessageBox.Show("Mã OTP không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- BƯỚC 3: ĐỔI MẬT KHẨU ---
        private void btnConfirmReset_Click(object sender, EventArgs e)
        {
            if (!_isOtpVerified) return;

            string newPass = txtNewPass.Text.Trim();
            string confirm = txtConfirmPass.Text.Trim();

            if (string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!");
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            try
            {
                string email = txtEmail.Text.Trim();

                // Gọi BLL cập nhật mật khẩu mới dựa trên Email
                bool result = _bll.UpdatePassword(email, newPass);

                if (result)
                {
                    MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.", "Thông báo");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Không tìm thấy tài khoản.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPass.Checked;
            txtNewPass.UseSystemPasswordChar = !show;
            txtConfirmPass.UseSystemPasswordChar = !show;
        }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

       
        // --- BỔ SUNG CÁC SỰ KIỆN RỖNG ĐỂ KHỚP VỚI FILE DESIGNER ---
        // (Copy đoạn này vào cuối class FormForgotPassword)

        private void label1_Click(object sender, EventArgs e) { }
        private void lblEmail_Click(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void pnlResetContainer_Paint(object sender, PaintEventArgs e) { }
        private void txtConfirmPass_TextChanged(object sender, EventArgs e) { }
        private void txtNewPass_TextChanged(object sender, EventArgs e) { }
        private void lblConfirmPass_Click(object sender, EventArgs e) { }
        private void lblNewPass_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { } // Đây là sự kiện của lblOTP
        private void txtOTP_TextChanged(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { } // Đây là sự kiện của panelOTP
    }
}