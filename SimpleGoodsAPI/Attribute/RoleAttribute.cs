using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using SimpleGoodsBLL.Repository;

namespace SimpleGoodsAPI.Attributes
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
            var token = ExtractToken(context.HttpContext);
            if (string.IsNullOrWhiteSpace(token))
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Authentication token is missing." });
                return;
            }

            var authService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
            var user = authService.GetUserByToken(token);
            if (user == null)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Invalid or expired token." });
                return;
            }

            context.HttpContext.Items["CurrentUser"] = user;

            if (_allowedRoles.Length == 0)
                return;

            var hasAccess = user.Roles.Any(userRole =>
                _allowedRoles.Any(allowed =>
                    string.Equals(userRole, allowed, StringComparison.OrdinalIgnoreCase)));

            if (!hasAccess)
            {
                context.Result = new ObjectResult(new { message = "You do not have permission to perform this action." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }

        private static string? ExtractToken(HttpContext httpContext)
        {
            var authHeader = httpContext.Request.Headers.Authorization.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader) &&
                authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return authHeader["Bearer ".Length..].Trim();
            }

            if (httpContext.Request.Cookies.TryGetValue("AuthToken", out var cookieToken) &&
                !string.IsNullOrWhiteSpace(cookieToken))
            {
                return cookieToken.Trim();
            }

            return null;
        }
    }
}