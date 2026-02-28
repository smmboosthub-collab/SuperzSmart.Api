namespace SuperzSmart.Api.Dtos
{
    public class CreatePurchaseDto
    {
        public int SupplierId { get; set; }
        public string? InvoiceNo { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public int CreatedBy { get; set; } = 1; // for now (later from logged-in user)
        public string? Notes { get; set; }

        public List<CreatePurchaseItemDto> Items { get; set; } = new();
    }

    public class CreatePurchaseItemDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }
}
