namespace SuperzSmart.Api.Dtos
{
    public class PaySalaryDto
    {
        public int EmployeeId { get; set; }
        public DateTime PayDate { get; set; } = DateTime.UtcNow;
        public decimal Amount { get; set; }
        public int PaidBy { get; set; } = 1;
        public string? Notes { get; set; }
    }
}
