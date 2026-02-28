namespace SuperzSmart.Api.Models
{
    public class Expense
    {
        public long ExpenseId { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;

        public int AccountId { get; set; }
        public ChartOfAccount? Account { get; set; }

        public decimal Amount { get; set; }

        public string? Description { get; set; }

        public int CreatedBy { get; set; }
        public User? CreatedByUser { get; set; }
    }
}
