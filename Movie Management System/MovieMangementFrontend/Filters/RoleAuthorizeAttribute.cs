using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MovieMangementFrontend.Helpers;

namespace MovieMangementFrontend.Filters
{
    public class RoleAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string[] _roles;

        public RoleAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var sessionHelper = context.HttpContext.RequestServices.GetService<SessionHelper>();
            var logger = context.HttpContext.RequestServices.GetService<ILogger<RoleAuthorizeAttribute>>();
            if (sessionHelper == null) return;

            var token = sessionHelper.GetToken();
            var userRole = sessionHelper.GetUserRole() ?? "";

            // Not logged in
            if (string.IsNullOrEmpty(token))
            {
                logger?.LogWarning("Unauthorized access attempt: No token found. Redirecting to login.");
                context.Result = new RedirectToActionResult("Login", "Auth", new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            // Role check - Case Insensitive
            if (_roles.Length > 0 && !_roles.Any(r => r.Equals(userRole, StringComparison.OrdinalIgnoreCase)))
            {
                logger?.LogWarning("Forbidden access attempt: User role '{UserRole}' does not match required roles '{RequiredRoles}'.", userRole, string.Join(", ", _roles));
                context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}