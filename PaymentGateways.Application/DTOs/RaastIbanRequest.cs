using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace PaymentGateways.Application.DTOs
{
    public class RaastIbanRequest
    {
        public string RequestId { get; set; }
        public string ShortCode { get; set; }
        public string Cnic { get; set; }
        public string Iban { get; set; }
        public string? IbanTitle { get; set; }
        public string? PairingStatus { get; set; }
        public string? VerifyStatus { get; set; }
        public string? VerifyStatusDesc { get; set; }
        public DateTime? VerifyStatusDt { get; set; }
        public int VerifyAttempts { get; set; }
        public string? LastResponseCode { get; set; }
        public string? LastResponseDetail { get; set; }
    }
}
