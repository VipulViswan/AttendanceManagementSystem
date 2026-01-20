using AttendanceManagementSystem.Models.Entities;

namespace AttendanceManagementSystem.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        ApplicationUser GetUser(string username, string password, string role);
        void RegisterUser(ApplicationUser user);
    }
}
