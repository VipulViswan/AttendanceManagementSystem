using System;

namespace AttendanceManagementSystem.Models.Entities
{
    public class LeaveApplication
    {
        public int LeaveApplicationId { get; set; }
        public int ApplicationUserId { get; set; }

        public DateTime LeaveDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } // Pending / Approved / Rejected / Hold

        public ApplicationUser User { get; set; }
    }
}
