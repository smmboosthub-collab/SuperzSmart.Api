namespace SuperzSmart.Api.Dtos
{
    public class CreateSaleDto
    {
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        public int CreatedBy { get; set; } = 1;

        public decimal Discount { get; set; } = 0;

        // ✅ If CustomerId is provided, it becomes a CREDIT sale
        public int? CustomerId { get; set; } = null;

        public List<CreateSaleItemDto> Items { get; set; } = new();
    }

    public class CreateSaleItemDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
