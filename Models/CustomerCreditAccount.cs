namespace SuperzSmart.Api.Models
{
    public class CustomerCreditAccount
    {
        public int CustomerId { get; set; }   // PK + FK
        public Customer? Customer { get; set; }

        public decimal CreditLimit { get; set; } = 0;
        public decimal OpeningBalance { get; set; } = 0;
    }
}
