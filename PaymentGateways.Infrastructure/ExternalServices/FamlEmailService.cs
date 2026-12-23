using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Text.Json;
using PaymentGateways.Infrastructure;

namespace FaysalFundsWhatsapp.Infrastructure.ExternalServices
{
    public class FamlEmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly IOptions<EmailSettings> _emailSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FamlEmailService(IHttpClientFactory httpClientFactory, IConfiguration config,
                                IOptions<EmailSettings> emailSettings, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClientFactory.CreateClient();
            _config = config;
            _emailSettings = emailSettings;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> Send(string toEmail, string ccEmail, string subject, string body,string cnic, string ip, List<IFormFile>? attachments = null)
        {
            using var requestContent = new MultipartFormDataContent();

            requestContent.Add(new StringContent(_emailSettings.Value.FromEmail ?? string.Empty), "FromEmail");
            requestContent.Add(new StringContent(_emailSettings.Value.FromName ?? string.Empty), "FromName");

            if (!string.IsNullOrWhiteSpace(toEmail))
                requestContent.Add(new StringContent(toEmail), "To[0]");

            if (!string.IsNullOrWhiteSpace(ccEmail))
                requestContent.Add(new StringContent(ccEmail), "Cc[0]");

            requestContent.Add(new StringContent(subject ?? string.Empty), "Subject");
            requestContent.Add(new StringContent(body ?? string.Empty), "Body");
            requestContent.Add(new StringContent("true"), "IsHtml");

            // File Attachments Handling
            if (attachments != null && attachments.Count > 0)
            {
                foreach (var file in attachments)
                {
                    if (file.Length > 0)
                    {
                        var streamContent = new StreamContent(file.OpenReadStream());
                        if (!string.IsNullOrEmpty(file.ContentType))
                        {
                            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
                        }
                        requestContent.Add(streamContent, "FormFiles", file.FileName);
                    }
                }
            }

            _httpClient.Timeout = TimeSpan.FromMinutes(5);
            var response = await _httpClient.PostAsync(_emailSettings.Value.ApiUrl, requestContent);
            var result = await response.Content.ReadAsStringAsync();

            Logger.WriteLogInText(cnic, ip, "[Multipart Content Excluded]", _emailSettings.Value.ApiUrl, result);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(result))
            {
                using var doc = JsonDocument.Parse(result);
                if (doc.RootElement.TryGetProperty("success", out var successProp))
                {
                    return successProp.GetBoolean();
                }
            }

            return false;
        }
    }
}