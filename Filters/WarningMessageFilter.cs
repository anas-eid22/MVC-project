using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace mvcLab.Filters
{
    public class ExecutionTimeFilter : ActionFilterAttribute
    {
        private Stopwatch? _stopwatch;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch?.Stop();

            if (context.Controller is Microsoft.AspNetCore.Mvc.Controller controller && _stopwatch != null)
            {
                controller.ViewData["ExecutionTime"] = _stopwatch.ElapsedMilliseconds;
            }
        }
    }
}
