
using Newtonsoft.Json;

namespace PaymentGateways.Application.DTOs
{
    public class GetIbanDetailsResponseDto
    {
        public string RequestId { get; set; }
        public string ResponseStatus { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseCodeDetails { get; set; }
        public IbanDetailsPayload ResponsePayLoad { get; set; }
    }

    public class IbanDetailsPayload
    {
        public string IbanTitle { get; set; }
        public string PairingStatus { get; set; }
        public string Reserved1 { get; set; }
        public string Reserved2 { get; set; }
        public string Reserved3 { get; set; }
    }

}
