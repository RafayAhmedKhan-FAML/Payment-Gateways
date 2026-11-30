using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace PaymentGateways.Application.DTOs
{
    public class RaastP2MTokenDto
    {
        public string UserId { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ShortCode { get; set; } = null!;
    }
}
