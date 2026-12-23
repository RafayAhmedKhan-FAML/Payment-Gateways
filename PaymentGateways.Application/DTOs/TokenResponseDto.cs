using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace PaymentGateways.Application.DTOs
{
    public class TokenResponseDto
    {
        public string Response { get; set; } = string.Empty;
        public string ResponseDescription { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string ExpiresIn { get; set; } = string.Empty;
        public string ResponseCode { get; set; } = string.Empty;
    }
}
