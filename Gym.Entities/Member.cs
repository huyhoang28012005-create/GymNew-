using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    [Table("Member")]
    public class Member
    {
        [Key]
        [StringLength(20)]
        public string MemberID { get; set; } // Mã sinh tự động: HV + ngày giờ

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(15)]
        public string Phone { get; set; }

        [StringLength(10)]
        public string Gender { get; set; } // "Nam" / "Nữ"

        // Lưu tên gói tập hiện tại để hiển thị nhanh
        [StringLength(100)]
        public string Package { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; } // Quan trọng: Dùng để check hết hạn

        public string Note { get; set; }

        public bool IsActive { get; set; } = true;
    }
}