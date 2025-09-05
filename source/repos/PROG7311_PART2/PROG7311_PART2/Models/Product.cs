using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROG7311_PART2.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        public int FarmerID { get; set; } // Foreign key to Farmer

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Required]
        public DateTime ProductionDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("FarmerID")]
        public Farmer? Farmer { get; set; } // 🔥 Fix: Make Farmer nullable
    }
}