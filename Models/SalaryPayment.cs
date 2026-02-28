namespace SuperzSmart.Api.Models
{
    public class SalaryPayment
    {
        public long SalaryPaymentId { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime PayDate { get; set; } = DateTime.UtcNow;

        public decimal Amount { get; set; }

        public string? Notes { get; set; }

        public int PaidBy { get; set; }
        public User? PaidByUser { get; set; }
    }
}
