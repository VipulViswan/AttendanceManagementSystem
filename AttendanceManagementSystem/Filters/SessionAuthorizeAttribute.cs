using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AttendanceManagementSystem.Filters
{
    public class SessionAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string _role;

        public SessionAuthorizeAttribute(string role = null)
        {
            _role = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;

            var username = httpContext.Session.GetString("Username");
            var role = httpContext.Session.GetString("Role");

            // If user not logged in
            if (string.IsNullOrEmpty(username))
            {
                context.Result = new RedirectToActionResult(
                    "Login", "Account", null);
                return;
            }

            // Role mismatch
            if (_role != null && role != _role)
            {
                context.Result = new RedirectToActionResult(
                    "Login", "Account", null);
            }
        }
    }
}
