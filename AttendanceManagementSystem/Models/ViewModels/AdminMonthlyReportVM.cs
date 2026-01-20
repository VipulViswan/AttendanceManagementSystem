namespace AttendanceManagementSystem.Models.ViewModels
{
    public class AdminMonthlyReportVM
    {
        public int UserId { get; set; }   

        public string Username { get; set; }

        public int PresentDays { get; set; }

        public int HalfDays { get; set; }

        public int LeaveDays { get; set; }

        public double TotalAttendance { get; set; }
    }
}
