namespace SuperzSmart.Api.Models
{
    public class CustomerCreditTransaction
    {
        public long CreditTranId { get; set; }  // ✅ PRIMARY KEY

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public DateTime TranDate { get; set; } = DateTime.UtcNow;
        public string TranType { get; set; } = "SALE";

        public long? RefSaleId { get; set; }

        public decimal Debit { get; set; }
        public decimal Credit { get; set; }

        public string? Notes { get; set; }

        public int CreatedBy { get; set; }
        public User? CreatedByUser { get; set; }
    }
}
