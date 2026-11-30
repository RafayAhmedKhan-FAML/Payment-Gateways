using PaymentGateways.Application.DTOs;
using PaymentGateways.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PaymentGateways.Api.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class ExceptionMaskAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Result is ObjectResult objectResult)
            {
                if (objectResult.Value is AppResponse response)
                {
                    if (response.ResponseCode == Enums.ResponseCode.EXCEPTION)
                    {
                        objectResult.StatusCode = StatusCodes.Status500InternalServerError;
                    }
                    if (response.ResponseCode == Enums.ResponseCode.VALIDATION_ERROR)
                    {
                        objectResult.StatusCode = StatusCodes.Status422UnprocessableEntity;
                    }
                }
            }

            base.OnActionExecuted(context);
        }
    }
}
