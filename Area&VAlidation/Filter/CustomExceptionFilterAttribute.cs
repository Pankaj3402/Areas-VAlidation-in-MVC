using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Area_VAlidation.Filter
{
    public class CustomExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            //base.OnException(context);
            context.ExceptionHandled = true;

            context.Result = new ViewResult
            {
                ViewName = "Error"
            };

        }
    }
}
