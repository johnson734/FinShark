using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FinShark.Filters
{
    public class ValidateSymboFilter:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var symbol = context.ActionArguments["Symbol"]?.ToString();
            if (string.IsNullOrWhiteSpace(symbol))
                context.Result = new BadRequestObjectResult("Symbol required");
        }
    }
}
