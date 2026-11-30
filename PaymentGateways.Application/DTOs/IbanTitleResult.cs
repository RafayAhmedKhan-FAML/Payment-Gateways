using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace PaymentGateways.Application.DTOs
{
    public class IbanTitleResult
    {
        public string RequestId { get; set; }
        public string IbanTitle { get; set; }
        public string PairingStatus { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseCodeDetails { get; set; }
    }
}
