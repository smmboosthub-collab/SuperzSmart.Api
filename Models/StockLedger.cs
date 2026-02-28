namespace SuperzSmart.Api.Models
{
    public class StockLedger
    {
        public long StockLedgerId { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public DateTime TranDate { get; set; } = DateTime.UtcNow;
        public string TranType { get; set; } = "PURCHASE"; // PURCHASE / SALE / ADJUSTMENT

        public string? RefTable { get; set; } // Purchases / Sales / Manual
        public long? RefId { get; set; }

        public decimal QtyIn { get; set; }
        public decimal QtyOut { get; set; }

        public decimal? UnitCost { get; set; }

        public int CreatedBy { get; set; }
        public User? CreatedByUser { get; set; }

        public string? Notes { get; set; }
    }
}

