using Gym.DAL;
using Gym.Entities;
using System.Linq;

namespace Gym.BLL
{
    public class UserBLL : BaseBLL
    {
        public bool Login(string username, string password)
        {
            // Lưu ý: Thực tế nên mã hóa password trước khi so sánh
            var user = _context.Users.FirstOrDefault(u => u.UserName == username && u.Password == password);
            return user != null;
        }
        public UserAccount GetUserByUsername(string username)
        {
            using (var db = new GymDbContext())
            {
                // Lấy user đầu tiên tìm thấy khớp tên đăng nhập
                return db.UserAccounts.FirstOrDefault(u => u.UserName == username);
            }
        }
        public bool CheckUsernameExists(string username)
        {
            return _context.Users.Any(u => u.UserName == username);
        }

        public void Add(UserAccount user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        // Dùng cho Quên mật khẩu
        public bool CheckEmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }

        public bool UpdatePassword(string email, string newPass)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                user.Password = newPass; // Nhớ mã hóa
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}