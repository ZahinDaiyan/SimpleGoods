using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SimpleGoodsView.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RoleAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;

        public RoleAttribute(params string[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = context.HttpContext.Session;
            var isLoggedIn = session.GetString("IsLoggedIn");

            if (!string.Equals(isLoggedIn, "true", StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (_allowedRoles.Length == 0)
            {
                return;
            }

            var userRolesRaw = session.GetString("UserRoles") ?? string.Empty;
            var userRoles = userRolesRaw
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var hasAccess = userRoles.Any(userRole =>
                _allowedRoles.Any(allowed =>
                    string.Equals(userRole, allowed, StringComparison.OrdinalIgnoreCase)));

            if (!hasAccess)
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
            }
        }
    }
}