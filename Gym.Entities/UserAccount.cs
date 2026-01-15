using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    [Table("UserAccount")]
    public class UserAccount
    {
        [Key]
        [StringLength(50)]
        public string UserName { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; } // Nên lưu mã hóa MD5/BCrypt

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string Role { get; set; } // "Admin", "Staff", "Manager"
    }
}