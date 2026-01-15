using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    [Table("Staff")]
    public class Staff
    {
        [Key]
        [StringLength(20)]
        public string StaffID { get; set; } // Mã: NV + ngày giờ

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(50)]
        public string Role { get; set; } // Quản lý, PT, Lễ tân...

        [StringLength(10)]
        public string Gender { get; set; }

        [StringLength(15)]
        public string Phone { get; set; }

        public DateTime JoinDate { get; set; }

        [Column(TypeName = "decimal(18, 0)")] // Định dạng tiền tệ
        public decimal Salary { get; set; }

        [StringLength(50)]
        public string Shift { get; set; } // Ca làm việc
    }
}