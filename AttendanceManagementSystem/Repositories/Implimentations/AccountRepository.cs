using AttendanceManagementSystem.Models.Entities;
using AttendanceManagementSystem.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;


namespace AttendanceManagementSystem.Repositories.Implementations
{
    public class AccountRepository : IAccountRepository
    {
        private readonly IConfiguration _configuration;

        public AccountRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );
        }

        public ApplicationUser GetUser(string username, string password, string role)
        {
            var sql = @"SELECT u.*, r.RoleName 
                        FROM ApplicationUsers u
                        JOIN UserRoles r ON u.UserRoleId = r.UserRoleId
                        WHERE u.Username=@Username 
                        AND u.Password=@Password 
                        AND r.RoleName=@Role";

            using var db = GetConnection();
            return db.QueryFirstOrDefault<ApplicationUser>(sql,
                new { Username = username, Password = password, Role = role });
        }

        public void RegisterUser(ApplicationUser user)
        {
            var sql = @"INSERT INTO ApplicationUsers 
                        (Username, Email, Password, UserRoleId)
                        VALUES (@Username, @Email, @Password, @UserRoleId)";

            using var db = GetConnection();
            db.Execute(sql, user);
        }
    }
}
