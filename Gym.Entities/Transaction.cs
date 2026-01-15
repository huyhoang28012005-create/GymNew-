using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    [Table("Transaction")]
    public class Transaction
    {
        [Key]
        [StringLength(20)]
        public string TransactionID { get; set; } // Mã: HD + ngày giờ

        // Khóa ngoại trỏ tới Member
        [Required]
        [StringLength(20)]
        public string MemberID { get; set; }

        [ForeignKey("MemberID")]
        public virtual Member Member { get; set; }

        // Lưu Snapshot (Sao chép tên tại thời điểm mua) để báo cáo nhanh
        [StringLength(100)]
        public string MemberName { get; set; }

        [StringLength(100)]
        public string PackageName { get; set; }

        public DateTime RegisterDate { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal FinalPrice { get; set; } // Giá sau khi giảm

        [StringLength(50)]
        public string StaffName { get; set; } // Người lập đơn
    }
}