using PaymentGateways.Application.DTOs;
using PaymentGateways.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;

namespace PaymentGateways.Api.Filters
{
    public class AntiXssAttribute : ActionFilterAttribute
    {
        private static readonly Regex HtmlRegex = new Regex(@"<[^>]*>", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            foreach (var actionArgument in context.ActionArguments.Values)
            {
                if (actionArgument == null) continue;

                var stringProperties = actionArgument.GetType()
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.PropertyType == typeof(string) && p.CanRead && p.CanWrite);

                foreach (var prop in stringProperties)
                {
                    var value = prop.GetValue(actionArgument) as string;

                    if (!string.IsNullOrEmpty(value))
                    {
                        string decodedValue = HttpUtility.UrlDecode(value);

                        if (HtmlRegex.IsMatch(decodedValue) || decodedValue.Contains("javascript:"))
                        {
                            context.Result = new BadRequestObjectResult(new AppResponse
                            {
                                ResponseCode = Enums.ResponseCode.VALIDATION_ERROR,
                                ResponseMessage = "Validation Error",
                                ResponseDescription = $"XSS payload detected"
                            });
                            return; 
                        }
                    }
                }
            }

            base.OnActionExecuting(context);
        }
    }
}
