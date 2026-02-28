namespace SuperzSmart.Api.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? CNIC { get; set; }
        public string? Address { get; set; }
        public string SalaryType { get; set; } = "Monthly";  // Monthly / Daily

        public decimal SalaryMonthly { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        public ICollection<Attendance>? Attendance { get; set; }
    }
}
