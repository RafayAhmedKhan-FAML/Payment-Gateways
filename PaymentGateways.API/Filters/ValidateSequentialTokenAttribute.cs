using PaymentGateways.Application.DTOs;
using PaymentGateways.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using System.IdentityModel.Tokens.Jwt;

namespace PaymentGateways.Api.Filters
{
    public class ValidateSequentialTokenAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;

            var cache = httpContext.RequestServices.GetService(typeof(IMemoryCache)) as IMemoryCache;
            if (cache == null)
            {
                base.OnActionExecuting(context);
                return;
            }

            var user = httpContext.User;

            var cellNo = user.FindFirst("CellNo")?.Value;
            var cnic = user.FindFirst("Cnic")?.Value;
            var iatClaim = user.FindFirst("iat_custom")?.Value;
            var expClaim = user.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

            if (string.IsNullOrEmpty(cellNo) || string.IsNullOrEmpty(cnic) || string.IsNullOrEmpty(iatClaim))
            {
                base.OnActionExecuting(context);
                return;
            }

            long incomingTokenTime = long.Parse(iatClaim);
            long tokenExpiryUnix = long.Parse(expClaim);
            string cacheKey = $"latest_timestamp_{cellNo}_{cnic}";

            if (cache.TryGetValue(cacheKey, out long lastProcessedTime))
            {
                if (incomingTokenTime < lastProcessedTime)
                {
                    context.Result = new ObjectResult(new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.UNAUTHORIZED,
                        ResponseMessage = "Unauthorized",
                        ResponseDescription = "Invalid Token / Token Expired."
                    })
                    {
                        StatusCode = 401
                    };
                    return; 
                }
            }

            var expiryDateTime = DateTimeOffset.FromUnixTimeSeconds(tokenExpiryUnix);
            var remainingTime = expiryDateTime - DateTimeOffset.UtcNow;

            if (remainingTime.TotalSeconds <= 0)
            {
                remainingTime = TimeSpan.FromMinutes(1);
            }

            var cacheOptions = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(remainingTime) 
                        .SetSize(1);                       

            cache.Set(cacheKey, incomingTokenTime, cacheOptions);

            base.OnActionExecuting(context);
        }
    }
}
