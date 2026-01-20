using Microsoft.AspNetCore.Mvc;
using AttendanceManagementSystem.Data;
using AttendanceManagementSystem.Models.Entities;
using AttendanceManagementSystem.Models.ViewModels;
using AttendanceManagementSystem.Filters;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagementSystem.Controllers
{
    [SessionAuthorize("User")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===================== DASHBOARD =====================

        public IActionResult Dashboard()
        {
            string userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);

            // ---------------- TODAY ATTENDANCE ----------------
            var todayAttendance = _context.Attendances
                .FirstOrDefault(a => a.ApplicationUserId == userId
                                  && a.AttendanceDate == DateTime.Today);

            ViewBag.TodayAttendance = todayAttendance?.Status ?? "Not Marked";

            // ---------------- MONTHLY SUMMARY ----------------
            int month = DateTime.Today.Month;
            int year = DateTime.Today.Year;

            var monthlyAttendances = _context.Attendances
                .Where(a => a.ApplicationUserId == userId
                         && a.AttendanceDate.Month == month
                         && a.AttendanceDate.Year == year)
                .ToList();

            int presentDays = monthlyAttendances.Count(a => a.Status == "Present");
            int halfDays = monthlyAttendances.Count(a => a.Status == "Half Day");

            var approvedLeaves = _context.LeaveApplications
                .Count(l => l.ApplicationUserId == userId
                         && l.LeaveDate.Month == month
                         && l.LeaveDate.Year == year
                         && l.Status == "Approved");

            double totalAttendance = presentDays + (halfDays * 0.5);

            ViewBag.PresentDays = presentDays;
            ViewBag.HalfDays = halfDays;
            ViewBag.LeaveDays = approvedLeaves;
            ViewBag.TotalAttendance = totalAttendance;
            ViewBag.MonthYear = $"{DateTime.Today:MMMM yyyy}";

            // ---------------- LEAVE LIST ----------------
            ViewBag.Leaves = _context.LeaveApplications
                .Where(l => l.ApplicationUserId == userId)
                .OrderByDescending(l => l.LeaveDate)
                .ToList();

            return View();
        }

        

        // ===================== MARK ATTENDANCE =====================

        [HttpPost]
        public IActionResult MarkAttendance(string status)
        {
            string userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);

            bool alreadyMarked = _context.Attendances
                .Any(a => a.ApplicationUserId == userId &&
                          a.AttendanceDate == DateTime.Today);

            if (!alreadyMarked)
            {
                var attendance = new Attendance
                {
                    ApplicationUserId = userId,
                    AttendanceDate = DateTime.Today,
                    Status = status
                };

                _context.Attendances.Add(attendance);
                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        // ===================== APPLY LEAVE =====================

        [HttpPost]
        public IActionResult ApplyLeave(DateTime leaveDate, string reason)
        {
            string userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);

            var leave = new LeaveApplication
            {
                ApplicationUserId = userId,
                LeaveDate = leaveDate,
                Reason = reason,
                Status = "Pending"
            };

            _context.LeaveApplications.Add(leave);
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // ===================== MONTHLY CALENDAR (API) =====================

        public IActionResult GetMonthlyCalendar(int month, int year)
        {
            string userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();

            int userId = int.Parse(userIdStr);

            var attendances = _context.Attendances
                .Where(a => a.ApplicationUserId == userId
                         && a.AttendanceDate.Month == month
                         && a.AttendanceDate.Year == year)
                .ToList();

            var leaves = _context.LeaveApplications
                .Where(l => l.ApplicationUserId == userId
                         && l.LeaveDate.Month == month
                         && l.LeaveDate.Year == year
                         && l.Status == "Approved")
                .ToList();

            int daysInMonth = DateTime.DaysInMonth(year, month);
            var result = new List<object>();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);
                string status = "X"; // Not Marked

                if (leaves.Any(l => l.LeaveDate.Date == date))
                    status = "L";
                else if (attendances.Any(a => a.AttendanceDate.Date == date && a.Status == "Present"))
                    status = "P";
                else if (attendances.Any(a => a.AttendanceDate.Date == date && a.Status == "Half Day"))
                    status = "H";

                result.Add(new
                {
                    Date = date.ToString("yyyy-MM-dd"),
                    Status = status
                });
            }

            return Json(result);
        }
    }
}
