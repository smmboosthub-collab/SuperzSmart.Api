namespace SuperzSmart.Api.Models
{
    public class ChartOfAccount
    {
        public int AccountId { get; set; }   // ✅ PRIMARY KEY
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "Expense";
    }
}
