using PaymentGateways.Application.DTOs;
using PaymentGateways.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace PaymentGateways.Api.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class RateLimitAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cache = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();
            string identifier = GetDDIdentifier(context);

            if (string.IsNullOrEmpty(identifier))
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Result = new JsonResult(new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.UNAUTHORIZED,
                    ResponseMessage = "Unauthorized",
                    ResponseDescription = "Identity mismatch."
                });
                return;
            }

            var rules = new[] {
                                new { Name = "Min", Seconds = 60, Limit = 10 },
                                new { Name = "Hour", Seconds = 3600, Limit = 100 },
                                new { Name = "Day", Seconds = 86400, Limit = 500 }
                               };

            foreach (var rule in rules)
            {
                var cacheKey = $"rl_{identifier}_{context.ActionDescriptor.DisplayName}_{rule.Name}";

                if (cache.TryGetValue(cacheKey, out int count))
                {
                    if (count >= rule.Limit)
                    {
                        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                        context.Result = new JsonResult(new AppResponse
                        {
                            ResponseCode = Enums.ResponseCode.TOO_MANY_REQUESTS,
                            ResponseMessage = "Too Many Requests",
                            ResponseDescription = $"Too many requests. Please try again later."
                        });
                        return;
                    }

                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSize(1)
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(rule.Seconds));

                    cache.Set(cacheKey, count + 1, cacheOptions);
                }
                else
                {
                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSize(1)
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(rule.Seconds));

                    cache.Set(cacheKey, 1, cacheOptions);
                }
            }

            await next();
        }

        private string GetDDIdentifier(ActionExecutingContext context)
        {
            var user = context.HttpContext.User;

            if (user != null && user.Identity != null && user.Identity.IsAuthenticated)
            {
                var cnicClaim = user.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;

                if (!string.IsNullOrEmpty(cnicClaim)) return cnicClaim;
            }

            // 2. Fallback 
            //var requestModel = context.ActionArguments.Values.FirstOrDefault();
            //if (requestModel != null)
            //{
            //    var cnicProp = requestModel.GetType().GetProperty("Cnic");
            //    var cellNoProp = requestModel.GetType().GetProperty("CellNo");

            //    string cnic = cnicProp?.GetValue(requestModel)?.ToString();
            //    string cellNo = cellNoProp?.GetValue(requestModel)?.ToString();

            //    if (!string.IsNullOrEmpty(cnic)) return cnic;
            //    if (!string.IsNullOrEmpty(cellNo)) return cellNo;
            //}

            return null;
        }
    }
}
