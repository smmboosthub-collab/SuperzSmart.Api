namespace SuperzSmart.Api.Models
{
    public class Attendance
    {
        public long AttendanceId { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime AttDate { get; set; }  // only date part used

        public int ShiftId { get; set; }
        public Shift? Shift { get; set; }


        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        public string Status { get; set; } = "Present"; // Present/Absent/Leave

        public int MarkedBy { get; set; }
        public User? MarkedByUser { get; set; }

        public string? Notes { get; set; }
    }
}
