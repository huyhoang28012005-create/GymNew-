using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    [Table("GymPackage")]
    public class GymPackage
    {
        [Key]
        [StringLength(20)]
        public string PackageID { get; set; } // Mã: GT + ngày giờ

        [Required]
        [StringLength(100)]
        public string PackageName { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        public int Duration { get; set; } // Số ngày: 30, 90, 365...

        public string Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}