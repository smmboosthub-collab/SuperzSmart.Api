namespace SuperzSmart.Api.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? VehicleNo { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;

        public CustomerCreditAccount? CreditAccount { get; set; }
        public ICollection<CustomerCreditTransaction>? CreditTransactions { get; set; }
    }
}
