using Gym.Entities;

namespace CKQuanLyPhongGym
{
    public static class Session
    {
        // Lưu thông tin người dùng hiện tại sau khi đăng nhập thành công
        public static UserAccount CurrentUser { get; set; }
    }
}