using System.ComponentModel.DataAnnotations;

namespace PROG7311_PART2.Models
{

    public class User
    {
        [Key]
        public int UserID { get; set; } // EF will auto-assign

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        public string PasswordHash { get; set; } // 🔥 Fix: Ensure PasswordHash exists

        [Required]
        [StringLength(20)]
        public string Role { get; set; } // Example: "Farmer", "Employee"

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now; // 🔥 Fix: Automatically set timestamp

        // 🔥 Fix: Add navigation properties for Farmer and Employee profiles
        public Farmer? FarmerProfile { get; set; }
        public Employee? EmployeeProfile { get; set; }
    }

}
