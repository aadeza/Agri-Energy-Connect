using System.ComponentModel.DataAnnotations;

namespace PROG7311_PART2.Models
{
    public class RegisterViewModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // "Farmer" or "Employee"

        // Farmer-specific
        public string FullName { get; set; }
        public string Location { get; set; }
        public string ContactNumber { get; set; }

        // Employee-specific
        public string Department { get; set; }
    }
}

