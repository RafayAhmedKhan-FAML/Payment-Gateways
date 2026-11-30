using Newtonsoft.Json;
using PaymentGateways.Domain;

namespace PaymentGateways.Application.DTOs
{
    public class GetRequestStatusDto
    {
        public string RequestId { get; set; }
        public string ShortCode { get; set; }
        public string RequestType { get; set; } = "ibanVerification";
        public string Reserved1 { get; set; } = string.Empty;
        public string Reserved2 { get; set; } = string.Empty;
        public string Reserved3 { get; set; } = string.Empty;
    }

    public class GetRequestStatusResponseDto
    {
        public string RequestId { get; set; }
        public string ResponseStatus { get; set; }
        public string ResponseCode { get; set; }
        public string RequestType { get; set; }
        public string ResponseCodeDetails { get; set; }
        public RequestStatusPayload ResponsePayLoad { get; set; }
    }

    public class RequestStatusPayload
    {
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public string StatusDateTime { get; set; }
    }

    public class PairingStatusResult
    {
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public DateTime? StatusDateTime { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseCodeDetails { get; set; }
    }
}
