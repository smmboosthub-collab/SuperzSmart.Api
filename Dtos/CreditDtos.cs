namespace SuperzSmart.Api.Dtos
{
    public class SetCreditLimitDto
    {
        public int CustomerId { get; set; }
        public decimal CreditLimit { get; set; }
    }

    public class CreditPaymentDto
    {
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public int CreatedBy { get; set; } = 1;
        public DateTime TranDate { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
    }
}
