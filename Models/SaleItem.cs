namespace SuperzSmart.Api.Models
{
    public class SaleItem
    {
        public long SaleItemId { get; set; }

        public long SaleId { get; set; }
        public Sale? Sale { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
