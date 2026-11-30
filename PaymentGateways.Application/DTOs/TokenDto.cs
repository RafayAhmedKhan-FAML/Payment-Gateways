using Microsoft.AspNetCore.Mvc;

namespace PaymentGateways.Application.DTOs
{
    public class TokenDto
    {
        public string Channel { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string? Password { get; set; } = null!;
    }
}
