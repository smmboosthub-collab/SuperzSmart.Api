namespace SuperzSmart.Api.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public string? InvoiceNo { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

        public int CreatedBy { get; set; }
        public User? CreatedByUser { get; set; }

        public string? Notes { get; set; }

        public ICollection<PurchaseItem>? Items { get; set; }
    }
}
