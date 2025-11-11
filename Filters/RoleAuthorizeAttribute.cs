using Microsoft.AspNetCore.Mvc;

namespace mvcLab.Filters
{
    public class RoleAuthorizeAttribute : TypeFilterAttribute
    {
        public RoleAuthorizeAttribute(string role)
            : base(typeof(RoleAuthorizeFilter)) 
        {
            Arguments = new object[] { role }; 
        }
    }
}
