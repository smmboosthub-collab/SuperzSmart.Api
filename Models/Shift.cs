namespace SuperzSmart.Api.Models
{
    public class Shift
    {
        public int ShiftId { get; set; }
        public string Name { get; set; } = string.Empty;

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        // ✅ MUST match AppDbContext mapping: WithMany(s => s.Attendance)
        public ICollection<Attendance>? Attendance { get; set; }
    }
}
