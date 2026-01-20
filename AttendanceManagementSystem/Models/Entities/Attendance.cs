using System;

namespace AttendanceManagementSystem.Models.Entities
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int ApplicationUserId { get; set; }

        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; } // Present / HalfDay

        public ApplicationUser User { get; set; }
    }
}
