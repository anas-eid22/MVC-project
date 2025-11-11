using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace mvcLab.Filters
{
    public class ResourceFilter : Attribute, IResourceFilter
    {
        private Stopwatch? _stopwatch;

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            Console.WriteLine("ResourceFilter: Request started at " + DateTime.Now);
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            _stopwatch?.Stop();
            Console.WriteLine($"ResourceFilter: Request finished in {_stopwatch?.ElapsedMilliseconds} ms");
        }
    }
}
