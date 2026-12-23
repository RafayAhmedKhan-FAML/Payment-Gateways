using PaymentGateways.Domain;

namespace FaysalFundsWhatsapp.Application.DTOs
{
    public class GenerateRaastIbanResponse
    {
        public string ErrorRemarks { get; set; }
        public string RaastIban { get; set; } 
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
    }
}
