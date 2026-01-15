using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    [Table("Schedule")]
    public class Schedule
    {
        [Key]
        [StringLength(20)]
        public string ScheduleID { get; set; } // Mã: SCH + HHmmss

        // Để đơn giản khớp với code UI hiện tại của bạn (lưu tên thay vì ID)
        // Nếu muốn nâng cao hơn, bạn có thể đổi sang MemberID và StaffID
        [StringLength(100)]
        public string MemberName { get; set; }

        [StringLength(100)]
        public string PTName { get; set; }

        public DateTime TrainingDate { get; set; }

        [StringLength(50)]
        public string Shift { get; set; } // Ca tập

        public string Content { get; set; } // Bài tập

        [StringLength(50)]
        public string Status { get; set; } // Chưa tập, Hoàn thành
    }
}