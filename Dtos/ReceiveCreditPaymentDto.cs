namespace SuperzSmart.Api.Dtos
{
    public class ReceiveCreditPaymentDto
    {
        public int CustomerId { get; set; }
        public DateTime PayDate { get; set; } = DateTime.UtcNow;
        public decimal Amount { get; set; }
        public string? Notes { get; set; }
    }
}