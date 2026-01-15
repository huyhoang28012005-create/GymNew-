using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Gym.DAL;
using Gym.BLL; // Chỉ cần using này, không cần .Interfaces hay .Services
using System;
using System.Windows.Forms;
using CKQuanLyPhongGym;

namespace CKQuanLyPhongGym
{
    static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Khởi tạo bộ chứa dịch vụ
            var services = new ServiceCollection();

            // 2. Cấu hình Database
            string connectionString = "Server=.;Database=GymMasterDB;Trusted_Connection=True;TrustServerCertificate=True;";
            services.AddDbContext<GymDbContext>(options => options.UseSqlServer(connectionString));

            // 3. Đăng ký DAL (Data Access Layer)
            // Vì bạn không có IUnitOfWork hay IRepository riêng, ta bỏ qua phần này 
            // hoặc đăng ký GenericRepository nếu cần dùng trực tiếp (ít khi dùng trực tiếp ở UI)
            // services.AddScoped(typeof(GenericRepository<>)); // Tùy chọn

            // 4. Đăng ký BLL (Business Logic Layer) - SỬA LẠI PHẦN NÀY
            // Đăng ký trực tiếp các class BLL hiện có trong project Gym.BLL
            services.AddScoped<MemberBLL>();
            services.AddScoped<UserBLL>();
            services.AddScoped<StaffBLL>();
            services.AddScoped<GymPackageBLL>();
            services.AddScoped<EquipmentBLL>();
            services.AddScoped<ScheduleBLL>();
            services.AddScoped<TransactionBLL>();
            services.AddScoped<StatisticBLL>();

            // 5. Đăng ký UI - FORMS
            services.AddTransient<frmLogin>();
            services.AddTransient<formMain>();
            // services.AddTransient<frmRegister>(); // Bật lại nếu bạn đã tạo form này
            services.AddTransient<FormForgotPassword>();

            // 6. Đăng ký UI - USER CONTROLS
            services.AddTransient<UserControlHome>();
            services.AddTransient<UserControlMember>();
            services.AddTransient<UserControlPackage>();
            services.AddTransient<UserControlRegisterpackage>(); // Chữ 'p' thường khớp với ảnh Solution Explorer
            services.AddTransient<UserControlEquipment>();
            services.AddTransient<UserControlSchedule>();
            services.AddTransient<UserControlStaff>();
            services.AddTransient<UserControlStatistic>();

            // 7. Xây dựng Provider
            ServiceProvider = services.BuildServiceProvider();

            // 8. Chạy Form đầu tiên
            try
            {
                // Lấy frmLogin từ DI để nó tự động tiêm các dependency vào
                var loginForm = ServiceProvider.GetRequiredService<frmLogin>();
                Application.Run(loginForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi động: " + ex.Message);
            }
        }
    }
}