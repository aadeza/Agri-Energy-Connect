using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROG7311_PART2.Models
{
    public class Farmer
    {
        [Key]
        public int FarmerID { get; set; } // EF will auto-assign

        [Required]
        [ForeignKey("User")]
        public int UserID { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [StringLength(15)]
        public string? ContactNumber { get; set; }

        public User? User { get; set; }


        public ICollection<Product> Products { get; set; } = new List<Product>(); // 🔥 Fix: Add Products property
    }
}