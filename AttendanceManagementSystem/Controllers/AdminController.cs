using Microsoft.AspNetCore.Mvc;
using AttendanceManagementSystem.Data;
using AttendanceManagementSystem.Models.Entities;
using AttendanceManagementSystem.Models.ViewModels;
using AttendanceManagementSystem.Filters;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagementSystem.Controllers
{
    [SessionAuthorize("Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===================== DASHBOARD =====================

        public IActionResult Dashboard()
        {
            ViewBag.TotalEmployees = _context.ApplicationUsers
                .Count(u => u.UserRoleId == 2);

            ViewBag.TodayAttendance = _context.Attendances
                .Count(a => a.AttendanceDate == DateTime.Today);

            ViewBag.PendingLeaves = _context.LeaveApplications
                .Count(l => l.Status == "Pending");

            return View();
        }

        // ===================== MONTHLY REPORT =====================

        public IActionResult MonthlyReport(int? month, int? year)
        {
            int selectedMonth = month ?? DateTime.Today.Month;
            int selectedYear = year ?? DateTime.Today.Year;

            ViewBag.Month = selectedMonth;
            ViewBag.Year = selectedYear;

            var users = _context.ApplicationUsers
                .Where(u => u.UserRoleId == 2)
                .ToList();

            var report = new List<AdminMonthlyReportVM>();

            foreach (var user in users)
            {
                var attendances = _context.Attendances
                    .Where(a => a.ApplicationUserId == user.ApplicationUserId
                             && a.AttendanceDate.Month == selectedMonth
                             && a.AttendanceDate.Year == selectedYear)
                    .ToList();

                int present = attendances.Count(a => a.Status == "Present");
                int half = attendances.Count(a => a.Status == "Half Day");

                int leaves = _context.LeaveApplications
                    .Count(l => l.ApplicationUserId == user.ApplicationUserId
                             && l.LeaveDate.Month == selectedMonth
                             && l.LeaveDate.Year == selectedYear
                             && l.Status == "Approved");

                double total = present + (half * 0.5);

                report.Add(new AdminMonthlyReportVM
                {
                    UserId = user.ApplicationUserId,
                    Username = user.Username,
                    PresentDays = present,
                    HalfDays = half,
                    LeaveDays = leaves,
                    TotalAttendance = total
                });
            }

            return View(report);
        }

        // ===================== ATTENDANCE LIST =====================

        public IActionResult AttendanceList()
        {
            var attendanceList = _context.Attendances
                .Include(a => a.User)
                .OrderByDescending(a => a.AttendanceDate)
                .ToList();

            return View(attendanceList);
        }

        // ===================== LEAVE REQUESTS =====================

        public IActionResult LeaveRequests()
        {
            var leaveRequests = _context.LeaveApplications
                .Include(l => l.User)
                .OrderByDescending(l => l.LeaveDate)
                .ToList();

            return View(leaveRequests);
        }

        public IActionResult UpdateLeaveStatus(int id, string status)
        {
            var leave = _context.LeaveApplications
                .FirstOrDefault(l => l.LeaveApplicationId == id);

            if (leave != null)
            {
                leave.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction("LeaveRequests");
        }
        // ===================== EMPLOYEE CALENDAR =====================
        

        public IActionResult EmployeeCalendar(int userId, int? month, int? year)
        {
            int selectedMonth = month ?? DateTime.Today.Month;
            int selectedYear = year ?? DateTime.Today.Year;

            ViewBag.Month = selectedMonth;
            ViewBag.Year = selectedYear;

            var user = _context.ApplicationUsers
                .FirstOrDefault(u => u.ApplicationUserId == userId);

            if (user == null)
                return NotFound();

            ViewBag.Username = user.Username;
            ViewBag.UserId = userId;

            var attendances = _context.Attendances
                .Where(a => a.ApplicationUserId == userId
                         && a.AttendanceDate.Month == selectedMonth
                         && a.AttendanceDate.Year == selectedYear)
                .ToList();

            var leaves = _context.LeaveApplications
                .Where(l => l.ApplicationUserId == userId
                         && l.LeaveDate.Month == selectedMonth
                         && l.LeaveDate.Year == selectedYear
                         && l.Status == "Approved")
                .ToList();

            int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);
            var calendar = new List<(int Day, string Status)>();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(selectedYear, selectedMonth, day);
                string status = "X";

                if (leaves.Any(l => l.LeaveDate.Date == date))
                    status = "L";
                else if (attendances.Any(a => a.AttendanceDate.Date == date && a.Status == "Present"))
                    status = "P";
                else if (attendances.Any(a => a.AttendanceDate.Date == date && a.Status == "Half Day"))
                    status = "H";

                calendar.Add((day, status));
            }

            ViewBag.Calendar = calendar;
            return View();
        }


    }
}
