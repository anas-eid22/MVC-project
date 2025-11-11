using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace mvcLab.Filters
{
    public class AddKeyToResponseHeaderFilter : IResultFilter
    {
        private readonly string _keyName;
        private readonly string _keyValue;

        public AddKeyToResponseHeaderFilter(string keyName, string keyValue)
        {
            _keyName = keyName;
            _keyValue = keyValue;
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            var response = context.HttpContext.Response;

            if (!response.Headers.ContainsKey(_keyName))
            {
                response.Headers.Add(_keyName, _keyValue);
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
        }
    }
}
