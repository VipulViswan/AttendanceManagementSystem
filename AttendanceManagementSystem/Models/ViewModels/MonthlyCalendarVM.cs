public class MonthlyCalendarVM
{
    public int UserId { get; set; }
    public string Username { get; set; }

    public int Month { get; set; }
    public int Year { get; set; }

    public List<CalendarDayVM> Days { get; set; } = new();
}
