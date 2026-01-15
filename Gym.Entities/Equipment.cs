using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    [Table("Equipment")]
    public class Equipment
    {
        [Key]
        [StringLength(20)]
        public string EquipID { get; set; } // Mã: TB + mmss

        [Required]
        [StringLength(100)]
        public string EquipName { get; set; }

        [StringLength(50)]
        public string Type { get; set; } // Cardio, Cơ bắp...

        [StringLength(50)]
        public string Brand { get; set; }

        public DateTime ImportDate { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        [StringLength(50)]
        public string Status { get; set; } // Tốt, Hỏng, Bảo trì...

        public string Note { get; set; }
    }
}