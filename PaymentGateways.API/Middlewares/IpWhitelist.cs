using PaymentGateways.Application.DTOs;
using PaymentGateways.Domain;
using PaymentGateways.Infrastructure;
using Newtonsoft.Json;
using System.Net;

namespace PaymentGateways.Api.Middlewares
{
    public class IpWhitelist
    {
        private readonly RequestDelegate _next;
        private readonly string[] _whitelistedIps;
        public IpWhitelist(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            var ips = configuration["AppSettings:WhitelistedIPs"];
            _whitelistedIps = string.IsNullOrEmpty(ips)
                ? Array.Empty<string>()
                : ips.Split(',');
        }

        public async Task Invoke(HttpContext context)
        {
            context.Request.EnableBuffering();
            string payload = string.Empty;

            using (var reader = new StreamReader(context.Request.Body, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true))
            {
                payload = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }

            var remoteIp = context.Connection.RemoteIpAddress;

            if (remoteIp == null)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await SendErrorResponse(context, StatusCodes.Status401Unauthorized, payload, "Missing Client Remote IP.");
                return;
            }

            bool isAllowed = _whitelistedIps.Any(ip => IPAddress.Parse(ip.Trim()).Equals(remoteIp));

            if (!isAllowed)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await SendErrorResponse(context, StatusCodes.Status401Unauthorized, payload, "Ip address is not whitelisted.");
                return;
            }

            await _next(context);
        }

        private async Task SendErrorResponse(HttpContext context, int statusCode, string payload, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            var response = new AppResponse
            {
                ResponseCode = Enums.ResponseCode.UNAUTHORIZED,
                ResponseMessage = "Unauthorized",
                ResponseDescription = message
            };
            var jsonResponse = JsonConvert.SerializeObject(response, new JsonSerializerSettings
            {
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
            });
            string ip = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown Ip";
            var user = context.User.FindFirst("Cnic")?.Value ?? "Unknown User";
            Logger.WriteLogInText(user, ip, payload, context.Request.Path, jsonResponse);
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
