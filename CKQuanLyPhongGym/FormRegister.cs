using System;
using System.Drawing;
using System.Windows.Forms;
using Gym.BLL;     // Gọi BLL
using Gym.Entities; // Gọi Entity

namespace CKQuanLyPhongGym
{
    public partial class frmRegister : Form
    {
        private readonly UserBLL _bll = new UserBLL();

        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            lblMessage.Visible = false;
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim(); // Lấy lại Email
            string password = txtPassword.Text.Trim();
            string confirmPass = txtConfirmPassword.Text.Trim();

            // --- 1. VALIDATION (KIỂM TRA DỮ LIỆU) ---
            if (string.IsNullOrEmpty(username))
            {
                HienThiLoi("Vui lòng nhập tên tài khoản!");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                HienThiLoi("Vui lòng nhập Email!");
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                HienThiLoi("Vui lòng nhập mật khẩu!");
                txtPassword.Focus();
                return;
            }

            if (password != confirmPass)
            {
                HienThiLoi("Mật khẩu xác nhận không khớp!");
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                // --- 2. GỌI BLL KIỂM TRA TRÙNG LẶP ---
                if (_bll.CheckUsernameExists(username))
                {
                    HienThiLoi("Tên đăng nhập này đã có người sử dụng!");
                    txtUsername.SelectAll();
                    txtUsername.Focus();
                    return;
                }

                // --- 3. TẠO ĐỐI TƯỢNG USERACCOUNT (ENTITY) ---
                // Lưu ý: Dùng UserAccount cho đúng tên class trong Gym.Entities
                UserAccount newUser = new UserAccount();
                newUser.UserName = username;
                newUser.Password = password; // (Thực tế nên mã hóa MD5 ở đây hoặc trong BLL)
                newUser.Email = email;

                // Mặc định đăng ký mới sẽ là Nhân viên (Staff) hoặc Khách (Member)
                // Không được set là Admin để bảo mật
                newUser.Role = "Staff";

                // --- 4. GỌI BLL THÊM VÀO DB ---
                _bll.Add(newUser);

                MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập ngay.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Đóng form để về Login
            }
            catch (Exception ex)
            {
                HienThiLoi("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void HienThiLoi(string message)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = Color.Red;
        }

        // --- CÁC SỰ KIỆN GIAO DIỆN ---
        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            bool isShow = chkShowPass.Checked;
            txtPassword.UseSystemPasswordChar = !isShow;
            txtConfirmPassword.UseSystemPasswordChar = !isShow;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Tự động xóa thông báo lỗi khi người dùng nhập lại
        private void txtUsername_TextChanged(object sender, EventArgs e) { if (lblMessage.Visible) lblMessage.Visible = false; }
        private void txtEmail_TextChanged(object sender, EventArgs e) { if (lblMessage.Visible) lblMessage.Visible = false; }
        private void txtPassword_TextChanged(object sender, EventArgs e) { if (lblMessage.Visible) lblMessage.Visible = false; }
        private void txtConfirmPassword_TextChanged(object sender, EventArgs e) { if (lblMessage.Visible) lblMessage.Visible = false; }

        // Các event rỗng giữ nguyên để tránh lỗi Designer
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void lblEmail_Click(object sender, EventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void lblConfirm_Click(object sender, EventArgs e) { }
        private void lblMessage_Click(object sender, EventArgs e) { }
    }
}