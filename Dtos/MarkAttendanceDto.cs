namespace SuperzSmart.Api.Dtos
{
    public class MarkAttendanceDto
    {
        public int EmployeeId { get; set; }
        public DateTime AttDate { get; set; } // date
        public int ShiftId { get; set; }

        public string Status { get; set; } = "Present"; // Present/Absent/Leave
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        public int MarkedBy { get; set; } = 1;
        public string? Notes { get; set; }
    }
}
