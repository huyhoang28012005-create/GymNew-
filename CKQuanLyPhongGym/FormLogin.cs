using System;
using System.Windows.Forms;
using Gym.BLL;      // Gọi BLL
using Gym.Entities; // Gọi Entities để dùng UserAccount

namespace CKQuanLyPhongGym
{
    public partial class frmLogin : Form
    {
        // Khởi tạo BLL trực tiếp vì đây là Form khởi động (Entry Point)
        private readonly UserBLL _bll = new UserBLL();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblError.Visible = false;
            txtPassword.UseSystemPasswordChar = true;
        }

        // --- XỬ LÝ ĐĂNG NHẬP ---
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 1. Validate đầu vào
            if (string.IsNullOrEmpty(username))
            {
                HienThiLoi("Vui lòng nhập tên đăng nhập!");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                HienThiLoi("Vui lòng nhập mật khẩu!");
                txtPassword.Focus();
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                // 2. GỌI BLL KIỂM TRA
                bool isLoginSuccess = _bll.Login(username, password);

                if (isLoginSuccess)
                {
                    lblError.Visible = false;

                    // 1. GỌI BLL LẤY USER THẬT (ĐỂ LẤY ĐÚNG ROLE TỪ DB)
                    UserAccount realUser = _bll.GetUserByUsername(username);

                    if (realUser != null)
                    {
                        // Lưu thông tin user thật vào Session
                        Session.CurrentUser = realUser;
                    }
                    else
                    {
                        // Trường hợp login thành công nhưng không lấy được info (rất hiếm)
                        MessageBox.Show("Lỗi: Không tìm thấy thông tin phân quyền!");
                        return;
                    }

                    // 2. MỞ FORM MAIN (Code cũ của bạn)
                    formMain fMain = new formMain(Program.ServiceProvider);
                    this.Hide();
                    fMain.ShowDialog();

                    // 3. XỬ LÝ KHI ĐĂNG XUẤT
                    this.Show();
                    txtPassword.Text = "";
                    txtUsername.Focus();
                    Session.CurrentUser = null; // Xóa Session
                }
            }
            catch (Exception ex)
            {
                HienThiLoi("Lỗi hệ thống: " + ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void HienThiLoi(string thongBao)
        {
            lblError.Text = thongBao;
            lblError.Visible = true;
            lblError.ForeColor = System.Drawing.Color.Red;
        }

        // --- CÁC SỰ KIỆN PHỤ ---
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.Visible)
            {
                if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void checkBoxPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !checkBoxPass.Checked;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            if (lblError.Visible) lblError.Visible = false;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (lblError.Visible) lblError.Visible = false;
        }

        // Chuyển Form
        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở Form Register (Đảm bảo bạn đã có Form này)
            frmRegister frmReg = new frmRegister();
            this.Hide();
            frmReg.ShowDialog();
            this.Show();
        }

        private void lnkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở Form Quên mật khẩu (Đảm bảo bạn đã có Form này)
            FormForgotPassword frmForgot = new FormForgotPassword();
            this.Hide();
            frmForgot.ShowDialog();
            this.Show();
        }

        // Xóa các event rỗng nếu có
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblSlogan_Click(object sender, EventArgs e) { }
        private void lblWelcome_Click(object sender, EventArgs e) { }
        private void pictureBoxLogo_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void lblError_Click(object sender, EventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
    }
}