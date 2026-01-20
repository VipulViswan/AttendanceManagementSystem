public class MonthlyAttendanceVM
{
    public int UserId { get; set; }
    public string Username { get; set; }

    public int PresentDays { get; set; }
    public int HalfDays { get; set; }

    public double TotalDays => PresentDays + (HalfDays * 0.5);

    public int Month { get; set; }
    public int Year { get; set; }
}
