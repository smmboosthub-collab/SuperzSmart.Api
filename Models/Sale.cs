namespace SuperzSmart.Api.Models
{
    public class Sale
    {
        public long SaleId { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        public int? CustomerId { get; set; } // optional for now

        public int CreatedBy { get; set; }
        public User? CreatedByUser { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }

        public ICollection<SaleItem>? Items { get; set; }
    }
}
