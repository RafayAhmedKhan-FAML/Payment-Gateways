using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace PaymentGateways.Application.DTOs
{
    public class GetIbanDetailsDto
    {
        public string RequestId { get; set; } = null!;
        public string ShortCode { get; set; } = null!;
        public string Cnic { get; set; } = null!;
        public string Iban { get; set; } = null!;
        public string? Reserved1 { get; set; } 
        public string? Reserved2 { get; set; } 
        public string? Reserved3 { get; set; } 
    }
}
