namespace SuperzSmart.Api.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public ICollection<Purchase>? Purchases { get; set; }
    }
}
