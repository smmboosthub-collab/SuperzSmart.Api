namespace SuperzSmart.Api.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = "Fuel"; // Fuel / Lubricant / Other
        public string Unit { get; set; } = "Liter";    // Liter / Bottle
        public bool IsActive { get; set; } = true;

        public ICollection<PurchaseItem>? PurchaseItems { get; set; }
       // public ICollection<SaleItem>? SaleItems { get; set; } // we’ll create later
        public ICollection<StockLedger>? StockLedgers { get; set; }
    }
}
