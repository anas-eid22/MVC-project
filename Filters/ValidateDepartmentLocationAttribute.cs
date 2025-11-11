using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace mvcLab.Filters
{
    public class ValidateDepartmentLocationAttribute : ActionFilterAttribute
    {
        private readonly string[] _allowedLocations = { "Smart", "Fayoum" };

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.TryGetValue("department", out var value) && value is mvcLab.Models.Department dept)
            {
                if (!_allowedLocations.Contains(dept.Location))
                {
                    context.ModelState.AddModelError("Location", $"Location must be one of: {string.Join(", ", _allowedLocations)}.");

                    context.Result = new ViewResult
                    {
                        ViewName = context.ActionDescriptor.RouteValues["action"], 
                        ViewData = context.Controller is Controller controller ? controller.ViewData : new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary(new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(), context.ModelState)
                    };
                }
            }

            base.OnActionExecuting(context);
        }
    }
}
