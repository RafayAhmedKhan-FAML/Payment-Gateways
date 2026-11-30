using PaymentGateways.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace PaymentGateways.Api.Middlewares
{
    public class Logging
    {
        private readonly RequestDelegate _next;

        public Logging(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context, IServiceProvider serviceProvider)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var user = context.User.FindFirst("Cnic")?.Value ?? "Unknown User";
            context.Request.EnableBuffering();

            var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;

            var queryString = context.Request.QueryString.HasValue
                ? context.Request.QueryString.Value
                : string.Empty;

            var payload = string.IsNullOrEmpty(queryString) ? requestBody : queryString;

            if (!string.IsNullOrEmpty(payload))
            {
                payload = Regex.Replace(payload, @"\""password\""\s*:\s*\""[^\""]*\""", "\"password\":\"******\"");
                payload = Regex.Replace(payload, @"\""Password\""\s*:\s*\""[^\""]*\""", "\"Password\":\"******\"");
            }
            var originalBodyStream = context.Response.Body;
            using var responseBodyMemoryStream = new MemoryStream();
            context.Response.Body = responseBodyMemoryStream;

            await _next(context);

            context.Response.Body.Position = 0;
            string responseBodyText = string.Empty;
            var contentType = context.Response.ContentType ?? string.Empty;

            if (contentType.Contains("application/pdf") || contentType.Contains("application/octet-stream"))
            {
                responseBodyText = "[Raw Binary File Content Excluded]";
            }
            else
            {
                responseBodyText = await new StreamReader(context.Response.Body).ReadToEndAsync();

                if (!string.IsNullOrEmpty(responseBodyText) &&
                    (responseBodyText.Contains("JVBERi") ||
                     responseBodyText.Contains("/9j/") ||
                     responseBodyText.Contains("iVBORw0KGgo")))
                {
                    responseBodyText = Regex.Replace(
                        responseBodyText,
                        @"""(?:JVBERi[^""]*|/9j/[^""]*|iVBORw0KGgo[^""]*)""",
                        "\"[Base64 Content Excluded]\""
                    );
                }
            }

            var exceptionDetails = context.Items["ExceptionDetails"]?.ToString() ?? string.Empty;
            var finalLogOutput = responseBodyText + Environment.NewLine + exceptionDetails;
            context.Response.Body.Position = 0;

            await responseBodyMemoryStream.CopyToAsync(originalBodyStream);
            context.Response.Body = originalBodyStream;

            watch.Stop();

            Logger.WriteLogInText(user, context.Connection.RemoteIpAddress?.ToString() ?? null, payload, context.Request.Path, finalLogOutput);
        }
    }
}
