//using PaymentGateways.Application.DTOs;
//using PaymentGateways.Domain;
//using PaymentGateways.Infrastructure;
//using Microsoft.EntityFrameworkCore;
//using Newtonsoft.Json;
//using System.Security.Claims;
//using System.Text;
//using System.Text.Json;

//namespace PaymentGateways.Api.Middlewares
//{
//    public class IdentityValidation
//    {
//        private readonly RequestDelegate _next;

//        public IdentityValidation(RequestDelegate next) => _next = next;

//        public async Task Invoke(HttpContext context, FamlContext _cntx)
//        {

//            context.Request.EnableBuffering();

//            string? requestCnic = null;
//            string? requestCellNo = null;
//            string payload = string.Empty;

//            using (var reader = new StreamReader(context.Request.Body, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true))
//            {
//                payload = await reader.ReadToEndAsync();
//                context.Request.Body.Position = 0;
//            }

//            var user = context.User;
//            var tokenCnic = user.Claims.FirstOrDefault(c => c.Type == "Cnic")?.Value;
//            var tokenCellNo = user.Claims.FirstOrDefault(c => c.Type == "CellNo")?.Value;
//            var tokenChannelId = user.Claims.FirstOrDefault(c => c.Type == "ChannelId")?.Value;

//            if (string.IsNullOrEmpty(tokenChannelId))
//            {
//                await SendErrorResponse(context, StatusCodes.Status401Unauthorized, payload, "Missing ChannelId.");
//                return;
//            }

//            var isValidChannel = await _cntx.FamlApplicationChannels
//                .AsNoTracking()
//                .AnyAsync(x => x.ChannelId == tokenChannelId && x.ChannelName == Enums.ApplicationChannel.WHATSAPP);

//            if (!isValidChannel)
//            {
//                await SendErrorResponse(context, StatusCodes.Status401Unauthorized, payload, "Invalid ChannelId.");
//                return;
//            }

//            if (context.Request.Method == HttpMethods.Post && context.Request.ContentType?.Contains("application/json") == true)
//            {
//                context.Request.EnableBuffering();
//                string bodyStr = await new StreamReader(context.Request.Body, Encoding.UTF8).ReadToEndAsync();
//                context.Request.Body.Position = 0;

//                if (!string.IsNullOrEmpty(bodyStr))
//                {
//                    var apiBody = JsonConvert.DeserializeObject<ApiBody>(bodyStr);
//                    requestCnic = apiBody?.Cnic;
//                    requestCellNo = apiBody?.CellNo;
//                }
//            }
//            else if (context.Request.Method == HttpMethods.Get)
//            {
//                requestCnic = context.Request.Query["Cnic"];
//                requestCellNo = context.Request.Query["CellNo"];
//            }

//            if (!string.IsNullOrEmpty(requestCnic) && !string.IsNullOrEmpty(requestCellNo))
//            {
//                if (requestCnic != tokenCnic || requestCellNo != tokenCellNo)
//                {
//                    await SendErrorResponse(context, StatusCodes.Status401Unauthorized, payload, "Identity mismatch.");
//                    return;
//                }
//            }

//            await _next(context);
//        }

//        private async Task SendErrorResponse(HttpContext context, int statusCode, string payload, string message)
//        {
//            context.Response.StatusCode = statusCode;
//            context.Response.ContentType = "application/json";
//            var response = new AppResponse 
//            { 
//                ResponseCode = Enums.ResponseCode.UNAUTHORIZED,
//                ResponseMessage = "Unauthorized",
//                ResponseDescription = message 
//            };
//            var jsonResponse = JsonConvert.SerializeObject(response, new JsonSerializerSettings
//            {
//                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
//            });
//            string ip = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown Ip";
//            var user = context.User.FindFirst("Cnic")?.Value ?? "Unknown User";
//            Logger.WriteLogInText(user, ip, payload, context.Request.Path, jsonResponse);
//            await context.Response.WriteAsync(jsonResponse);
//        }
//    }
//}
