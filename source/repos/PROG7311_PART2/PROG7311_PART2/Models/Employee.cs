namespace PROG7311_PART2.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        public int UserID { get; set; }

        public string FullName { get; set; }

        public string? Department { get; set; }

        public User User { get; set; }
    }

}
