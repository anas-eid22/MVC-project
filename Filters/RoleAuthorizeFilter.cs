using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;


namespace mvcLab.Filters
{
    public class RoleAuthorizeFilter : IAuthorizationFilter
    {
        private readonly string _role;

        public RoleAuthorizeFilter(string role)
        {
            _role = role;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var userRole = context.HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userRole) || userRole != _role)
            {
                context.Result = new RedirectToActionResult("Error", "Account", null);
            }
        }
    }
}
