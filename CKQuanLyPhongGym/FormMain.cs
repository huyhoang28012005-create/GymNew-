using Gym.Entities;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace CKQuanLyPhongGym
{
    public partial class formMain : Form
    {
        private readonly IServiceProvider _serviceProvider;

        // Constructor Injection
        public formMain(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void formMain_Load(object sender, EventArgs e)
        {
            // 1. Cài đặt đồng hồ
            lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            timerClock.Start();

            // 2. Lấy thông tin User từ Session
            var currentUser = Session.CurrentUser;

            if (currentUser != null)
            {
                // Hiển thị xin chào
                lblUser.Text = $"Xin chào: {currentUser.UserName} | Quyền: {currentUser.Role}";

                // --- GỌI HÀM PHÂN QUYỀN ĐÃ SỬA ---
                PhanQuyenChucNang(currentUser);
            }
            else
            {
                lblUser.Text = "Chưa đăng nhập";
                // Nếu chưa đăng nhập, ẩn hết nút quan trọng
                btnStaff.Visible = false;
                btnEquipment.Visible = false;
                btnPackage.Visible = false;
                btnRevenue.Visible = false;
            }

            // Mặc định mở trang chủ
            btnMenu_Click(sender, e);
        }

        // ==========================================================
        // KHU VỰC PHÂN QUYỀN (ĐÃ CHỈNH SỬA LOGIC CHUẨN)
        // ==========================================================
        private void PhanQuyenChucNang(UserAccount user)
        {
            // 1. Reset: Mặc định cho hiện tất cả
            btnStaff.Visible = true;
            btnEquipment.Visible = true;
            btnPackage.Visible = true;
            btnRevenue.Visible = true;

            if (user == null || string.IsNullOrEmpty(user.Role)) return;

            // 2. Chuẩn hóa chuỗi: Cắt khoảng trắng + Chuyển chữ thường
            string role = user.Role.Trim().ToLower();

            // 3. Logic: Nếu KHÔNG PHẢI là admin thì sẽ bị ẩn nút
            if (role != "admin" && role != "quản trị viên")
            {
                // Kiểm tra các từ khóa thuộc nhóm nhân viên
                bool isStaff = role.Contains("nhân viên") ||
                               role.Contains("lễ tân") ||
                               role.Contains("staff") ||
                               role.Contains("pt");

                if (isStaff)
                {
                    // Ẩn các chức năng quản lý cấp cao
                    btnStaff.Visible = false;       // Quản lý nhân sự
                    btnEquipment.Visible = false;   // Quản lý thiết bị
                    btnPackage.Visible = false;     // Quản lý gói tập
                    // btnRevenue.Visible = false;     // Báo cáo thống kê
                }
            }
        }
        // ==========================================================


        // Hàm mở UserControl (Giữ nguyên)
        private void OpenControl<T>() where T : UserControl
        {
            try
            {
                var uc = _serviceProvider.GetRequiredService<T>();
                uc.Dock = DockStyle.Fill;
                pnlBody.Controls.Clear();
                pnlBody.Controls.Add(uc);
                uc.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở màn hình: {ex.Message}");
            }
        }

        // --- CÁC SỰ KIỆN CLICK MENU ---
        private void btnMenu_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "TRANG CHỦ";
            OpenControl<UserControlHome>();
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "QUẢN LÝ HỘI VIÊN";
            OpenControl<UserControlMember>();
        }

        private void btnPackage_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "QUẢN LÝ GÓI TẬP";
            OpenControl<UserControlPackage>();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "ĐĂNG KÝ GÓI TẬP";
            OpenControl<UserControlRegisterpackage>();
        }

        private void btnEquipment_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "QUẢN LÝ THIẾT BỊ";
            OpenControl<UserControlEquipment>();
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "QUẢN LÝ LỊCH TẬP";
            OpenControl<UserControlSchedule>();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "QUẢN LÝ NHÂN SỰ";
            OpenControl<UserControlStaff>();
        }

        private void btnRevenue_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "BÁO CÁO THỐNG KÊ";
            OpenControl<UserControlStatistic>();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Session.CurrentUser = null;
                this.Close();
            }
        }

        // Nút phụ (Design cũ)
        private void button1_Click(object sender, EventArgs e) => btnRegister_Click(sender, e);
        private void button4_Click(object sender, EventArgs e) => btnStaff_Click(sender, e);

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // Các sự kiện rỗng
        private void pnlLogo_Paint(object sender, PaintEventArgs e) { }
        private void pictureBoxLogo_Click(object sender, EventArgs e) { }
        private void lblLogo_Click(object sender, EventArgs e) { }
        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblUser_Click(object sender, EventArgs e) { }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void pnlBody_Paint(object sender, PaintEventArgs e) { }
        private void lblTime_Click(object sender, EventArgs e) { }
    }
}