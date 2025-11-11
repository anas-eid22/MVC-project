using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace mvcLab.Filters
{
    public class AddKeyToHeaderAttribute : TypeFilterAttribute
    {
        public AddKeyToHeaderAttribute(string keyName, string keyValue)
            : base(typeof(AddKeyToResponseHeaderFilter))
        {
            Arguments = new object[] { keyName, keyValue };
        }
    }
}
